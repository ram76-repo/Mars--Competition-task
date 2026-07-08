using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Model;
using AventStack.ExtentReports.Reporter;
using Education_and_certification.Pages;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using NUnit.Framework;
using NUnit.Framework.Internal.Execution;
using OpenQA.Selenium;
using System;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;

namespace Education_and_certification.Report
{
    public static class ExtentReportManager
    {
        public static ExtentReports Extent;
        public static ExtentTest Test;

        public static void StartReport(string reportFileName, string documentTitle, string reportName)
        {
            string reportsFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Reports");

            //Directory.CreateDirectory(reportsFolder);

            string reportPath = Path.Combine(reportsFolder, reportFileName);

            var spark = new ExtentSparkReporter(reportPath);

            spark.Config.DocumentTitle = documentTitle;
            spark.Config.ReportName = reportName;

            Extent = new ExtentReports();
            Extent.AttachReporter(spark);
        }
        

        public static void EndReport()
        {
            Extent.Flush();
        }
    }

}
