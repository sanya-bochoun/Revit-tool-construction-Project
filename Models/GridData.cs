using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace RevitStructureTools.Models
{
    /// <summary>
    /// ข้อมูลสำหรับการสร้างกริดไลน์
    /// </summary>
    public class GridData : INotifyPropertyChanged
    {
        private List<double> _verticalDistances;
        private List<double> _horizontalDistances;
        private string _verticalPrefix;
        private string _horizontalPrefix;
        private double _startX;
        private double _startY;

        public GridData()
        {
            _verticalDistances = new List<double> { 3.00, 2.20, 3.00, 2.80 };
            _horizontalDistances = new List<double> { 4.10, 3.20, 3.10, 1.30, 0.30 };
            _verticalPrefix = "";
            _horizontalPrefix = "";
            _startX = 0.0;
            _startY = 0.0;
        }

        /// <summary>
        /// ระยะห่างระหว่างกริดไลน์แนวตั้ง (เมตร)
        /// </summary>
        public List<double> VerticalDistances
        {
            get => _verticalDistances;
            set
            {
                _verticalDistances = value;
                OnPropertyChanged(nameof(VerticalDistances));
            }
        }

        /// <summary>
        /// ระยะห่างระหว่างกริดไลน์แนวนอน (เมตร)
        /// </summary>
        public List<double> HorizontalDistances
        {
            get => _horizontalDistances;
            set
            {
                _horizontalDistances = value;
                OnPropertyChanged(nameof(HorizontalDistances));
            }
        }

        /// <summary>
        /// คำนำหน้าสำหรับกริดไลน์แนวตั้ง (เช่น "1", "2", "3"...)
        /// </summary>
        public string VerticalPrefix
        {
            get => _verticalPrefix;
            set
            {
                _verticalPrefix = value;
                OnPropertyChanged(nameof(VerticalPrefix));
            }
        }

        /// <summary>
        /// คำนำหน้าสำหรับกริดไลน์แนวนอน (เช่น "A", "B", "C"...)
        /// </summary>
        public string HorizontalPrefix
        {
            get => _horizontalPrefix;
            set
            {
                _horizontalPrefix = value;
                OnPropertyChanged(nameof(HorizontalPrefix));
            }
        }

        /// <summary>
        /// จุดเริ่มต้น X (เมตร)
        /// </summary>
        public double StartX
        {
            get => _startX;
            set
            {
                _startX = value;
                OnPropertyChanged(nameof(StartX));
            }
        }

        /// <summary>
        /// จุดเริ่มต้น Y (เมตร)
        /// </summary>
        public double StartY
        {
            get => _startY;
            set
            {
                _startY = value;
                OnPropertyChanged(nameof(StartY));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
