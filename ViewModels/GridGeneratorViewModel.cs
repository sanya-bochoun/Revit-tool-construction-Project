using System;
using System.ComponentModel;
using System.Windows.Input;
using RevitStructureTools.Models;
using RevitStructureTools.Services;

namespace RevitStructureTools.ViewModels
{
    /// <summary>
    /// ViewModel สำหรับ Grid Generator UI
    /// </summary>
    public class GridGeneratorViewModel : INotifyPropertyChanged
    {
        private readonly GridService _gridService;
        private GridData _gridData;
        private string _statusMessage;
        private bool _isGenerating;

        public GridGeneratorViewModel(GridService gridService)
        {
            _gridService = gridService;
            _gridData = new GridData();
            _statusMessage = "พร้อมใช้งาน";
            _isGenerating = false;

            // สร้าง Commands
            GenerateVerticalGridsCommand = new RelayCommand(GenerateVerticalGrids, (p) => CanExecute);
            GenerateHorizontalGridsCommand = new RelayCommand(GenerateHorizontalGrids, (p) => CanExecute);
            GenerateAllGridsCommand = new RelayCommand(GenerateAllGrids, (p) => CanExecute);
        }

        public GridData GridData
        {
            get => _gridData;
            set
            {
                _gridData = value;
                OnPropertyChanged(nameof(GridData));
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        public bool IsGenerating
        {
            get => _isGenerating;
            set
            {
                _isGenerating = value;
                OnPropertyChanged(nameof(IsGenerating));
                OnPropertyChanged(nameof(CanExecute));
            }
        }

        public bool CanExecute => !IsGenerating;

        // Commands
        public ICommand GenerateVerticalGridsCommand { get; }
        public ICommand GenerateHorizontalGridsCommand { get; }
        public ICommand GenerateAllGridsCommand { get; }

        private void GenerateVerticalGrids(object parameter)
        {
            try
            {
                IsGenerating = true;
                StatusMessage = "กำลังสร้างกริดไลน์แนวตั้ง...";

                var createdGrids = _gridService.CreateVerticalGrids(GridData);
                
                StatusMessage = $"สร้างกริดไลน์แนวตั้งเรียบร้อยแล้ว จำนวน {createdGrids.Count} เส้น";
            }
            catch (Exception ex)
            {
                StatusMessage = $"เกิดข้อผิดพลาด: {ex.Message}";
            }
            finally
            {
                IsGenerating = false;
            }
        }

        private void GenerateHorizontalGrids(object parameter)
        {
            try
            {
                IsGenerating = true;
                StatusMessage = "กำลังสร้างกริดไลน์แนวนอน...";

                var createdGrids = _gridService.CreateHorizontalGrids(GridData);
                
                StatusMessage = $"สร้างกริดไลน์แนวนอนเรียบร้อยแล้ว จำนวน {createdGrids.Count} เส้น";
            }
            catch (Exception ex)
            {
                StatusMessage = $"เกิดข้อผิดพลาด: {ex.Message}";
            }
            finally
            {
                IsGenerating = false;
            }
        }

        private void GenerateAllGrids(object parameter)
        {
            try
            {
                IsGenerating = true;
                StatusMessage = "กำลังสร้างกริดไลน์ทั้งหมด...";

                var verticalGrids = _gridService.CreateVerticalGrids(GridData);
                var horizontalGrids = _gridService.CreateHorizontalGrids(GridData);
                
                StatusMessage = $"สร้างกริดไลน์เรียบร้อยแล้ว แนวตั้ง {verticalGrids.Count} เส้น แนวนอน {horizontalGrids.Count} เส้น";
            }
            catch (Exception ex)
            {
                StatusMessage = $"เกิดข้อผิดพลาด: {ex.Message}";
            }
            finally
            {
                IsGenerating = false;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// RelayCommand สำหรับ MVVM Pattern
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute?.Invoke(parameter) ?? true;
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }
    }
}