using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using RevitAPITrainingLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiCreateElements
{
    [Transaction(TransactionMode.Manual)]
    public class Main : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                UIApplication uiApplication = commandData.Application;
                UIDocument uIDocument = uiApplication.ActiveUIDocument;
                Document document = uIDocument.Document;

                Level level_1 = LevelsUtils.GetLevelToUse(commandData, "Уровень 1");
                Level level_2 = LevelsUtils.GetLevelToUse(commandData, "Уровень 2");
                List<Wall> walls = null;

                //Создание стен
                walls = WallsUtils.CreateWalls(commandData, level_1, level_2);

                //Вставка двери в стену                
                FamilyInstanceUtils
                    .InsertFamilyInstance(commandData, 
                    FamilySymbolsUtils.GetDoorsFamilySymbols(commandData), 
                    WallsUtils.CoordCenterToInsert(walls[0]), 
                    level_1, 
                    walls[0]);

                //Вставка окон в стены
                for (int i = 1; i < walls.Count; i++)
                {
                    FamilyInstanceUtils
                    .InsertFamilyInstance(commandData,
                    FamilySymbolsUtils.GetWindowsFamilySymbols(commandData),
                    SelectionUtils.GetElementCenter(walls[i]),
                    level_1,
                    walls[i]);
                }

                //Создание крыши
                RoofsUtils.CreateRoofExtrusion(commandData, level_2, walls);                

            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }

            return Result.Succeeded;
        }
    }
}
