using System;
using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitStructureTools.Views;
using RevitStructureTools.ViewModels;
using RevitStructureTools.Services;

namespace RevitStructureTools.Commands
{
    /// <summary>
    /// Command สำหรับสร้างกริดไลน์
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class GridGeneratorCommand : IExternalCommand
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

                // สร้าง ViewModel และ Service
                var gridService = new GridService(doc, uiDoc);
                var viewModel = new GridGeneratorViewModel(gridService);

                // สร้างและแสดง UI
                var view = new GridGeneratorView();
                view.DataContext = viewModel;

                // แสดงเป็น Dialog
                view.ShowDialog();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = $"เกิดข้อผิดพลาด: {ex.Message}";
                return Result.Failed;
            }
        }
    }

    /// <summary>
    /// Command สำหรับสร้างกริดไลน์แนวตั้งเท่านั้น
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class VerticalGridCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var uiApp = commandData.Application;
                var uiDoc = uiApp.ActiveUIDocument;
                var doc = uiDoc.Document;

                if (doc == null)
                {
                    TaskDialog.Show("ข้อผิดพลาด", "กรุณาเปิดเอกสาร Revit ก่อนใช้งานเครื่องมือนี้");
                    return Result.Failed;
                }

                var gridService = new GridService(doc, uiDoc);
                var gridData = new Models.GridData();

                // สร้างกริดไลน์แนวตั้ง
                var createdGrids = gridService.CreateVerticalGrids(gridData);

                TaskDialog.Show("สำเร็จ", $"สร้างกริดไลน์แนวตั้งเรียบร้อยแล้ว จำนวน {createdGrids.Count} เส้น");

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = $"เกิดข้อผิดพลาด: {ex.Message}";
                return Result.Failed;
            }
        }
    }

    /// <summary>
    /// Command สำหรับสร้างกริดไลน์แนวนอนเท่านั้น
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class HorizontalGridCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var uiApp = commandData.Application;
                var uiDoc = uiApp.ActiveUIDocument;
                var doc = uiDoc.Document;

                if (doc == null)
                {
                    TaskDialog.Show("ข้อผิดพลาด", "กรุณาเปิดเอกสาร Revit ก่อนใช้งานเครื่องมือนี้");
                    return Result.Failed;
                }

                var gridService = new GridService(doc, uiDoc);
                var gridData = new Models.GridData();

                // สร้างกริดไลน์แนวนอน
                var createdGrids = gridService.CreateHorizontalGrids(gridData);

                TaskDialog.Show("สำเร็จ", $"สร้างกริดไลน์แนวนอนเรียบร้อยแล้ว จำนวน {createdGrids.Count} เส้น");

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
