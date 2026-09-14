using SmartX.Api.Models;
using SmartX.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TelemetryStore>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(options =>
{
    options.AddPolicy("SmartXClient", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("SmartXClient");
app.UseStaticFiles();

var uploadsRoot = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "uploads");
Directory.CreateDirectory(uploadsRoot);

// Health / landing

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "Smart-X Ingestion Gateway online",
    utc = DateTimeOffset.UtcNow
}));

// Sensor registration (recursive deployment-path validation happens inside TelemetryStore.RegisterSensor via RecursiveDeploymentValidator)
app.MapGet("/api/sensors", (TelemetryStore store) => Results.Ok(store.Sensors));

app.MapGet("/api/facility-tree", (TelemetryStore store) => Results.Ok(store.FacilityTree));

app.MapPost("/api/sensors", (SensorRegistrationRequest req, TelemetryStore store) =>
{
    var profile = new SensorProfile
    {
        MacAddress = req.MacAddress,
        Location = req.Location,
        Category = req.Category,
        DeploymentPath = req.DeploymentPath
    };

    var (ok, message) = store.RegisterSensor(profile);
    return ok
        ? Results.Created($"/api/sensors/{profile.Id}", new { profile, message })
        : Results.BadRequest(new { message });
});


app.MapPost("/api/telemetry/float", (TelemetryIngestRequest<float> req, TelemetryStore store) =>
{
    var packet = new TelemetryPacket<float> { DeviceId = req.DeviceId, Type = ReadingType.Float, Value = req.Value };
    var reading = store.IngestFloat(packet);
    return Results.Ok(reading);
});

app.MapPost("/api/telemetry/int", (TelemetryIngestRequest<int> req, TelemetryStore store) =>
{
    var packet = new TelemetryPacket<int> { DeviceId = req.DeviceId, Type = ReadingType.Integer, Value = req.Value };
    var reading = store.IngestInt(packet);
    return Results.Ok(reading);
});

app.MapPost("/api/telemetry/bool", (TelemetryIngestRequest<bool> req, TelemetryStore store) =>
{
    var packet = new TelemetryPacket<bool> { DeviceId = req.DeviceId, Type = ReadingType.Boolean, Value = req.Value };
    var reading = store.IngestBool(packet);
    return Results.Ok(reading);
});

app.MapGet("/api/telemetry/recent", (TelemetryStore store, int take = 50) =>
    Results.Ok(store.RecentReadings(take)));

// Operator-overloading demo endpoint: aggregates two of the most recent readings for a given pair of devices using SensorReading's overloaded + operator.
app.MapGet("/api/telemetry/aggregate", (string deviceA, string deviceB, TelemetryStore store) =>
{
    var recent = store.RecentReadings(200);
    var a = recent.LastOrDefault(r => r.DeviceId == deviceA);
    var b = recent.LastOrDefault(r => r.DeviceId == deviceB);

    if (a.DeviceId is null || b.DeviceId is null)
        return Results.NotFound(new { message = "One or both devices have no recent readings." });

    var combined = a + b;       // operator+ overload
    var delta = a - b;          
    var aIsGreater = a > b;    

    return Results.Ok(new { a, b, combined, delta, aIsGreater });
});

// Media / log file upload - multipart/form-data attached to a sensor profile.
app.MapPost("/api/sensors/{sensorId}/attachments", async (string sensorId, HttpRequest request, TelemetryStore store) =>
{
    if (!request.HasFormContentType)
        return Results.BadRequest(new { message = "Expected multipart/form-data." });

    var sensor = store.FindSensor(sensorId);
    if (sensor is null)
        return Results.NotFound(new { message = $"Sensor '{sensorId}' not found." });

    var form = await request.ReadFormAsync();
    var file = form.Files.FirstOrDefault();
    if (file is null || file.Length == 0)
        return Results.BadRequest(new { message = "No file was received." });

    const long maxBytes = 25 * 1024 * 1024; // 25 MB
    if (file.Length > maxBytes)
        return Results.BadRequest(new { message = "File exceeds the 25 MB limit." });

    var safeName = $"{sensorId}_{Guid.NewGuid():N}_{Path.GetFileName(file.FileName)}";
    var destPath = Path.Combine(uploadsRoot, safeName);

    await using (var stream = File.Create(destPath))
    {
        await file.CopyToAsync(stream);
    }

    var attachment = new AttachedFile
    {
        FileName = file.FileName,
        ContentType = file.ContentType,
        SizeBytes = file.Length,
        StoredPath = $"/uploads/{safeName}"
    };
    store.AttachFile(sensorId, attachment);

    return Results.Ok(attachment);
});

app.Run();


record SensorRegistrationRequest(string MacAddress, string Location, SensorCategory Category, string DeploymentPath);

record TelemetryIngestRequest<T>(string DeviceId, T Value) where T : struct;
