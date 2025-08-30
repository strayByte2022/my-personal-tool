using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Tools.Desktop.Services;
using Tools.Desktop.Utils;

namespace Tools.Desktop.ViewModels.Tools
{
    public class UuidGeneratorViewModel : BaseViewModel
    {
        private readonly UuidGeneratorService _uuidService;
        private string _singleUuid;
        private string _bulkCount;
        private string _selectedFormat;
        private ObservableCollection<string> _generatedUuids;
        private string _bulkUuidsText;

        public UuidGeneratorViewModel()
        {
            _uuidService = new UuidGeneratorService();
            _generatedUuids = new ObservableCollection<string>();
            _selectedFormat = "D";
            _bulkCount = "10";

            GenerateSingleUuidCommand = new RelayCommand(GenerateSingleUuid);
            GenerateBulkUuidsCommand = new RelayCommand(GenerateBulkUuids, CanGenerateBulkUuids);
            CopySingleUuidCommand = new RelayCommand(CopySingleUuid, () => !string.IsNullOrEmpty(SingleUuid));
            CopyAllUuidsCommand = new RelayCommand(CopyAllUuids, () => GeneratedUuids.Any());
            ClearBulkUuidsCommand = new RelayCommand(ClearBulkUuids, () => GeneratedUuids.Any());

            FormatOptions = _uuidService.GetFormatOptions();
        }

        public string SingleUuid
        {
            get => _singleUuid;
            set
            {
                _singleUuid = value;
                OnPropertyChanged();
                ((RelayCommand)CopySingleUuidCommand).RaiseCanExecuteChanged();
            }
        }

        public string BulkCount
        {
            get => _bulkCount;
            set
            {
                _bulkCount = value;
                OnPropertyChanged();
                ((RelayCommand)GenerateBulkUuidsCommand).RaiseCanExecuteChanged();
            }
        }

        public string SelectedFormat
        {
            get => _selectedFormat;
            set
            {
                _selectedFormat = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<string> GeneratedUuids
        {
            get => _generatedUuids;
            set
            {
                _generatedUuids = value;
                OnPropertyChanged();
                UpdateBulkUuidsText();
            }
        }

        public string BulkUuidsText
        {
            get => _bulkUuidsText;
            set
            {
                _bulkUuidsText = value;
                OnPropertyChanged();
            }
        }

        public Dictionary<string, string> FormatOptions { get; }

        public ICommand GenerateSingleUuidCommand { get; }
        public ICommand GenerateBulkUuidsCommand { get; }
        public ICommand CopySingleUuidCommand { get; }
        public ICommand CopyAllUuidsCommand { get; }
        public ICommand ClearBulkUuidsCommand { get; }

        private void GenerateSingleUuid()
        {
            try
            {
                SingleUuid = _uuidService.GenerateSingleUuid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating UUID: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateBulkUuids()
        {
            try
            {
                if (int.TryParse(BulkCount, out int count))
                {
                    var uuids = _uuidService.GenerateMultipleUuids(count, SelectedFormat);
                    GeneratedUuids.Clear();
                    foreach (var uuid in uuids)
                    {
                        GeneratedUuids.Add(uuid);
                    }
                    UpdateBulkUuidsText();
                    ((RelayCommand)CopyAllUuidsCommand).RaiseCanExecuteChanged();
                    ((RelayCommand)ClearBulkUuidsCommand).RaiseCanExecuteChanged();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating UUIDs: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanGenerateBulkUuids()
        {
            return int.TryParse(BulkCount, out int count) && count > 0 && count <= 1000;
        }

        private void CopySingleUuid()
        {
            try
            {
                Clipboard.SetText(SingleUuid);
                MessageBox.Show("UUID copied to clipboard!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying to clipboard: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CopyAllUuids()
        {
            try
            {
                Clipboard.SetText(BulkUuidsText);
                MessageBox.Show($"{GeneratedUuids.Count} UUIDs copied to clipboard!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying to clipboard: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearBulkUuids()
        {
            GeneratedUuids.Clear();
            BulkUuidsText = string.Empty;
            ((RelayCommand)CopyAllUuidsCommand).RaiseCanExecuteChanged();
            ((RelayCommand)ClearBulkUuidsCommand).RaiseCanExecuteChanged();
        }

        private void UpdateBulkUuidsText()
        {
            BulkUuidsText = string.Join(Environment.NewLine, GeneratedUuids);
        }
    }
}