using Education_and_certification.Helpers;
using Education_and_certification.Models;
using Education_and_certification.Pages;
using Education_and_certification.Report;
using Education_and_certification.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace Education_and_certification.Tests
{
    public class CertificationTests:Commondriver
    {
        private Dictionary<string, List<CertificationTestCase>> certificationTestCases;

        private Loginpage loginPage;
        private Certification certification;

        public CertificationTests()
        {
            loginPage = new Loginpage();
            certification = new Certification();
        }

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            ExtentReportManager.StartReport(
        "CertificationReport.html",
        "Certification Automation",
        "Certification Test Report");
        }

        [SetUp]
        public void Setup()
        {
            var json = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Testdata", "Certificationtestdata.json"));
            var testCases = JsonSerializer.Deserialize<List<CertificationTestCase>>(json);            
            var editTestCase = JsonSerializer.Deserialize<List<EditCertificationScenario>>(json);

           
            ChromeOptions options = new ChromeOptions();
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);
            options.AddUserProfilePreference("profile.password_leak_detection_enabled", false);

            options.AddArguments("--disable-notifications");

            driver = new ChromeDriver(options);
            driver.Navigate().GoToUrl("http://localhost:5003/");
            driver.Manage().Window.Maximize();

            loginPage.LoginAction();
            Thread.Sleep(2000);
            loginPage.NavigateToCertificationPage();  
            ExtentReportManager.Test = ExtentReportManager.Extent.CreateTest(TestContext.CurrentContext.Test.Name);
        }

        public static class TestDataLoader
        {
            public static List<CertificationTestCase> Load()
            {
                var json = File.ReadAllText("Testdata/Certificationtestdata.json");
                return JsonSerializer.Deserialize<List<CertificationTestCase>>(json);
            }

            public static List<EditCertificationScenario> LoadEditScenarios()
            {
                var json = File.ReadAllText("Testdata/Certificationtestdata.json");
                return JsonSerializer.Deserialize<List<EditCertificationScenario>>(json);
            }

            public static IEnumerable<CertificationTestCase> ValidRecords =>
                Load().Where(tc => tc.scenario == "Create valid certification record");

            public static IEnumerable<CertificationTestCase> InvalidRecords =>
                Load().Where(tc => tc.scenario == "Create invalid certification record");

            public static IEnumerable<CertificationTestCase> BlankCertificationName =>
                Load().Where(tc => tc.scenario == "Create certification record with blank certification name");

            public static IEnumerable<CertificationTestCase> BlankCertificationFrom =>
                Load().Where(tc => tc.scenario == "Create certification record with blank certification from");

            public static IEnumerable<CertificationTestCase> BlankCertificationYear =>
                Load().Where(tc => tc.scenario == "Create certification record with blank certification year");
                      

            public static IEnumerable<CertificationTestCase> DuplicateCertificationRecords =>
                Load().Where(tc => tc.scenario == "Create duplicate certification record");

            public static IEnumerable<EditCertificationScenario> EditValidRecords =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit certification record with valid data");

            public static IEnumerable<EditCertificationScenario> EditInvalidRecords => LoadEditScenarios().Where(tc => tc.scenario == "Edit certification record with invalid data");           

            public static IEnumerable<EditCertificationScenario> EditBlankCertificationName =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit record with blank certification name");

            public static IEnumerable<EditCertificationScenario> EditBlankCertificationFrom =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit record with blank certified from");
            public static IEnumerable<EditCertificationScenario> EditBlankCertificationYear =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit record with blank certification year");

            public static IEnumerable<EditCertificationScenario> CancelChanges =>
                LoadEditScenarios().Where(tc => tc.scenario == "Cancel changes to existing certification record");

            public static IEnumerable<CertificationTestCase> DeleteRecords =>
                Load().Where(tc => tc.scenario == "Delete certification record");
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.ValidRecords))]
        public void AddValidCertificationRecord(CertificationTestCase data)
        {

            Console.WriteLine($"Name: {data.CertificateName}");
            Console.WriteLine($"From: {data.CertifiedFrom}");
            Console.WriteLine($"Year: {data.Year}");

            certification.AddCertificationRecord(data);
            string addedRecord = certification.AddCertificationRecordValidation();

            if (addedRecord == "MCNE, Microsoft, 2020")
            {
                Assert.Pass("Certification record added successfully");
            }
            else
            {
                Assert.Fail("Certification record addition failed");
            }
        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.InvalidRecords))]

        public void AddInvalidCertificationRecord(CertificationTestCase data)
            {
                certification.InvalidCertificationRecord(data);
                string addedRecord = certification.AddCertificationRecordValidation();

                if (addedRecord == "3456@34, Microsoft, 2020")
                {
                    Assert.Fail("Invalid certification record was added successfully");
                }
                else
                {
                    Assert.Pass("Invalid certification record was not added");
                }           
                
        }
        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.BlankCertificationName))]
        public void BlankCertificationName(CertificationTestCase data)
        {
            certification.AddCertificationRecord(data);
            string errorMessage = certification.ErrorMessageValidation();
            if (errorMessage == "Please enter Certification Name, Certification From and Certification Year")
            {
                Assert.Pass("Blank certification name not accepted");
            }
            else
            {
                Assert.Fail("Blank certification name accepted");
            }
        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.BlankCertificationFrom))]

        public void BlankCertificationFrom(CertificationTestCase data)
        {

            certification.AddCertificationRecord(data);
            string errorMessage = certification.ErrorMessageValidation();
            if (errorMessage == "Please enter Certification Name, Certification From and Certification Year")
            {
                Assert.Pass("Blank certification from not accepted");
            }
            else
            {
                Assert.Fail("Blank certification from accepted");
            }

        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.BlankCertificationYear))]
                
        public void BlankCertificationYear(CertificationTestCase data)
        {
           certification.AddCertificationRecord(data);
            string errorMessage = certification.ErrorMessageValidation();
            if (errorMessage == "Please enter Certification Name, Certification From and Certification Year")
            {
                Assert.Pass("Blank certification year not accepted");
            }
            else
            {
                Assert.Fail("Blank certification year accepted");
            }
        }
        

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.DuplicateCertificationRecords))]

        public void DuplicateCertificationRecord(CertificationTestCase data)
        {
            certification.AddCertificationRecord(data);
            certification.AddCertificationRecord(data);
            string errorMessage = certification.ErrorMessageValidation();
            if (errorMessage == "This information is already exist.")
            {
                Assert.Pass("Duplicate certification record not accepted");
            }
            else
            {
                Assert.Fail("Duplicate certification record accepted");
            }
            driver.FindElement(By.XPath("//input[@value='Cancel']")).Click();   
        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditValidRecords))]

        public void EditCertificationRecord(EditCertificationScenario scenario)
        {
            
            certification.AddCertificationRecord(scenario.createData);
            Thread.Sleep(2000);
            certification.EditCertificationRecord(scenario.editData); 
            string editedRecord = certification.AddCertificationRecordValidation();
            Console.WriteLine("Edited Record: " + editedRecord);
            if (editedRecord == "CCNA, Cisco, 2022")

            {
                Assert.Pass("Certification record edited successfully");
            }
            else
            {
                Assert.Fail("Certification record edit failed");
            }
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditInvalidRecords))]

        public void EditInvalidCertificationRecord(EditCertificationScenario scenario)
        {

            certification.AddCertificationRecord(scenario.createData);
            Thread.Sleep(2000);
            certification.EditCertificationRecord(scenario.editData);
            string editedRecord = certification.AddCertificationRecordValidation();
            Console.WriteLine("Edited Record: " + editedRecord);
            if (editedRecord == "1234@56, ABC, 2022")

            {
                Assert.Fail("Invalid Certification record accepted");
            }
            else
            {
                Assert.Pass("Invalid Certification record not accepted");
            }
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditBlankCertificationName))]

        public void EditBlankCertificationRecord(EditCertificationScenario scenario)
        {

            certification.AddCertificationRecord(scenario.createData);
            Thread.Sleep(2000);
            certification.EditCertificationRecord(scenario.editData);
            string errorMessage = certification.ErrorMessageValidation();
            if (errorMessage == "Please enter Certification Name, Certification From and Certification Year")
            {
                Assert.Pass("Blank certification name record not accepted");
            }
            else
            {
                Assert.Fail("Blank certification name record accepted");
            }
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditBlankCertificationFrom))]

        public void EditBlankCertificationFromRecord(EditCertificationScenario scenario)
        {
            certification.AddCertificationRecord(scenario.createData);
            Thread.Sleep(2000);
            certification.EditCertificationRecord(scenario.editData);
            string errorMessage = certification.ErrorMessageValidation();
            if (errorMessage == "Please enter Certification Name, Certification From and Certification Year")
            {
                Assert.Pass("Blank certification from record not accepted");
            }
            else
            {
                Assert.Fail("Blank certification from record accepted");
            }
        }
        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditBlankCertificationYear))]

        public void EditBlankCertificationYearRecord(EditCertificationScenario scenario)
        {
            certification.AddCertificationRecord(scenario.createData);
            Thread.Sleep(2000);
            certification.EditCertificationRecord(scenario.editData);
            string errorMessage = certification.ErrorMessageValidation();
            if (errorMessage == "Please enter Certification Name, Certification From and Certification Year")
            {
                Assert.Pass("Blank certification year record not accepted");
            }
            else
            {
                Assert.Fail("Blank certification year record accepted");
            }
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.CancelChanges))]

        public void CancelCertificationRecord(EditCertificationScenario scenario)
        {
            certification.AddCertificationRecord(scenario.createData);
            Thread.Sleep(2000);
            certification.CancelCertificationRecord(scenario.editData);
            string record = certification.AddCertificationRecordValidation();
            if (record == "MCNE, Microsoft, 2020")
            {
                Assert.Pass("Changes have been cancelled");
            }
            else
            {
                Assert.Fail("Changes have not been cancelled");
            }
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.DeleteRecords))]
        public void DeleteRecord(CertificationTestCase data)
        {

            certification.AddCertificationRecord(data);
            Thread.Sleep(5000);

            certification.DeleteCertificationRecord();
            Console.WriteLine("Certification record deleted successfully");

        }

        public static IEnumerable<EducationTestCase> GetEducationTestCases()
        {
            string jsonfilepath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Testdata", "Educationtestdata.json");
            var jsonstring = File.ReadAllText(jsonfilepath);
            var educationTestCases = JsonSerializer.Deserialize<List<EducationTestCase>>(jsonstring);

            foreach (var testCase in educationTestCases)
            {
             
                yield return testCase;
            }
            
        }

        private void jsondataloader()
        {
            string jsonfilepath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Educationtestdata.json");
            var jsonstring = File.ReadAllText(jsonfilepath);

            var educationTestCase = JsonSerializer.Deserialize<EducationTestCase>(jsonstring);
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            ExtentReportManager.EndReport();
        }

        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;

            switch (status)
            {
                case NUnit.Framework.Interfaces.TestStatus.Passed:
                    ExtentReportManager.Test.Pass("Test Passed");
                    break;
                case NUnit.Framework.Interfaces.TestStatus.Failed:
                    ExtentReportManager.Test.Fail(TestContext.CurrentContext.Result.Message);
                    ExtentReportManager.Test.Fail(TestContext.CurrentContext.Result.StackTrace);
                    break;
                case NUnit.Framework.Interfaces.TestStatus.Skipped:
                    ExtentReportManager.Test.Skip("Test Skipped");
                    break;

            }


            try
            {
                certification.DeleteCertificationRecord();
                driver.Quit();
            }
            catch (Exception ex)
            {
                driver.Quit();
            }
        }
    }
}