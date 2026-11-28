using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;

namespace FarmPOS
{
    /// <summary>
    /// Attaches a Crystal report to a viewer, IF that report exists yet.
    ///
    /// WHY THIS IS MORE THAN ONE LINE OF CODE
    /// --------------------------------------
    /// A .rpt file can only be created by the Crystal Reports designer inside
    /// Visual Studio. When you add one, Visual Studio is SUPPOSED to generate a
    /// matching wrapper class - add "Stock Report.rpt" and you get Stock_Report,
    /// exactly like the existing Sales_Report and Customer_Report.
    ///
    /// That generator is unreliable. It quite often produces an EMPTY .cs file for
    /// the second or third report you add, with no error. The symptom is a report
    /// that looks correct in Solution Explorer but has no class behind it - and
    /// double-clicking the generated .cs throws "Object reference not set to an
    /// instance of an object" because Visual Studio tries to open an empty file in
    /// the form designer.
    ///
    /// So this helper does not depend on that generator. It tries three routes,
    /// in order, and uses whichever works:
    ///
    ///   1. The generated wrapper class, matched forgivingly by name.
    ///   2. The .rpt embedded in the assembly, loaded straight from the resource.
    ///   3. The .rpt sitting on disk beside the executable or in the project folder.
    ///
    /// Route 2 is the important one: as long as the .rpt's Build Action is
    /// "Embedded Resource", the report works whether or not Visual Studio ever
    /// generated a class for it.
    /// </summary>
    public static class CrystalSlot
    {
        /// <summary>
        /// Tries to bind the report for <paramref name="reportClassName"/> (for
        /// example "Margin_Report") to <paramref name="viewer"/>, using
        /// <paramref name="data"/> as its source. Returns false with a readable
        /// reason rather than throwing.
        /// </summary>
        public static bool TryAttach(CrystalReportViewer viewer,
                                     string reportClassName,
                                     DataTable data,
                                     out string message)
        {
            message = null;

            if (viewer == null)
            {
                message = "No report viewer to attach to.";
                return false;
            }

            // "Margin_Report" -> "Margin Report.rpt"
            string rptFileName = reportClassName.Replace("_", " ") + ".rpt";

            ReportDocument report = null;
            string route = null;
            string loadError = null;

            // ---- Route 1: the generated wrapper class -------------------
            Type reportType = FindReportType(reportClassName);
            if (reportType != null)
            {
                try
                {
                    report = (ReportDocument)Activator.CreateInstance(reportType);
                    route = "class " + reportType.Name;
                }
                catch (Exception ex)
                {
                    loadError = ex.Message;
                }
            }

            // ---- Route 2: the embedded .rpt resource --------------------
            if (report == null)
            {
                try
                {
                    report = LoadFromEmbeddedResource(rptFileName);
                    if (report != null) route = "embedded resource";
                }
                catch (Exception ex)
                {
                    loadError = ex.Message;
                }
            }

            // ---- Route 3: the .rpt on disk ------------------------------
            if (report == null)
            {
                try
                {
                    report = LoadFromDisk(rptFileName);
                    if (report != null) route = "file on disk";
                }
                catch (Exception ex)
                {
                    loadError = ex.Message;
                }
            }

            if (report == null)
            {
                message = BuildNotFoundMessage(reportClassName, rptFileName, loadError);
                return false;
            }

            // ---- Bind the data -----------------------------------------
            try
            {
                report.SetDataSource(data);
                viewer.ReportSource = report;
                viewer.Refresh();
                return true;
            }
            catch (Exception ex)
            {
                message =
                    "The Crystal layout was found (" + route + ") but the data could not " +
                    "be bound to it.\r\n\r\n" + ex.Message + "\r\n\r\n" +
                    "This normally means the .rpt was designed against different field " +
                    "names than the report supplies. Rebuild it against \"" +
                    Path.GetFileNameWithoutExtension(rptFileName) + "\" in the Reports " +
                    "folder .xsd, as described in _ADD_CRYSTAL_REPORTS.md.";
                return false;
            }
        }

        // ================================================================
        //  Route 1 - find the generated class
        // ================================================================

        /// <summary>
        /// Exact match first, then ignoring case and punctuation, then allowing a
        /// trailing digit - because Visual Studio may name the class Margin_Report,
        /// MarginReport or Margin_Report1 depending on how it resolved the name.
        /// </summary>
        private static Type FindReportType(string reportClassName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            Type exact = assembly.GetType("FarmPOS." + reportClassName, false, true);
            if (exact != null) return exact;

            string target = Normalise(reportClassName);

            foreach (Type t in GetReportTypes(assembly))
                if (Normalise(t.Name) == target) return t;

            foreach (Type t in GetReportTypes(assembly))
            {
                string name = Normalise(t.Name)
                    .TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
                if (name == target) return t;
            }

            return null;
        }

        // ================================================================
        //  Route 2 - load the embedded .rpt directly
        // ================================================================

        /// <summary>
        /// Pulls the .rpt out of the assembly's embedded resources and loads it.
        ///
        /// Crystal's Load() needs a real file path, so the resource is written to
        /// the user's temp folder first. This is the route that makes the report
        /// work even when Visual Studio never generated a wrapper class for it.
        /// </summary>
        private static ReportDocument LoadFromEmbeddedResource(string rptFileName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            string resourceName = null;
            foreach (string name in assembly.GetManifestResourceNames())
            {
                if (name.EndsWith(rptFileName, StringComparison.OrdinalIgnoreCase))
                {
                    resourceName = name;
                    break;
                }
            }

            if (resourceName == null) return null;

            string tempPath = Path.Combine(
                Path.GetTempPath(),
                "FarmPOS_" + Path.GetFileNameWithoutExtension(rptFileName).Replace(" ", "_") + ".rpt");

            using (Stream source = assembly.GetManifestResourceStream(resourceName))
            {
                if (source == null) return null;

                // Overwrite any copy left behind by a previous run.
                using (FileStream target = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
                {
                    source.CopyTo(target);
                }
            }

            ReportDocument doc = new ReportDocument();
            doc.Load(tempPath);
            return doc;
        }

        // ================================================================
        //  Route 3 - load the .rpt from disk
        // ================================================================

        /// <summary>
        /// Last resort: look for the .rpt beside the executable, or back up in the
        /// project folder (which is where it sits when running from Visual Studio
        /// with the file not set to copy to output).
        /// </summary>
        private static ReportDocument LoadFromDisk(string rptFileName)
        {
            string baseDir = Application.StartupPath;

            string[] candidates = new string[]
            {
                Path.Combine(baseDir, rptFileName),
                Path.Combine(baseDir, Path.Combine("..", rptFileName)),
                Path.Combine(baseDir, Path.Combine("..", Path.Combine("..", rptFileName))),
                Path.Combine(baseDir, Path.Combine("..", Path.Combine("..", Path.Combine("..", rptFileName))))
            };

            foreach (string candidate in candidates)
            {
                if (!File.Exists(candidate)) continue;

                ReportDocument doc = new ReportDocument();
                doc.Load(Path.GetFullPath(candidate));
                return doc;
            }

            return null;
        }

        // ================================================================
        //  Helpers
        // ================================================================

        /// <summary>
        /// Every concrete Crystal report class in the assembly. The Cached*
        /// companion classes Visual Studio also generates are not ReportDocuments,
        /// so they never appear here.
        /// </summary>
        private static List<Type> GetReportTypes(Assembly assembly)
        {
            List<Type> found = new List<Type>();

            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types; // keep whatever did load
            }

            foreach (Type t in types)
            {
                if (t == null) continue;
                if (t.IsAbstract) continue;
                if (!typeof(ReportDocument).IsAssignableFrom(t)) continue;
                if (t == typeof(ReportDocument) || t == typeof(ReportClass)) continue;

                found.Add(t);
            }

            return found;
        }

        /// <summary>Lower case, letters and digits only - so "Margin_Report" and "MarginReport" match.</summary>
        private static string Normalise(string name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;

            StringBuilder sb = new StringBuilder(name.Length);
            foreach (char c in name)
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));

            return sb.ToString();
        }

        /// <summary>
        /// Explains what to do, and lists what the build actually contains, so the
        /// cause is visible without digging through Solution Explorer.
        /// </summary>
        private static string BuildNotFoundMessage(string reportClassName,
                                                   string rptFileName,
                                                   string loadError)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            List<Type> classes = GetReportTypes(assembly);

            List<string> embedded = new List<string>();
            foreach (string name in assembly.GetManifestResourceNames())
                if (name.EndsWith(".rpt", StringComparison.OrdinalIgnoreCase))
                    embedded.Add(name);

            StringBuilder sb = new StringBuilder();
            sb.Append("The Crystal layout for this report could not be found.\r\n\r\n");
            sb.Append("Everything on the Report Data tab is live and working - this tab is ");
            sb.Append("the printable Crystal version.\r\n\r\n");
            sb.Append("Looking for: \"").Append(rptFileName).Append("\"\r\n\r\n");

            sb.Append("Report classes in this build: ");
            sb.Append(classes.Count == 0 ? "(none)" : string.Join(", ", ToNames(classes)));
            sb.Append("\r\n\r\n");

            sb.Append("Embedded .rpt files in this build: ");
            sb.Append(embedded.Count == 0 ? "(none)" : string.Join(", ", embedded.ToArray()));
            sb.Append("\r\n\r\n");

            if (embedded.Count == 0)
            {
                sb.Append("No .rpt files are embedded at all. Select the .rpt in Solution ");
                sb.Append("Explorer and set its Build Action to \"Embedded Resource\", then rebuild.");
            }
            else
            {
                sb.Append("If \"").Append(rptFileName).Append("\" is missing from the embedded list, ");
                sb.Append("set that file's Build Action to \"Embedded Resource\" and rebuild. ");
                sb.Append("The report does not need a generated class - the embedded file is enough.");
            }

            if (!string.IsNullOrEmpty(loadError))
                sb.Append("\r\n\r\nLast error: ").Append(loadError);

            return sb.ToString();
        }

        private static string[] ToNames(List<Type> types)
        {
            string[] names = new string[types.Count];
            for (int i = 0; i < types.Count; i++) names[i] = types[i].Name;
            return names;
        }
    }
}
