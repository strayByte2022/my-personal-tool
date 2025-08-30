using System.Windows;
using System.Windows.Controls;
using Tools.Desktop.ViewModels.Tools;

namespace Tools.Desktop.Views.Tools
{
    public partial class PasswordHashingView : UserControl
    {
        private PasswordHashingViewModel ViewModel => DataContext as PasswordHashingViewModel;
        
        public PasswordHashingView()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
        }
        
        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (ViewModel != null)
            {
                ViewModel.PropertyChanged += ViewModel_PropertyChanged;
                
                // Set up password synchronization
                InputPasswordBox.PasswordChanged += (s, args) => 
                {
                    if (ViewModel != null && !ViewModel.IsInputPasswordVisible)
                    {
                        ViewModel.InputPassword = InputPasswordBox.Password;
                        InputPasswordTextBox.Text = InputPasswordBox.Password;
                    }
                };
                
                InputPasswordTextBox.TextChanged += (s, args) => 
                {
                    if (ViewModel != null && ViewModel.IsInputPasswordVisible)
                    {
                        ViewModel.InputPassword = InputPasswordTextBox.Text;
                        InputPasswordBox.Password = InputPasswordTextBox.Text;
                    }
                };
                
                VerificationPasswordBox.PasswordChanged += (s, args) => 
                {
                    if (ViewModel != null && !ViewModel.IsVerificationPasswordVisible)
                    {
                        ViewModel.VerificationPassword = VerificationPasswordBox.Password;
                        VerificationPasswordTextBox.Text = VerificationPasswordBox.Password;
                    }
                };
                
                VerificationPasswordTextBox.TextChanged += (s, args) => 
                {
                    if (ViewModel != null && ViewModel.IsVerificationPasswordVisible)
                    {
                        ViewModel.VerificationPassword = VerificationPasswordTextBox.Text;
                        VerificationPasswordBox.Password = VerificationPasswordTextBox.Text;
                    }
                };
            }
        }
        
        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PasswordHashingViewModel.IsInputPasswordVisible))
            {
                // Sync password values when toggling visibility
                if (ViewModel.IsInputPasswordVisible)
                {
                    InputPasswordTextBox.Text = InputPasswordBox.Password;
                }
                else
                {
                    InputPasswordBox.Password = InputPasswordTextBox.Text;
                }
            }
            else if (e.PropertyName == nameof(PasswordHashingViewModel.IsVerificationPasswordVisible))
            {
                // Sync verification password values when toggling visibility
                if (ViewModel.IsVerificationPasswordVisible)
                {
                    VerificationPasswordTextBox.Text = VerificationPasswordBox.Password;
                }
                else
                {
                    VerificationPasswordBox.Password = VerificationPasswordTextBox.Text;
                }
            }
        }
    }
}