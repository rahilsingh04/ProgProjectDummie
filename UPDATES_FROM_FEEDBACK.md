# Updates made after the Part 1 and Part 2 reviews

I went back through the Part 1 and Part 2 rubrics and my own testing, and fixed or improved the following. Each item says what was wrong and what I changed.

## After Part 1

- **Sensor names.** Sensors only had a MAC and a location, so the dashboard and search were hard to read. Added an optional name (for example "Pump A") and a `DisplayName` that is used everywhere.
- **File uploads.** Uploaded files were stored as plain files under `wwwroot`, which anyone could open by URL. They are now encrypted with AES-256 and kept outside `wwwroot`. Downloads go through an endpoint that decrypts them.
- **Upload crash.** Files with an empty content type made the upload fail because the header value was empty. The client and API now default to `application/octet-stream`.
- **Docker download links.** Inside Docker the client linked to `smartx-api`, a name the browser cannot reach. Added the `SmartXApi:PublicUrl` setting so the links use `localhost:5080`.
- **Unbounded reading log.** The reading log grew without limit. Replaced it with my own circular buffer, `TelemetryRingBuffer<T>`, which has a fixed size.
- **Duplicate MAC addresses.** Two sensors could be registered with the same MAC. Registration now rejects duplicates using a MAC dictionary.
- **Seed data.** Added 8 named seed sensors so every screen has data straight away.

## After Part 2

- **State lost between pages.** Each page ran as its own interactive island, so moving between pages could reset the state. The whole app is now one interactive router, and filters, selection and the simulator live in scoped services (`UiState`, `SimulatorService`).
- **Simulator lived on one page.** It was inside the Ingestion page and stopped when you left. It is now a shared service that keeps running.
- **Commands reset the watchdog.** A command was acknowledged through the telemetry queue, so it counted as a heartbeat and hid disconnected nodes. Commands now write the actuator state directly.
- **Watchdog flood.** Seed devices that never sent a live packet were all marked disconnected. The watchdog now only watches devices that have sent a real packet.
- **Burst test was too fast to see.** The queue emptied within one tick. The processor now handles 10 packets per 100 ms, the processing log holds 300 entries, and the burst button sends 150 packets so the priority queue behaviour is visible.
- **Suggestions looked random.** The suggestion engine now only suggests follow-ups it has seen at least twice, and shows its confidence and how many times it saw the pattern.
- **Repository clean-up.** The shared GitHub repository already held an old copy of Part 1 at its root (including `obj` build files and a zip). I removed those so `dotnet build` at the root does not fail with two project files.

## Final PoE (Part 3)

- **Taking a node offline.** The simulator would have kept sending packets and revived a node I had just taken offline. Packets from a node an operator switched off are now dropped until it is restored.
- **Routing around failures.** Prim, Kruskal and BFS all take an `isUp` check, so a failed node is skipped instead of being routed through.
- **New sensors join the mesh.** A sensor registered after start-up is linked automatically to up to two neighbours in the same area (or to the gateway), so it appears on the topology page.
- **Spanning tree versus single route.** Added Dijkstra for comparison, because a spanning tree can make one node's route longer than its cheapest route. The page shows both.
- **Time zones in history queries.** In Docker the API runs in UTC, which made typed time ranges confusing. Added quick range buttons and a note in the README.
- **README.** Rewrote it in plain language, without tables, with code samples and step-by-step test instructions for every part.
