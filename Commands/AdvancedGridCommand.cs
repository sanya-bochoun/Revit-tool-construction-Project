using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitStructureTools.Services;

namespace RevitStructureTools.Commands
{
    /// <summary>
    /// Advanced Command for Grid Creation with Input Fields
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class AdvancedGridCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var uiApp = commandData.Application;
                var uiDoc = uiApp.ActiveUIDocument;
                var doc = uiDoc.Document;

                // Check if document is open
                if (doc == null)
                {
                    TaskDialog.Show("Error", "Please open a Revit document before using this tool");
                    return Result.Failed;
                }

                // Show input dialog for grid parameters
                var inputDialog = new GridInputDialog();
                var inputResult = inputDialog.ShowDialog();

                if (inputResult != true)
                {
                    return Result.Cancelled;
                }

                // Get user input for grid parameters
                var gridData = inputDialog.GridData;
                if (gridData == null)
                {
                    return Result.Cancelled;
                }

                // Show grid type selection
                var typeDialog = new TaskDialog("Grid Generator - Select Type");
                typeDialog.MainContent = "Select grid line creation type:";
                typeDialog.CommonButtons = TaskDialogCommonButtons.Cancel;
                
                typeDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Create Vertical Grids", "Create vertical grid lines (1, 2, 3, 4, 5)");
                typeDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "Create Horizontal Grids", "Create horizontal grid lines (A, B, C, D, E, F)");
                typeDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink3, "Create All Grids", "Create both vertical and horizontal grid lines");

                var typeResult = typeDialog.Show();

                if (typeResult == TaskDialogResult.Cancel)
                {
                    return Result.Cancelled;
                }

                var gridService = new GridService(doc, uiDoc);

                List<ElementId> createdGrids = new List<ElementId>();

                switch (typeResult)
                {
                    case TaskDialogResult.CommandLink1: // Vertical
                        createdGrids = gridService.CreateVerticalGrids(gridData);
                        gridService.CenterViewOnGrids(createdGrids);
                        TaskDialog.Show("Success", $"Created {createdGrids.Count} vertical grid lines successfully and centered view");
                        break;

                    case TaskDialogResult.CommandLink2: // Horizontal
                        createdGrids = gridService.CreateHorizontalGrids(gridData);
                        gridService.CenterViewOnGrids(createdGrids);
                        TaskDialog.Show("Success", $"Created {createdGrids.Count} horizontal grid lines successfully and centered view");
                        break;

                    case TaskDialogResult.CommandLink3: // All
                        var verticalGrids = gridService.CreateVerticalGrids(gridData);
                        var horizontalGrids = gridService.CreateHorizontalGrids(gridData);
                        var allGrids = new List<ElementId>();
                        allGrids.AddRange(verticalGrids);
                        allGrids.AddRange(horizontalGrids);
                        
                        // Create aligned dimensions
                        var dimensions = gridService.CreateAllAlignedDimensions(gridData);
                        
                        // Center view on all elements (grids and dimensions)
                        gridService.CenterViewOnGrids(allGrids);
                        TaskDialog.Show("Success", $"Created {verticalGrids.Count} vertical and {horizontalGrids.Count} horizontal grid lines with {dimensions.Count} aligned dimensions successfully and centered view");
                        break;
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = $"Error: {ex.Message}";
                return Result.Failed;
            }
        }

    }
}
