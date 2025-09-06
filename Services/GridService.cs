using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitStructureTools.Models;

namespace RevitStructureTools.Services
{
    /// <summary>
    /// บริการสำหรับการสร้างกริดไลน์ใน Revit
    /// </summary>
    public class GridService
    {
        private readonly Document _document;
        private readonly UIDocument _uiDocument;

        public GridService(Document document, UIDocument uiDocument)
        {
            _document = document;
            _uiDocument = uiDocument;
        }

        /// <summary>
        /// Create vertical grid lines
        /// </summary>
        /// <param name="gridData">Grid data</param>
        /// <returns>List of created Grid elements</returns>
        public List<ElementId> CreateVerticalGrids(GridData gridData)
        {
            var createdGrids = new List<ElementId>();
            var transaction = new Transaction(_document, "Create Vertical Grid Lines");

            try
            {
                transaction.Start();

                // Calculate center position of the view
                var centerPosition = GetViewCenterPosition();
                
                // Calculate total width of all vertical grids
                double totalWidth = 0;
                foreach (double distance in gridData.VerticalDistances)
                {
                    totalWidth += distance / 304.8; // Convert mm to feet
                }
                
                // Start from center minus half of total width
                double startX = centerPosition.X - (totalWidth / 2);
                double currentX = startX;
                
                // Create first grid line (1) at calculated start point
                var firstGrid = CreateVerticalGrid("1", currentX, centerPosition.Y);
                if (firstGrid != null)
                {
                    createdGrids.Add(firstGrid.Id);
                }

                // Create remaining grid lines based on specified distances
                for (int i = 0; i < gridData.VerticalDistances.Count; i++)
                {
                    currentX += gridData.VerticalDistances[i] / 304.8; // Convert mm to feet
                    string gridName = (i + 2).ToString();
                    
                    var grid = CreateVerticalGrid(gridName, currentX, centerPosition.Y);
                    if (grid != null)
                    {
                        createdGrids.Add(grid.Id);
                    }
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.RollBack();
                throw new Exception($"Error creating vertical grid lines: {ex.Message}");
            }

            return createdGrids;
        }

        /// <summary>
        /// Create horizontal grid lines
        /// </summary>
        /// <param name="gridData">Grid data</param>
        /// <returns>List of created Grid elements</returns>
        public List<ElementId> CreateHorizontalGrids(GridData gridData)
        {
            var createdGrids = new List<ElementId>();
            var transaction = new Transaction(_document, "Create Horizontal Grid Lines");

            try
            {
                transaction.Start();

                // Calculate center position of the view
                var centerPosition = GetViewCenterPosition();
                
                // Calculate total height of all horizontal grids
                double totalHeight = 0;
                foreach (double distance in gridData.HorizontalDistances)
                {
                    totalHeight += distance / 304.8; // Convert mm to feet
                }
                
                // Calculate total width of all vertical grids for alignment
                double totalWidth = 0;
                foreach (double distance in gridData.VerticalDistances)
                {
                    totalWidth += distance / 304.8; // Convert mm to feet
                }
                
                // Start from center minus half of total height and width
                double startY = centerPosition.Y - (totalHeight / 2);
                double startX = centerPosition.X - (totalWidth / 2);
                double currentY = startY;
                
                // Create first grid line (A) at calculated start point
                var firstGrid = CreateHorizontalGrid("A", startX, currentY);
                if (firstGrid != null)
                {
                    createdGrids.Add(firstGrid.Id);
                }

                // Create remaining grid lines based on specified distances
                for (int i = 0; i < gridData.HorizontalDistances.Count; i++)
                {
                    currentY += gridData.HorizontalDistances[i] / 304.8; // Convert mm to feet
                    string gridName = ((char)('A' + i + 1)).ToString();
                    
                    var grid = CreateHorizontalGrid(gridName, startX, currentY);
                    if (grid != null)
                    {
                        createdGrids.Add(grid.Id);
                    }
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.RollBack();
                throw new Exception($"Error creating horizontal grid lines: {ex.Message}");
            }

            return createdGrids;
        }

        /// <summary>
        /// สร้างกริดไลน์แนวตั้งเดี่ยว
        /// </summary>
        private Grid CreateVerticalGrid(string name, double x, double y)
        {
            try
            {
                // คำนวณจุดเริ่มต้นและจุดสิ้นสุดของกริดไลน์
                var startPoint = new XYZ(x, y, 0);
                var endPoint = new XYZ(x, y + GetTotalHeight(), 0);

                // สร้างกริดไลน์
                var line = Line.CreateBound(startPoint, endPoint);
                var grid = Grid.Create(_document, line);
                grid.Name = name;

                return grid;
            }
            catch (Exception ex)
            {
                throw new Exception($"ไม่สามารถสร้างกริดไลน์แนวตั้ง '{name}' ได้: {ex.Message}");
            }
        }

        /// <summary>
        /// สร้างกริดไลน์แนวนอนเดี่ยว
        /// </summary>
        private Grid CreateHorizontalGrid(string name, double x, double y)
        {
            try
            {
                // คำนวณจุดเริ่มต้นและจุดสิ้นสุดของกริดไลน์
                var startPoint = new XYZ(x, y, 0);
                var endPoint = new XYZ(x + GetTotalWidth(), y, 0);

                // สร้างกริดไลน์
                var line = Line.CreateBound(startPoint, endPoint);
                var grid = Grid.Create(_document, line);
                grid.Name = name;

                return grid;
            }
            catch (Exception ex)
            {
                throw new Exception($"ไม่สามารถสร้างกริดไลน์แนวนอน '{name}' ได้: {ex.Message}");
            }
        }

        /// <summary>
        /// Calculate total height of horizontal grid lines
        /// </summary>
        private double GetTotalHeight()
        {
            // Use a fixed size to ensure all grids intersect properly
            return 10000.0 / 304.8; // Convert mm to feet (10 meters = 32.8 feet)
        }

        /// <summary>
        /// Calculate total width of vertical grid lines
        /// </summary>
        private double GetTotalWidth()
        {
            // Use the same size as height to ensure all grids intersect properly
            return 10000.0 / 304.8; // Convert mm to feet (10 meters = 32.8 feet)
        }

        /// <summary>
        /// Get the center position of the current view
        /// </summary>
        private XYZ GetViewCenterPosition()
        {
            try
            {

                return new XYZ(0, 0, 0);
            }
            catch
            {

                return new XYZ(0, 0, 0);
            }
        }

        /// <summary>
        /// Center the view on the created grids
        /// </summary>
        public void CenterViewOnGrids(List<ElementId> gridIds)
        {
            try
            {
                if (gridIds == null || gridIds.Count == 0) return;

                // Refresh the view to show the new grids
                _uiDocument.RefreshActiveView();
                
                // Select all created grids so user can see them
                try
                {
                    var selection = _uiDocument.Selection;
                    selection.SetElementIds(gridIds);
                }
                catch
                {
                    // If selection fails, just refresh the view
                    _uiDocument.RefreshActiveView();
                }
            }
            catch
            {
                // Ignore errors in view centering
            }
        }

        /// <summary>
        /// Check if grid name already exists
        /// </summary>
        public bool IsGridNameExists(string name)
        {
            var collector = new FilteredElementCollector(_document);
            var grids = collector.OfClass(typeof(Grid)).Cast<Grid>();
            
            return grids.Any(g => g.Name == name);
        }
    }
}
