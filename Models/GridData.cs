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
        private string _verticalTagPosition;
        private string _horizontalTagPosition;
        private int _verticalGridCount;
        private int _horizontalGridCount;
        private double _defaultVerticalDistance;
        private double _defaultHorizontalDistance;

        public GridData()
        {
            _verticalGridCount = 5;
            _horizontalGridCount = 6;
            _defaultVerticalDistance = 3000.0; // 3000mm default
            _defaultHorizontalDistance = 3000.0; // 3000mm default
            
            // Initialize with default values
            InitializeDefaultDistances();
            
            _verticalPrefix = "";
            _horizontalPrefix = "";
            _startX = 0.0;
            _startY = 0.0;
            _verticalTagPosition = "Top";
            _horizontalTagPosition = "Left";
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

        /// <summary>
        /// ตำแหน่งป้ายกำกับกริดแนวตั้ง ("Top" หรือ "Bottom")
        /// </summary>
        public string VerticalTagPosition
        {
            get => _verticalTagPosition;
            set
            {
                _verticalTagPosition = value;
                OnPropertyChanged(nameof(VerticalTagPosition));
            }
        }

        /// <summary>
        /// ตำแหน่งป้ายกำกับกริดแนวนอน ("Left" หรือ "Right")
        /// </summary>
        public string HorizontalTagPosition
        {
            get => _horizontalTagPosition;
            set
            {
                _horizontalTagPosition = value;
                OnPropertyChanged(nameof(HorizontalTagPosition));
            }
        }

        /// <summary>
        /// จำนวนกริดแนวตั้ง
        /// </summary>
        public int VerticalGridCount
        {
            get => _verticalGridCount;
            set
            {
                _verticalGridCount = value;
                UpdateVerticalDistances();
                OnPropertyChanged(nameof(VerticalGridCount));
            }
        }

        /// <summary>
        /// จำนวนกริดแนวนอน
        /// </summary>
        public int HorizontalGridCount
        {
            get => _horizontalGridCount;
            set
            {
                _horizontalGridCount = value;
                UpdateHorizontalDistances();
                OnPropertyChanged(nameof(HorizontalGridCount));
            }
        }

        /// <summary>
        /// ระยะห่างเริ่มต้นสำหรับกริดแนวตั้ง (มิลลิเมตร)
        /// </summary>
        public double DefaultVerticalDistance
        {
            get => _defaultVerticalDistance;
            set
            {
                _defaultVerticalDistance = value;
                UpdateVerticalDistances();
                OnPropertyChanged(nameof(DefaultVerticalDistance));
            }
        }

        /// <summary>
        /// ระยะห่างเริ่มต้นสำหรับกริดแนวนอน (มิลลิเมตร)
        /// </summary>
        public double DefaultHorizontalDistance
        {
            get => _defaultHorizontalDistance;
            set
            {
                _defaultHorizontalDistance = value;
                UpdateHorizontalDistances();
                OnPropertyChanged(nameof(DefaultHorizontalDistance));
            }
        }

        /// <summary>
        /// เริ่มต้นระยะห่างด้วยค่าเริ่มต้น
        /// </summary>
        private void InitializeDefaultDistances()
        {
            UpdateVerticalDistances();
            UpdateHorizontalDistances();
        }

        /// <summary>
        /// อัปเดตระยะห่างกริดแนวตั้งตามจำนวนกริด
        /// </summary>
        private void UpdateVerticalDistances()
        {
            _verticalDistances = new List<double>();
            for (int i = 0; i < _verticalGridCount - 1; i++)
            {
                _verticalDistances.Add(_defaultVerticalDistance);
            }
            OnPropertyChanged(nameof(VerticalDistances));
        }

        /// <summary>
        /// อัปเดตระยะห่างกริดแนวนอนตามจำนวนกริด
        /// </summary>
        private void UpdateHorizontalDistances()
        {
            _horizontalDistances = new List<double>();
            for (int i = 0; i < _horizontalGridCount - 1; i++)
            {
                _horizontalDistances.Add(_defaultHorizontalDistance);
            }
            OnPropertyChanged(nameof(HorizontalDistances));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
