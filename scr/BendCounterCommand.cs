using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace RafayalTools
{
    [Transaction(TransactionMode.ReadOnly)]
    public class BendCounterCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            ICollection<ElementId> selectedIds = uidoc.Selection.GetElementIds();

            if (selectedIds.Count == 0)
            {
                TaskDialog.Show(
                    "No Selection",
                    "Nothing is selected.\n\n" +
                    "Select the full conduit run first (drag a selection box over the " +
                    "whole run so it grabs both the straight conduit AND the elbow/bend " +
                    "fittings), then run this command again."
                );
                return Result.Cancelled;
            }

            List<Element> selectedElems = selectedIds
                .Select(id => doc.GetElement(id))
                .Where(e => e != null)
                .ToList();

            int conduitCount = 0;
            int fittingCount = 0;

            // angle (rounded to nearest common value) -> count
            var angleCounts = new Dictionary<double, int>();
            // detail list: elementId, familyName, angle
            var bendDetails = new List<Tuple<int, string, double>>();

            double[] commonAngles = { 11.25, 22.5, 30, 45, 60, 90 };

            foreach (Element el in selectedElems)
            {
                Category cat = el.Category;
                if (cat == null) continue;

                if (cat.Id.Value == (long)BuiltInCategory.OST_Conduit)
                {
                    conduitCount++;
                }
                else if (cat.Id.Value == (long)BuiltInCategory.OST_ConduitFitting)
                {
                    fittingCount++;

                    Parameter angleParam = el.LookupParameter("Angle");
                    if (angleParam != null && angleParam.HasValue)
                    {
                        double rawRadians = angleParam.AsDouble();
                        double degrees = UnitUtils.ConvertFromInternalUnits(rawRadians, UnitTypeId.Degrees);
                        degrees = Math.Round(degrees, 1);

                        if (degrees > 0.5)
                        {
                            ElementId typeId = el.GetTypeId();
                            Element typeElem = doc.GetElement(typeId);
                            string famName = "";
                            if (typeElem is ElementType et)
                            {
                                famName = et.FamilyName;
                            }

                            double bucket = commonAngles
                                .OrderBy(a => Math.Abs(a - degrees))
                                .First();
                            if (Math.Abs(bucket - degrees) >= 1.5)
                            {
                                bucket = degrees;
                            }

                            if (!angleCounts.ContainsKey(bucket))
                                angleCounts[bucket] = 0;
                            angleCounts[bucket]++;

                            bendDetails.Add(Tuple.Create((int)el.Id.Value, famName, degrees));
                        }
                    }
                }
            }

            var sb = new StringBuilder();
            sb.AppendLine("CONDUIT BEND COUNTER");
            sb.AppendLine("=====================");
            sb.AppendLine();
            sb.AppendLine("Elements selected: " + selectedElems.Count);
            sb.AppendLine("Straight conduit segments: " + conduitCount);
            sb.AppendLine("Conduit fittings (all types): " + fittingCount);
            sb.AppendLine("Bends found (elbows with an angle): " + bendDetails.Count);
            sb.AppendLine();

            if (fittingCount == 0)
            {
                sb.AppendLine("No conduit fittings were found in your selection.");
                sb.AppendLine("Make sure your selection box passes over the bend fittings too, not just the straight conduit.");
                TaskDialog.Show("Bend Counter", sb.ToString());
                return Result.Succeeded;
            }

            if (bendDetails.Count == 0)
            {
                sb.AppendLine("Fittings were found, but none had a usable 'Angle' parameter greater than 0.");
                sb.AppendLine("Your bend family may use a custom parameter name instead of 'Angle'.");
                TaskDialog.Show("Bend Counter", sb.ToString());
                return Result.Succeeded;
            }

            sb.AppendLine("BREAKDOWN BY ANGLE:");
            foreach (var kvp in angleCounts.OrderBy(k => k.Key))
            {
                sb.AppendLine(string.Format("  {0}\u00b0  x  {1}", kvp.Key, kvp.Value));
            }
            sb.AppendLine();

            // total combined bend angle sum + equation string
            double totalSum = angleCounts.Sum(kvp => kvp.Key * kvp.Value);
            var equationParts = new List<string>();
            foreach (var kvp in angleCounts.OrderBy(k => k.Key))
            {
                for (int i = 0; i < kvp.Value; i++)
                {
                    equationParts.Add(kvp.Key == Math.Floor(kvp.Key)
                        ? ((int)kvp.Key).ToString()
                        : kvp.Key.ToString());
                }
            }
            string equationStr = string.Join(" + ", equationParts);
            string totalDisplay = totalSum == Math.Floor(totalSum)
                ? ((int)totalSum).ToString()
                : totalSum.ToString();

            sb.AppendLine("TOTAL BEND ANGLE (SUM):");
            sb.AppendLine(string.Format("  {0} = {1}\u00b0", equationStr, totalDisplay));
            sb.AppendLine();

            sb.AppendLine("DETAIL - Element IDs per bend:");
            foreach (var d in bendDetails)
            {
                sb.AppendLine(string.Format("  Id {0} - {1} - {2}\u00b0", d.Item1, d.Item2, d.Item3));
            }

            TaskDialog.Show("Bend Counter", sb.ToString());
            return Result.Succeeded;
        }
    }
}