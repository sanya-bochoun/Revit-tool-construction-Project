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
                
                // Calculate total height of all horizontal grids to align with grid A
                double totalHeight = 0;
                foreach (double distance in gridData.HorizontalDistances)
                {
                    totalHeight += distance / 304.8; // Convert mm to feet
                }
                
                // Start from center minus half of total width and height
                // Vertical grids start position depends on tag position
                double startX = centerPosition.X - (totalWidth / 2);
                
                // Calculate start position based on tag position
                double startY;
                if (gridData.VerticalTagPosition == "Top")
                {
                    // Tag on top - start 1000mm below the first horizontal grid
                    double otherSideOffset = 1000.0 / 304.8; // Convert mm to feet
                    startY = centerPosition.Y - (totalHeight / 2) - otherSideOffset;
                }
                else // "Bottom"
                {
                    // Tag on bottom - start 3100mm below the first horizontal grid
                    double tagSideOffset = 3100.0 / 304.8; // Convert mm to feet
                    startY = centerPosition.Y - (totalHeight / 2) - tagSideOffset;
                }
                double currentX = startX;
                
                // Create first grid line (1) at calculated start point
                var firstGrid = CreateVerticalGrid("1", currentX, startY, gridData);
                if (firstGrid != null)
                {
                    createdGrids.Add(firstGrid.Id);
                }

                // Create remaining grid lines based on specified distances
                for (int i = 0; i < gridData.VerticalDistances.Count; i++)
                {
                    currentX += gridData.VerticalDistances[i] / 304.8; // Convert mm to feet
                    string gridName = (i + 2).ToString();
                    
                    var grid = CreateVerticalGrid(gridName, currentX, startY, gridData);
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
                // Horizontal grids start position depends on tag position
                double tagSideOffset = 2800.0 / 304.8; // Convert mm to feet
                double startY = centerPosition.Y - (totalHeight / 2);
                
                // Calculate start position based on tag position
                double startX;
                if (gridData.HorizontalTagPosition == "Left")
                {
                    // Tag on left - start 2800mm to the left of first vertical grid
                    startX = centerPosition.X - (totalWidth / 2) - tagSideOffset;
                }
                else // "Right"
                {
                    // Tag on right - start 1000mm to the left of first vertical grid
                    double rightSideOffset = 1000.0 / 304.8; // Convert mm to feet
                    startX = centerPosition.X - (totalWidth / 2) - rightSideOffset;
                }
                
                // Start from the top and work downwards
                // Calculate total height to start from the top
                double totalHeightForGrids = 0;
                foreach (double distance in gridData.HorizontalDistances)
                {
                    totalHeightForGrids += distance / 304.8; // Convert mm to feet
                }
                
                double currentY = startY + totalHeightForGrids; // Start from the top
                
                // Create first grid line (A) at the top
                var firstGrid = CreateHorizontalGrid("A", startX, currentY, gridData);
                if (firstGrid != null)
                {
                    createdGrids.Add(firstGrid.Id);
                }

                // Create remaining grid lines from top to bottom
                for (int i = 0; i < gridData.HorizontalDistances.Count; i++)
                {
                    currentY -= gridData.HorizontalDistances[i] / 304.8; // Move downwards
                    string gridName = ((char)('A' + i + 1)).ToString();
                    
                    var grid = CreateHorizontalGrid(gridName, startX, currentY, gridData);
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
        private Grid CreateVerticalGrid(string name, double x, double y, GridData gridData)
        {
            try
            {
                // คำนวณจุดเริ่มต้นและจุดสิ้นสุดของกริดไลน์
                var startPoint = new XYZ(x, y, 0);
                var endPoint = new XYZ(x, y + CalculateOverallGridYSpan(gridData), 0);

                // ตั้งค่าตำแหน่งป้ายกำกับตามการตั้งค่าของผู้ใช้
                if (gridData.VerticalTagPosition == "Bottom")
                {
                    // ป้ายกำกับอยู่ด้านล่าง - สร้างกริดไลน์จากล่างขึ้นบน
                    // Revit จะแสดงป้ายกำกับที่จุดเริ่มต้น (ล่าง) โดยอัตโนมัติ
                    var line = Line.CreateBound(startPoint, endPoint);
                    var grid = Grid.Create(_document, line);
                    grid.Name = name;
                    return grid;
                }
                else // "Top"
                {
                    // ป้ายกำกับอยู่ด้านบน - สร้างกริดไลน์จากบนลงล่าง
                    // Revit จะแสดงป้ายกำกับที่จุดเริ่มต้น (บน) โดยอัตโนมัติ
                    var line = Line.CreateBound(endPoint, startPoint);
                    var grid = Grid.Create(_document, line);
                    grid.Name = name;
                    return grid;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"ไม่สามารถสร้างกริดไลน์แนวตั้ง '{name}' ได้: {ex.Message}");
            }
        }

        /// <summary>
        /// สร้างกริดไลน์แนวนอนเดี่ยว
        /// </summary>
        private Grid CreateHorizontalGrid(string name, double x, double y, GridData gridData)
        {
            try
            {
                // คำนวณจุดเริ่มต้นและจุดสิ้นสุดของกริดไลน์
                var startPoint = new XYZ(x, y, 0);
                var endPoint = new XYZ(x + CalculateOverallGridXSpan(gridData), y, 0);

                // ตั้งค่าตำแหน่งป้ายกำกับตามการตั้งค่าของผู้ใช้
                if (gridData.HorizontalTagPosition == "Left")
                {
                    // ป้ายกำกับอยู่ด้านซ้าย - สร้างกริดไลน์จากซ้ายไปขวา
                    // Revit จะแสดงป้ายกำกับที่จุดเริ่มต้น (ซ้าย) โดยอัตโนมัติ
                    var line = Line.CreateBound(startPoint, endPoint);
                    var grid = Grid.Create(_document, line);
                    grid.Name = name;
                    return grid;
                }
                else // "Right"
                {
                    // ป้ายกำกับอยู่ด้านขวา - สร้างกริดไลน์จากขวาไปซ้าย
                    // Revit จะแสดงป้ายกำกับที่จุดเริ่มต้น (ขวา) โดยอัตโนมัติ
                    var line = Line.CreateBound(endPoint, startPoint);
                    var grid = Grid.Create(_document, line);
                    grid.Name = name;
                    return grid;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"ไม่สามารถสร้างกริดไลน์แนวนอน '{name}' ได้: {ex.Message}");
            }
        }

        /// <summary>
        /// Calculate the total span of the grid system along the Y-axis (height) based on horizontal grid distances.
        /// This determines the length of vertical grid lines.
        /// </summary>
        private double CalculateOverallGridYSpan(GridData gridData)
        {
            // Calculate total span along Y from user's horizontal distances
            double totalYSpan = 0;
            foreach (double distance in gridData.HorizontalDistances)
            {
                totalYSpan += distance / 304.8; // Convert mm to feet
            }
            
            // Add specific distances based on tag position
            double tagSideExtension = 3100.0 / 304.8; // Convert mm to feet (toward tag side)
            double otherSideExtension = 1000.0 / 304.8; // Convert mm to feet (away from tag side)
            
            return totalYSpan + tagSideExtension + otherSideExtension;
        }

        /// <summary>
        /// Calculate the total span of the grid system along the X-axis (width) based on vertical grid distances.
        /// This determines the length of horizontal grid lines.
        /// </summary>
        private double CalculateOverallGridXSpan(GridData gridData)
        {
            // Calculate total span along X from user's vertical distances
            double totalXSpan = 0;
            foreach (double distance in gridData.VerticalDistances)
            {
                totalXSpan += distance / 304.8; // Convert mm to feet
            }
            
            // Add specific distances based on tag position
            double tagSideExtension = 2800.0 / 304.8; // Convert mm to feet (toward tag side)
            double otherSideExtension = 1000.0 / 304.8; // Convert mm to feet (away from tag side)
            
            return totalXSpan + tagSideExtension + otherSideExtension;
        }

        /// <summary>
        /// Get the center position of the current view
        /// </summary>
        private XYZ GetViewCenterPosition()
        {
            try
            {
                // ย้ายโมเดลไปทางขวา 25.24 เมตร และขึ้นข้างบน 25.472 เมตร
                return new XYZ(25240.0 / 304.8, 25472.0 / 304.8, 0);
            }
            catch
            {
                return new XYZ(25240.0 / 304.8, 25472.0 / 304.8, 0);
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

                // Get all elements (grids and dimensions)
                var allElements = new List<ElementId>();
                allElements.AddRange(gridIds);
                
                // Get all dimensions in the view
                var dimensionCollector = new FilteredElementCollector(_document, _uiDocument.ActiveView.Id)
                    .OfClass(typeof(Dimension));
                allElements.AddRange(dimensionCollector.ToElementIds());

                if (allElements.Count == 0) return;

                // Calculate bounding box of all elements
                var boundingBox = GetElementsBoundingBox(allElements);
                if (boundingBox == null) return;

                // Calculate center point of all elements
                var centerPoint = new XYZ(
                    (boundingBox.Min.X + boundingBox.Max.X) / 2,
                    (boundingBox.Min.Y + boundingBox.Max.Y) / 2,
                    (boundingBox.Min.Z + boundingBox.Max.Z) / 2
                );

                // Try to fit the view to show all elements
                try
                {
                    // Use UI Document to show elements
                    _uiDocument.ShowElements(allElements);
                }
                catch
                {
                    // If ShowElements fails, just refresh the view
                    // This will at least make the elements visible
                }

                // Refresh the view to show the elements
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
        /// Get bounding box of multiple elements
        /// </summary>
        private BoundingBoxXYZ GetElementsBoundingBox(List<ElementId> elementIds)
        {
            try
            {
                if (elementIds == null || elementIds.Count == 0) return null;

                var firstElement = _document.GetElement(elementIds[0]);
                if (firstElement == null) return null;

                var boundingBox = firstElement.get_BoundingBox(_uiDocument.ActiveView);
                if (boundingBox == null) return null;

                var minPoint = boundingBox.Min;
                var maxPoint = boundingBox.Max;

                // Check all other elements
                for (int i = 1; i < elementIds.Count; i++)
                {
                    var element = _document.GetElement(elementIds[i]);
                    if (element == null) continue;

                    var elementBoundingBox = element.get_BoundingBox(_uiDocument.ActiveView);
                    if (elementBoundingBox == null) continue;

                    // Expand bounding box to include this element
                    minPoint = new XYZ(
                        Math.Min(minPoint.X, elementBoundingBox.Min.X),
                        Math.Min(minPoint.Y, elementBoundingBox.Min.Y),
                        Math.Min(minPoint.Z, elementBoundingBox.Min.Z)
                    );

                    maxPoint = new XYZ(
                        Math.Max(maxPoint.X, elementBoundingBox.Max.X),
                        Math.Max(maxPoint.Y, elementBoundingBox.Max.Y),
                        Math.Max(maxPoint.Z, elementBoundingBox.Max.Z)
                    );
                }

                return new BoundingBoxXYZ
                {
                    Min = minPoint,
                    Max = maxPoint
                };
            }
            catch
            {
                return null;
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

        /// <summary>
        /// Create aligned dimensions for vertical grids
        /// </summary>
        public List<ElementId> CreateAlignedVerticalDimensions(GridData gridData)
        {
            var createdDimensions = new List<ElementId>();
            var transaction = new Transaction(_document, "Create Aligned Vertical Dimensions");

            try
            {
                transaction.Start();

                // Get all vertical grids
                var verticalGrids = new FilteredElementCollector(_document)
                    .OfClass(typeof(Grid))
                    .Cast<Grid>()
                    .Where(g => char.IsDigit(g.Name[0]))
                    .OrderBy(g => g.Name)
                    .ToList();

                if (verticalGrids.Count < 2) return createdDimensions;

                // Calculate dimension line position
                var centerPosition = GetViewCenterPosition();
                double totalHeight = 0;
                foreach (double distance in gridData.HorizontalDistances)
                {
                    totalHeight += distance / 304.8; // Convert mm to feet
                }

                // Position dimension line based on tag position
                double dimensionY;
                if (gridData.VerticalTagPosition == "Top")
                {
                    // Dimension above grids - 2725mm - 300mm from grid A (moved down more)
                    dimensionY = centerPosition.Y + (totalHeight / 2) + (2425.0 / 304.8); // 2425mm above (moved down 600mm total)
                }
                else // "Bottom"
                {
                    // Dimension below grids - 2725mm - 300mm from grid A (moved down more)
                    dimensionY = centerPosition.Y - (totalHeight / 2) - (2425.0 / 304.8); // 2425mm below (moved down 600mm total)
                }

                // Create dimension line
                var startPoint = new XYZ(verticalGrids.First().Curve.GetEndPoint(0).X, dimensionY, 0);
                var endPoint = new XYZ(verticalGrids.Last().Curve.GetEndPoint(0).X, dimensionY, 0);
                var dimensionLine = Line.CreateBound(startPoint, endPoint);

                // Create dimension
                var referenceArray = new ReferenceArray();
                foreach (var grid in verticalGrids)
                {
                    referenceArray.Append(new Reference(grid));
                }
                
                var dimension = _document.Create.NewDimension(_uiDocument.ActiveView, dimensionLine, referenceArray);
                if (dimension != null)
                {
                    // Set dimension type properties
                    SetDimensionTypeProperties(dimension);
                    createdDimensions.Add(dimension.Id);
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.RollBack();
                throw new Exception($"Error creating aligned vertical dimensions: {ex.Message}");
            }

            return createdDimensions;
        }

        /// <summary>
        /// Create aligned dimensions for horizontal grids
        /// </summary>
        public List<ElementId> CreateAlignedHorizontalDimensions(GridData gridData)
        {
            var createdDimensions = new List<ElementId>();
            var transaction = new Transaction(_document, "Create Aligned Horizontal Dimensions");

            try
            {
                transaction.Start();

                // Get all horizontal grids
                var horizontalGrids = new FilteredElementCollector(_document)
                    .OfClass(typeof(Grid))
                    .Cast<Grid>()
                    .Where(g => char.IsLetter(g.Name[0]))
                    .OrderBy(g => g.Name)
                    .ToList();

                if (horizontalGrids.Count < 2) return createdDimensions;

                // Calculate dimension line position
                var centerPosition = GetViewCenterPosition();
                double totalWidth = 0;
                foreach (double distance in gridData.VerticalDistances)
                {
                    totalWidth += distance / 304.8; // Convert mm to feet
                }

                // Position dimension line based on tag position
                double dimensionX;
                if (gridData.HorizontalTagPosition == "Left")
                {
                    // Dimension to the left of grids - 2425mm - 300mm from grid 1 (moved right more)
                    dimensionX = centerPosition.X - (totalWidth / 2) - (2125.0 / 304.8); // 2125mm to the left (moved right 600mm total)
                }
                else // "Right"
                {
                    // Dimension to the right of grids - 2425mm + 300mm from grid 1 (moved right more)
                    dimensionX = centerPosition.X + (totalWidth / 2) + (2725.0 / 304.8); // 2725mm to the right (moved right 600mm total)
                }

                // Create dimension line
                var startPoint = new XYZ(dimensionX, horizontalGrids.First().Curve.GetEndPoint(0).Y, 0);
                var endPoint = new XYZ(dimensionX, horizontalGrids.Last().Curve.GetEndPoint(0).Y, 0);
                var dimensionLine = Line.CreateBound(startPoint, endPoint);

                // Create dimension
                var referenceArray = new ReferenceArray();
                foreach (var grid in horizontalGrids)
                {
                    referenceArray.Append(new Reference(grid));
                }
                
                var dimension = _document.Create.NewDimension(_uiDocument.ActiveView, dimensionLine, referenceArray);
                if (dimension != null)
                {
                    // Set dimension type properties
                    SetDimensionTypeProperties(dimension);
                    createdDimensions.Add(dimension.Id);
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.RollBack();
                throw new Exception($"Error creating aligned horizontal dimensions: {ex.Message}");
            }

            return createdDimensions;
        }

        /// <summary>
        /// Create total dimension for vertical grids (from first to last grid)
        /// </summary>
        public List<ElementId> CreateTotalVerticalDimension(GridData gridData)
        {
            var createdDimensions = new List<ElementId>();
            var transaction = new Transaction(_document, "Create Total Vertical Dimension");

            try
            {
                transaction.Start();

                // Get all vertical grids
                var verticalGrids = new FilteredElementCollector(_document)
                    .OfClass(typeof(Grid))
                    .Cast<Grid>()
                    .Where(g => char.IsDigit(g.Name[0]))
                    .OrderBy(g => g.Name)
                    .ToList();

                if (verticalGrids.Count < 2) return createdDimensions;

                // Calculate dimension line position (above the existing dimension)
                var centerPosition = GetViewCenterPosition();
                double totalHeight = 0;
                foreach (double distance in gridData.HorizontalDistances)
                {
                    totalHeight += distance / 304.8; // Convert mm to feet
                }

                // Position total dimension line above the existing dimension
                double dimensionY;
                if (gridData.VerticalTagPosition == "Top")
                {
                    // Total dimension above existing dimension - 2725mm from normal dimension (moved down more)
                    dimensionY = centerPosition.Y + (totalHeight / 2) + (2725.0 / 304.8); // 2725mm above (moved down 600mm total)
                }
                else // "Bottom"
                {
                    // Total dimension above grids (since existing dimension is below) - 2725mm - 300mm from grid A (moved down more)
                    dimensionY = centerPosition.Y + (totalHeight / 2) + (2425.0 / 304.8); // 2425mm above (moved down 600mm total)
                }

                // Create dimension line from first to last grid
                var firstGrid = verticalGrids.First();
                var lastGrid = verticalGrids.Last();
                var startPoint = new XYZ(firstGrid.Curve.GetEndPoint(0).X, dimensionY, 0);
                var endPoint = new XYZ(lastGrid.Curve.GetEndPoint(0).X, dimensionY, 0);
                var dimensionLine = Line.CreateBound(startPoint, endPoint);

                // Create dimension with only first and last grid
                var referenceArray = new ReferenceArray();
                referenceArray.Append(new Reference(firstGrid));
                referenceArray.Append(new Reference(lastGrid));
                
                var dimension = _document.Create.NewDimension(_uiDocument.ActiveView, dimensionLine, referenceArray);
                if (dimension != null)
                {
                    // Set dimension type properties
                    SetDimensionTypeProperties(dimension);
                    createdDimensions.Add(dimension.Id);
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.RollBack();
                throw new Exception($"Error creating total vertical dimension: {ex.Message}");
            }

            return createdDimensions;
        }

        /// <summary>
        /// Create total dimension for horizontal grids (from first to last grid)
        /// </summary>
        public List<ElementId> CreateTotalHorizontalDimension(GridData gridData)
        {
            var createdDimensions = new List<ElementId>();
            var transaction = new Transaction(_document, "Create Total Horizontal Dimension");

            try
            {
                transaction.Start();

                // Get all horizontal grids
                var horizontalGrids = new FilteredElementCollector(_document)
                    .OfClass(typeof(Grid))
                    .Cast<Grid>()
                    .Where(g => char.IsLetter(g.Name[0]))
                    .OrderBy(g => g.Name)
                    .ToList();

                if (horizontalGrids.Count < 2) return createdDimensions;

                // Calculate dimension line position (to the side of existing dimension)
                var centerPosition = GetViewCenterPosition();
                double totalWidth = 0;
                foreach (double distance in gridData.VerticalDistances)
                {
                    totalWidth += distance / 304.8; // Convert mm to feet
                }

                // Position total dimension line to the side of existing dimension
                double dimensionX;
                if (gridData.HorizontalTagPosition == "Left")
                {
                    // Total dimension to the left of existing dimension - 2425mm from normal dimension (moved right more)
                    dimensionX = centerPosition.X - (totalWidth / 2) - (2425.0 / 304.8); // 2425mm to the left (moved right 600mm total)
                }
                else // "Right"
                {
                    // Total dimension to the right of existing dimension - 2425mm + 300mm + 300mm from normal dimension (moved right more)
                    dimensionX = centerPosition.X + (totalWidth / 2) + (3025.0 / 304.8); // 3025mm to the right (moved right 600mm total)
                }

                // Create dimension line from first to last grid
                var firstGrid = horizontalGrids.First();
                var lastGrid = horizontalGrids.Last();
                var startPoint = new XYZ(dimensionX, firstGrid.Curve.GetEndPoint(0).Y, 0);
                var endPoint = new XYZ(dimensionX, lastGrid.Curve.GetEndPoint(0).Y, 0);
                var dimensionLine = Line.CreateBound(startPoint, endPoint);

                // Create dimension with only first and last grid
                var referenceArray = new ReferenceArray();
                referenceArray.Append(new Reference(firstGrid));
                referenceArray.Append(new Reference(lastGrid));
                
                var dimension = _document.Create.NewDimension(_uiDocument.ActiveView, dimensionLine, referenceArray);
                if (dimension != null)
                {
                    // Set dimension type properties
                    SetDimensionTypeProperties(dimension);
                    createdDimensions.Add(dimension.Id);
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.RollBack();
                throw new Exception($"Error creating total horizontal dimension: {ex.Message}");
            }

            return createdDimensions;
        }

        /// <summary>
        /// Create all aligned dimensions (both vertical and horizontal) including total dimensions
        /// </summary>
        public List<ElementId> CreateAllAlignedDimensions(GridData gridData)
        {
            var allDimensions = new List<ElementId>();
            
            // Create vertical dimensions
            var verticalDimensions = CreateAlignedVerticalDimensions(gridData);
            allDimensions.AddRange(verticalDimensions);
            
            // Create horizontal dimensions
            var horizontalDimensions = CreateAlignedHorizontalDimensions(gridData);
            allDimensions.AddRange(horizontalDimensions);
            
            // Create total vertical dimension
            var totalVerticalDimension = CreateTotalVerticalDimension(gridData);
            allDimensions.AddRange(totalVerticalDimension);
            
            // Create total horizontal dimension
            var totalHorizontalDimension = CreateTotalHorizontalDimension(gridData);
            allDimensions.AddRange(totalHorizontalDimension);
            
            return allDimensions;
        }

        /// <summary>
        /// Set dimension type properties
        /// </summary>
        private void SetDimensionTypeProperties(Dimension dimension)
        {
            try
            {
                // Get dimension type
                var dimensionType = dimension.DimensionType;
                
                // Set Line Weight = 1
                var lineWeightParam = dimensionType.get_Parameter(BuiltInParameter.LINE_PEN);
                if (lineWeightParam != null && !lineWeightParam.IsReadOnly)
                {
                    lineWeightParam.Set(1);
                }
                
                // Note: Tick Mark and Tick Mark Line Weight properties
                // may need to be set manually in Revit Type Properties dialog
                // as they might not be accessible via API in all Revit versions
            }
            catch
            {
                // Ignore errors in setting dimension properties
                // Some properties might not be available in all Revit versions
            }
        }
    }
}
