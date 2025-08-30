using System.Windows;
using Tools.Desktop.Services;
using Tools.Desktop.Utils;
using Tools.Desktop.ViewModels.Tools;

namespace Tools.Desktop.ViewModels;

public class MainViewModel : BaseViewModel
{
    private object? _currentTool;
    private bool _isNavigationVisible = true;
    
    public MainViewModel()
    {
        // Initialize services
        var passwordHashingService = new PasswordHashingService();
        
        // Initialize tools
        PasswordHashingTool = new PasswordHashingViewModel(passwordHashingService);
        UuidGeneratorTool = new UuidGeneratorViewModel();
        
        // Set default tool
        CurrentTool = PasswordHashingTool;
        
        // Initialize commands
        ToggleNavigationCommand = new RelayCommand(ToggleNavigation);
        SelectToolCommand = new RelayCommand<string>(SelectTool);
    }
    
    public object? CurrentTool
    {
        get => _currentTool;
        set => SetProperty(ref _currentTool, value);
    }
    
    public bool IsNavigationVisible
    {
        get => _isNavigationVisible;
        set => SetProperty(ref _isNavigationVisible, value);
    }
    
    public Visibility NavigationVisibility => IsNavigationVisible ? Visibility.Visible : Visibility.Collapsed;
    
    public PasswordHashingViewModel PasswordHashingTool { get; }
    public UuidGeneratorViewModel UuidGeneratorTool { get; }
    
    public RelayCommand ToggleNavigationCommand { get; }
    public RelayCommand<string> SelectToolCommand { get; }
    
    private void ToggleNavigation()
    {
        IsNavigationVisible = !IsNavigationVisible;
        OnPropertyChanged(nameof(NavigationVisibility));
    }
    
    private void SelectTool(string? toolName)
    {
        switch (toolName)
        {
            case "PasswordHashing":
                CurrentTool = PasswordHashingTool;
                break;
            case "UuidGenerator":
                CurrentTool = UuidGeneratorTool;
                break;
            // Add more tools here as you expand
        }
    }
}