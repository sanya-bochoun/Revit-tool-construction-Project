using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitStructureTools.Services;

namespace RevitStructureTools.Commands
{
    /// <summary>
    /// Command แบบง่ายสำหรับสร้างกริดไลน์ (ใช้ TaskDialog)
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class EasyGridCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var uiApp = commandData.Application;
                var uiDoc = uiApp.ActiveUIDocument;
                var doc = uiDoc.Document;

                // ตรวจสอบว่ามีเอกสารเปิดอยู่หรือไม่
                if (doc == null)
                {
                    TaskDialog.Show("ข้อผิดพลาด", "กรุณาเปิดเอกสาร Revit ก่อนใช้งานเครื่องมือนี้");
                    return Result.Failed;
                }

                // แสดงหน้าต่างเลือกประเภทการสร้าง
                var dialog = new TaskDialog("เครื่องมือสร้างกริดไลน์");
                dialog.MainContent = "เลือกประเภทการสร้างกริดไลน์:";
                dialog.CommonButtons = TaskDialogCommonButtons.Cancel;
                
                dialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "สร้างกริดไลน์แนวตั้ง", "สร้างกริดไลน์แนวตั้ง (1, 2, 3, 4, 5)");
                dialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "สร้างกริดไลน์แนวนอน", "สร้างกริดไลน์แนวนอน (A, B, C, D, E, F)");
                dialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink3, "สร้างกริดไลน์ทั้งหมด", "สร้างกริดไลน์ทั้งแนวตั้งและแนวนอน");

                var result = dialog.Show();

                if (result == TaskDialogResult.Cancel)
                {
                    return Result.Cancelled;
                }

                var gridService = new GridService(doc, uiDoc);
                var gridData = new Models.GridData();

                List<ElementId> createdGrids = new List<ElementId>();

                switch (result)
                {
                    case TaskDialogResult.CommandLink1: // Vertical
                        createdGrids = gridService.CreateVerticalGrids(gridData);
                        TaskDialog.Show("สำเร็จ", $"สร้างกริดไลน์แนวตั้งเรียบร้อยแล้ว จำนวน {createdGrids.Count} เส้น");
                        break;

                    case TaskDialogResult.CommandLink2: // Horizontal
                        createdGrids = gridService.CreateHorizontalGrids(gridData);
                        TaskDialog.Show("สำเร็จ", $"สร้างกริดไลน์แนวนอนเรียบร้อยแล้ว จำนวน {createdGrids.Count} เส้น");
                        break;

                    case TaskDialogResult.CommandLink3: // All
                        var verticalGrids = gridService.CreateVerticalGrids(gridData);
                        var horizontalGrids = gridService.CreateHorizontalGrids(gridData);
                        TaskDialog.Show("สำเร็จ", $"สร้างกริดไลน์เรียบร้อยแล้ว แนวตั้ง {verticalGrids.Count} เส้น แนวนอน {horizontalGrids.Count} เส้น");
                        break;
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = $"เกิดข้อผิดพลาด: {ex.Message}";
                return Result.Failed;
            }
        }
    }
}
