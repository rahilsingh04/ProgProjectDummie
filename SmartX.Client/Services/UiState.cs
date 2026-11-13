namespace SmartX.Client.Services;


public class UiState
{
    public string SearchText { get; set; } = "";
    public string CategoryFilter { get; set; } = "All";
    public string StateFilter { get; set; } = "All";
    public string? SelectedMac { get; set; }
    public string CommandTarget { get; set; } = "ALL_ACTUATORS";
    public string CommandAction { get; set; } = "Off";

    public string MeshAlgorithm { get; set; } = "Prim";
    public string? MeshSelectedId { get; set; }
    public string RouteQuery { get; set; } = "";
    public string Subnet { get; set; } = "";
    public string HistoryMac { get; set; } = "AA:BB:CC:00:00:01";
    public string HistoryFrom { get; set; } = "";
    public string HistoryTo { get; set; } = "";
}
