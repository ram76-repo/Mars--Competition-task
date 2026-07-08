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
    public class EducationTests:Commondriver
    {
        private Dictionary<string, List<EducationTestCase>> educationTestCases;

        private Loginpage loginPage;
        private Education education;

        public EducationTests()
        {
            loginPage = new Loginpage();
            education = new Education();
        }

        [OneTimeSetUp]
        public void BeforeSuite()
        {
            ExtentReportManager.StartReport(
        "EducationReport.html",
        "Education Automation",
        "Education Test Report");
        }

        [SetUp]
        public void Setup()
        {
            var json = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Testdata", "Educationtestdata.json"));
            var testCases = JsonSerializer.Deserialize<List<EducationTestCase>>(json);            
            var editTestCase = JsonSerializer.Deserialize<List<EditEducationScenario>>(json);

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
            loginPage.NavigateToEducationPage();
            ExtentReportManager.Test = ExtentReportManager.Extent.CreateTest(TestContext.CurrentContext.Test.Name);
        }

        public static class TestDataLoader
        {
            public static List<EducationTestCase> Load()
            {
                var json = File.ReadAllText("Testdata/EducationtestData.json");
                return JsonSerializer.Deserialize<List<EducationTestCase>>(json);
            }

            public static List<EditEducationScenario> LoadEditScenarios()
            {
                var json = File.ReadAllText("Testdata/EducationtestData.json");
                return JsonSerializer.Deserialize<List<EditEducationScenario>>(json);
            }

            public static IEnumerable<EducationTestCase> ValidRecords =>
                Load().Where(tc => tc.scenario == "Create valid education record");

            public static IEnumerable<EducationTestCase> InvalidRecords =>
                Load().Where(tc => tc.scenario == "Create invalid education record");

            public static IEnumerable<EducationTestCase> BlankUniversityRecords =>
                Load().Where(tc => tc.scenario == "Create education record with empty university name");

            public static IEnumerable<EducationTestCase> BlankCountryRecords =>
                Load().Where(tc => tc.scenario == "Create education record with empty country name");

            public static IEnumerable<EducationTestCase> BlankTitleRecords =>
                Load().Where(tc => tc.scenario == "Create education record with empty title");

            public static IEnumerable<EducationTestCase> BlankDegreeRecords =>
                Load().Where(tc => tc.scenario == "Create education record with empty degree");

            public static IEnumerable<EducationTestCase> BlankGraduationYearRecords =>
                Load().Where(tc => tc.scenario == "Create education record with empty year of graduation");

            public static IEnumerable<EducationTestCase> DuplicateEducationRecords =>
                Load().Where(tc => tc.scenario == "Create duplicate education record");

            public static IEnumerable<EditEducationScenario> EditValidRecords =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit education record with valid data");

            public static IEnumerable<EditEducationScenario> EditInvalidRecords => LoadEditScenarios().Where(tc => tc.scenario == "Edit education record with invalid data");           

            public static IEnumerable<EditEducationScenario> EditBlankUniversityRecords =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit education record with blank university name");

            public static IEnumerable<EditEducationScenario> EditBlankCountryRecords =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit education record with blank country name");
            public static IEnumerable<EditEducationScenario> EditBlankTitleRecords =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit education record with blank title");

            public static IEnumerable<EditEducationScenario> EditBlankDegreeRecords =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit education record with blank degree");

            public static IEnumerable<EditEducationScenario> EditBlankGraduationYearRecords =>
                LoadEditScenarios().Where(tc => tc.scenario == "Edit education record with blank year of graduation");

            public static IEnumerable<EditEducationScenario> CancelChanges =>
                LoadEditScenarios().Where(tc => tc.scenario == "Cancel changes to existing education record");

            public static IEnumerable<EducationTestCase> DeleteRecords =>
                Load().Where(tc => tc.scenario == "Delete education record");
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.ValidRecords))]
        public void AddValidEducationRecord(EducationTestCase data)
        {
            ExtentReportManager.Test.Info("Adding Education Record");
            education.AddEducationRecord(data);
            ExtentReportManager.Test.Info("Validating Education Record");
            string addedRecord = education.AddEducationRecordValidation();

            if (addedRecord == "University of Auckland, New Zealand, B.A, Economics, 2020")
            {
                Assert.Pass("Education record added successfully");
                ExtentReportManager.Test.Pass("Education record added successfully");
            }
            else
            {
                Assert.Fail("Education record addition failed");
                ExtentReportManager.Test.Fail("Education record addition failed");
            }
        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.InvalidRecords))]

        public void AddInvalidEducationRecord(EducationTestCase data)
            {
                education.InvalidEducationRecord(data);
                string addedRecord = education.AddEducationRecordValidation();

                if (addedRecord == "1234@345, New Zealand, B.A, xyze, 2020")
                {
                    Assert.Fail("Invalid education record was added");
                
                }
                else
                {
                    Assert.Pass("Invalid education record was not added");
                    
            }           
                
        }
        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.BlankUniversityRecords))]
        public void BlankUniversityName(EducationTestCase data)
        {
            education.AddBlankUniversityRecord(data);
            string errorMessage = education.BlankUniversityRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank university record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank university record accepted");
                
            }
        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.BlankCountryRecords))]

        public void BlankCountryName(EducationTestCase data)
        {

            education.AddBlankCountryRecord(data);
            string errorMessage = education.BlankCountryRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank country record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank country record accepted");
                
            }

        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.BlankTitleRecords))]
                
        public void BlankTitle(EducationTestCase data)
        {
                       education.AddBlankTitleRecord(data);
            string errorMessage = education.BlankTitleRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank title record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank title record accepted");
                
            }
        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.BlankDegreeRecords))]

        public void BlankDegree(EducationTestCase data) 
        {
        
            education.AddBlankDegreeRecord(data);
            string errorMessage = education.BlankDegreeRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank degree record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank degree record accepted");
                
            }
        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.BlankGraduationYearRecords))]

        public void BlankGraduationYear(EducationTestCase data)
        {
            education.AddBlankGraduationYearRecord(data);
            string errorMessage = education.BlankGraduationYearRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank year of graduation record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank year of graduation record accepted");
                
            }
        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.DuplicateEducationRecords))]

        public void DuplicateEducationRecord(EducationTestCase data)
        {
            education.AddEducationRecord(data);
            education.AddEducationRecord(data);
            string errorMessage = education.DuplicateEducationRecordValidation();
            if (errorMessage == "This information is already exist.")
            {
                Assert.Pass("Duplicate education record not accepted");
                
            }
            else
            {
                Assert.Fail("Duplicate education record accepted");
                
            }
        }

        [Test][TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditValidRecords))]

        public void EditEducationRecord(EditEducationScenario scenario)
        {
            
            education.AddEducationRecord(scenario.createData);
            Thread.Sleep(2000);
            education.EditEducationRecord(scenario.editData); 
            string editedRecord = education.EditEducationRecordValidation();
            Console.WriteLine("Edited Record: " + editedRecord);
            if (editedRecord == "Eastern Institute of Technology, New Zealand, B.Sc, Biotechnology, 2023")

            {
                Assert.Pass("Education record edited successfully");
                
            }
            else
            {
                Assert.Fail("Education record edit failed");
                
            }
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditInvalidRecords))]

        public void EditInvalidEducationRecord(EditEducationScenario scenario)
        {

            education.AddEducationRecord(scenario.createData);
            Thread.Sleep(2000);
            education.EditEducationRecord(scenario.editData);
            string editedRecord = education.EditEducationRecordValidation();
            Console.WriteLine("Edited Record: " + editedRecord);
            if (editedRecord == "1234@345, New Zealand, B.Sc, xyze, 2023")

            {
                Assert.Fail("Invalid Education record accepted");
                
            }
            else
            {
                Assert.Pass("Invalid Education record not accepted");
                
            }
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditBlankUniversityRecords))]

        public void EditBlankUniversityRecord(EditEducationScenario scenario)
        {

            education.AddEducationRecord(scenario.createData);
            Thread.Sleep(2000);
            education.EditEducationRecord(scenario.editData);
            string errorMessage = education.BlankUniversityRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank university record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank university record accepted");
                
            }
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditBlankCountryRecords))]

        public void EditBlankCountryRecord(EditEducationScenario scenario)
        {
            education.AddEducationRecord(scenario.createData);
            Thread.Sleep(2000);
            education.EditEducationRecord(scenario.editData);
            string errorMessage = education.BlankCountryRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank country record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank country record accepted");
                
            }
        }
        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditBlankTitleRecords))]

        public void EditBlankTitleRecord(EditEducationScenario scenario)
        {
            education.AddEducationRecord(scenario.createData);
            Thread.Sleep(2000);
            education.EditEducationRecord(scenario.editData);
            string errorMessage = education.BlankTitleRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank title record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank title record accepted");
                
            }
        }
        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditBlankDegreeRecords))]

        public void EditBlankDegreeRecord(EditEducationScenario scenario)
        {
            education.AddEducationRecord(scenario.createData);
            Thread.Sleep(2000);
            education.EditEducationRecord(scenario.editData);
            string errorMessage = education.BlankDegreeRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank degree record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank degree record accepted");
                
            }
        }
        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.EditBlankGraduationYearRecords))]

        public void EditBlankGraduationYearRecord(EditEducationScenario scenario)
        {
            education.AddEducationRecord(scenario.createData);
            Thread.Sleep(2000);
            education.EditEducationRecord(scenario.editData);
            string errorMessage = education.BlankGraduationYearRecordValidation();
            if (errorMessage == "Please enter all the fields")
            {
                Assert.Pass("Blank year of graduation record not accepted");
                
            }
            else
            {
                Assert.Fail("Blank year of graduation record accepted");
                
            }
        }

        [Test]
        [TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.CancelChanges))]

        public void CancelEducationRecord(EditEducationScenario scenario)
        {
            education.AddEducationRecord(scenario.createData);
            Thread.Sleep(2000);
            education.CancelEditEducationRecord(scenario.editData);
            string record = education.AddEducationRecordValidation();
            if (record == "University of Auckland, New Zealand, B.A, Economics, 2020")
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
        public void DeleteRecord(EducationTestCase data)
        {

            education.AddEducationRecord(data);
                       
                education.DeleteEducationRecord();
                Console.WriteLine("Education record deleted successfully");
            
                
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
        public void AfterSuite()
        {
            ExtentReportManager.EndReport();
        }

        [TearDown]
        public void TearDown()
        {
            
            var status = TestContext.CurrentContext.Result.Outcome.Status;

            switch(status)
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
                education.DeleteEducationRecord();
                driver.Quit();
            }
            catch (Exception ex)
            {
                driver.Quit();
            }
        }
    }
}