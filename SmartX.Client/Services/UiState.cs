namespace SmartX.Client.Services;


public class UiState
{
    public string SearchText { get; set; } = "";
    public string CategoryFilter { get; set; } = "All";
    public string StateFilter { get; set; } = "All";
    public string? SelectedMac { get; set; }
    public string CommandTarget { get; set; } = "ALL_ACTUATORS";
    public string CommandAction { get; set; } = "Off";
}
