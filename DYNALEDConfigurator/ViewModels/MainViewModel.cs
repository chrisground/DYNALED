using CommunityToolkit.Mvvm.ComponentModel;
using DYNALEDConfigurator.Models;

namespace DYNALEDConfigurator.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public Configuration Config { get; } = new();

    [ObservableProperty]
    private bool connected;

    [ObservableProperty]
    private string status = "Disconnected";
}