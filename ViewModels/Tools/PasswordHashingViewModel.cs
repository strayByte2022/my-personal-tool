using System.Windows;
using Tools.Desktop.Services;
using Tools.Desktop.Utils;

namespace Tools.Desktop.ViewModels.Tools;

public class PasswordHashingViewModel : BaseViewModel
{
    private readonly IPasswordHashingService _passwordHashingService;
    private string _inputPassword = string.Empty;
    private string _hashedPassword = string.Empty;
    private string _generatedHash = string.Empty;
    private string _generatedSalt = string.Empty;
    private string _verificationPassword = string.Empty;
    private string _verificationHash = string.Empty;
    private string _verificationResult = string.Empty;
    private bool _isInputPasswordVisible = false;
    private bool _isVerificationPasswordVisible = false;

    public PasswordHashingViewModel(IPasswordHashingService passwordHashingService)
    {
        _passwordHashingService = passwordHashingService;
        GenerateHashCommand = new RelayCommand(HashPassword, CanHashPassword);
        HashPasswordCommand = new RelayCommand(HashPassword, CanHashPassword);
        VerifyPasswordCommand = new RelayCommand(VerifyPassword, CanVerifyPassword);
        CopyHashCommand = new RelayCommand(CopyToClipboard, CanCopyToClipboard);
        CopyToClipboardCommand = new RelayCommand(CopyToClipboard, CanCopyToClipboard);
        ClearCommand = new RelayCommand(Clear);
        ToggleInputPasswordVisibilityCommand = new RelayCommand(ToggleInputPasswordVisibility);
        ToggleVerificationPasswordVisibilityCommand = new RelayCommand(ToggleVerificationPasswordVisibility);
    }

    public string InputPassword
    {
        get => _inputPassword;
        set => SetProperty(ref _inputPassword, value);
    }

    public string HashedPassword
    {
        get => _hashedPassword;
        set => SetProperty(ref _hashedPassword, value);
    }

    public string GeneratedHash
    {
        get => _generatedHash;
        set => SetProperty(ref _generatedHash, value);
    }

    public string GeneratedSalt
    {
        get => _generatedSalt;
        set => SetProperty(ref _generatedSalt, value);
    }

    public string VerificationPassword
    {
        get => _verificationPassword;
        set => SetProperty(ref _verificationPassword, value);
    }

    public string VerificationHash
    {
        get => _verificationHash;
        set => SetProperty(ref _verificationHash, value);
    }

    public string VerificationResult
    {
        get => _verificationResult;
        set => SetProperty(ref _verificationResult, value);
    }

    public bool IsInputPasswordVisible
    {
        get => _isInputPasswordVisible;
        set => SetProperty(ref _isInputPasswordVisible, value);
    }

    public bool IsVerificationPasswordVisible
    {
        get => _isVerificationPasswordVisible;
        set => SetProperty(ref _isVerificationPasswordVisible, value);
    }

    public string InputPasswordVisibilityIcon => IsInputPasswordVisible ? "🙈" : "👁️";
    public string VerificationPasswordVisibilityIcon => IsVerificationPasswordVisible ? "🙈" : "👁️";
    public string InputPasswordVisibilityTooltip => IsInputPasswordVisible ? "Hide Password" : "Show Password";
    public string VerificationPasswordVisibilityTooltip => IsVerificationPasswordVisible ? "Hide Password" : "Show Password";

    public RelayCommand GenerateHashCommand { get; }
    public RelayCommand HashPasswordCommand { get; }
    public RelayCommand VerifyPasswordCommand { get; }
    public RelayCommand CopyHashCommand { get; }
    public RelayCommand CopyToClipboardCommand { get; }
    public RelayCommand ClearCommand { get; }
    public RelayCommand ToggleInputPasswordVisibilityCommand { get; }
    public RelayCommand ToggleVerificationPasswordVisibilityCommand { get; }

    private void HashPassword()
    {
        try
        {
            var result = _passwordHashingService.HashPassword(InputPassword);
            HashedPassword = result;
            
            // Parse the salt:hash format
            var parts = result.Split(':');
            if (parts.Length == 2)
            {
                GeneratedSalt = parts[0];
                GeneratedHash = parts[1];
            }
            else
            {
                GeneratedSalt = string.Empty;
                GeneratedHash = result;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error hashing password: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool CanHashPassword()
    {
        return !string.IsNullOrWhiteSpace(InputPassword);
    }

    private void VerifyPassword()
    {
        try
        {
            var isValid = _passwordHashingService.VerifyPassword(VerificationPassword, VerificationHash);
            VerificationResult = isValid ? "✓ Password matches" : "✗ Password does not match";
        }
        catch (Exception ex)
        {
            VerificationResult = $"Error: {ex.Message}";
        }
    }

    private bool CanVerifyPassword()
    {
        return !string.IsNullOrWhiteSpace(VerificationPassword) && !string.IsNullOrWhiteSpace(VerificationHash);
    }

    private void CopyToClipboard()
    {
        try
        {
            Clipboard.SetText(HashedPassword);
            MessageBox.Show("Hashed password copied to clipboard!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error copying to clipboard: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool CanCopyToClipboard()
    {
        return !string.IsNullOrWhiteSpace(HashedPassword);
    }

    private void Clear()
    {
        InputPassword = string.Empty;
        HashedPassword = string.Empty;
        VerificationPassword = string.Empty;
        VerificationHash = string.Empty;
        VerificationResult = string.Empty;
        IsInputPasswordVisible = false;
        IsVerificationPasswordVisible = false;
        OnPropertyChanged(nameof(InputPasswordVisibilityIcon));
        OnPropertyChanged(nameof(VerificationPasswordVisibilityIcon));
        OnPropertyChanged(nameof(InputPasswordVisibilityTooltip));
        OnPropertyChanged(nameof(VerificationPasswordVisibilityTooltip));
    }

    private void ToggleInputPasswordVisibility()
    {
        IsInputPasswordVisible = !IsInputPasswordVisible;
        OnPropertyChanged(nameof(InputPasswordVisibilityIcon));
        OnPropertyChanged(nameof(InputPasswordVisibilityTooltip));
    }

    private void ToggleVerificationPasswordVisibility()
    {
        IsVerificationPasswordVisible = !IsVerificationPasswordVisible;
        OnPropertyChanged(nameof(VerificationPasswordVisibilityIcon));
        OnPropertyChanged(nameof(VerificationPasswordVisibilityTooltip));
    }
}