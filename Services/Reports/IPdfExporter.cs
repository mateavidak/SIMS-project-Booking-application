using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace BookingApp.Services.Reports
{
    public interface IPdfExporter
    {
        string Export(IDocument document, string fileNameStem);
    }

    public sealed class PdfExporter : IPdfExporter
    {
        public string Export(IDocument document, string fileNameStem)
        {
            var dir = GetResourcesPdfDir();
            Directory.CreateDirectory(dir);

            var safeName = string.IsNullOrWhiteSpace(fileNameStem) ? "Report" : fileNameStem.Trim();
            var fullPath = Path.GetFullPath(Path.Combine(dir, $"{safeName}.pdf"));

            document.GeneratePdf(fullPath);
            return fullPath;
        }

        private static string GetResourcesPdfDir()
        {
#if DEBUG
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var projectRoot = FindProjectRoot(baseDir);
            if (projectRoot == null)
                projectRoot = baseDir;
            return Path.Combine(projectRoot, "Resources", "PDF");
#else
            return Path.Combine(AppContext.BaseDirectory, "Resources", "PDF");
#endif
        }

        private static string? FindProjectRoot(string startDir)
        {
            var dir = new DirectoryInfo(startDir);
            while (dir != null)
            {
                if (dir.GetFiles("*.csproj").Any() || dir.GetFiles("*.sln").Any())
                    return dir.FullName;
                dir = dir.Parent;
            }
            return null;
        }
    }
}
