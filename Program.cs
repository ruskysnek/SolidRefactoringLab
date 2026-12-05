using System;

namespace SolidRefactoringLab
{
    public interface IReportFormatter
        {
            void FormatReport();
        }

        public class PDFReportFormatter : IReportFormatter
        {
            public void FormatReport()
            {
                Console.WriteLine("Formatting report as PDF...");
            }
        }

        public class WordReportFormatter : IReportFormatter
        {
            public void FormatReport()
            {
                Console.WriteLine("Formatting report as a Word Document...");
            }
        }

        public class PlainTextReportFormatter : IReportFormatter
        {
            public void FormatReport()
            {
                Console.WriteLine("Formatting report as plain text...");
            }
        }

    public class ReportManager
    {
        private readonly IReportFormatter _formatter;

        public string ReportData { get; set; }

        public ReportManager(IReportFormatter formatter)
        {
            _formatter = formatter;
        }
        public void GenerateReport()
        {
            _formatter.FormatReport();
        }

    }

    class ReportSaver
    {
        public void SaveToFile(string filename)
        {
            Console.WriteLine($"Saving report data to {filename}...");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
           IReportFormatter formatter = new PDFReportFormatter();

           ReportManager manager = new ReportManager(formatter);
           manager.GenerateReport();

           ReportSaver saver = new ReportSaver();
           saver.SaveToFile("Q1_Report.pdf");
        }
    }
}
