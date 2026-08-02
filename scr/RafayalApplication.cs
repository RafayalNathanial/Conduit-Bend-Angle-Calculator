using System;
using System.Reflection;
using Autodesk.Revit.UI;

namespace RafayalTools
{
    public class RafayalApplication : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            string tabName = "RafayalTab";

            try
            {
                application.CreateRibbonTab(tabName);
            }
            catch (Exception)
            {
                // Tab already exists (e.g. app restarted without full Revit restart) - ignore.
            }

            RibbonPanel panel = application.CreateRibbonPanel(tabName, "ElecTools");

            string thisAssemblyPath = Assembly.GetExecutingAssembly().Location;

            PushButtonData buttonData = new PushButtonData(
                "BendCounterButton",
                "Bend Counter",
                thisAssemblyPath,
                "RafayalTools.BendCounterCommand"
            );

            buttonData.ToolTip =
                "Select a full conduit run (segments + elbow fittings), then click this " +
                "button. Reports total bend count, breakdown by angle, and the total " +
                "combined bend angle (e.g. 45 + 90 = 135).";

            panel.AddItem(buttonData);

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
