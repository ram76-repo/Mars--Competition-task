using Education_and_certification.Helpers;
using Education_and_certification.Models;
using Education_and_certification.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V147.WebAuthn;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Education_and_certification.Pages
{
        
    public class Education:Commondriver
    {
        public static IEnumerable<EducationTestCase> EducationTestCases => Jsondataloader.LoadJson("TestData/EducationTestData.json")["EducationTestCases"];

        By AddNewButton = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/thead/tr/th[6]/div");

        By UniversityName = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[1]/div[1]/input");
        By Country = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[1]/div[2]/select");
        By Title = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[2]/div[1]/select");
        By Degree = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[2]/div[2]/input");
        By GraduationYear = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[2]/div[3]/select");
        By AddButton = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[3]/div/input[1]");
        By DeleteButton = By.XPath("//i[@class='remove icon']");
        By EditButton = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td[6]/span[1]/i");
        By EditUniversityName = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td/div[1]/div[1]/input");
        By EditCountryName = By.XPath("//select[@name='country']");
        By EditTitleText = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td/div[2]/div[1]/select");
        By EditDegreeName = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td/div[2]/div[2]/input");
        By EditYear = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td/div[2]/div[3]/select");
        By BlankErrorMessage = By.CssSelector("body > div.ns-box.ns-growl.ns-effect-jelly.ns-type-error.ns-show");
        By UpdateButton = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td/div[3]/input[1]");
        By NewUniversityName = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td[2]");
        By NewCountry = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td[1]");
        By NewTitle = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td[3]");
        By NewDegree = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td[4]");
        By NewGraduationYear = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td[5]");
        By CancelButton = By.XPath("//input[@value='Cancel']");

        

        public void AddEducationRecord(EducationTestCase data)
        {
            
            driver.FindElement(AddNewButton).Click();
            
            Thread.Sleep(3000);
            driver.FindElement(UniversityName).Click();
            driver.FindElement(UniversityName).SendKeys(data.UniversityName);

            driver.FindElement(Country).SendKeys(data.Country);
            driver.FindElement(Title).SendKeys(data.Title);
            
            driver.FindElement(Degree).SendKeys(data.Degree);            
            driver.FindElement(GraduationYear).SendKeys(data.GraduationYear);            

            driver.FindElement(AddButton).Click();
        }

                
        public string AddEducationRecordValidation()
        {
            
            Thread.Sleep(2000);
            string NewUnivName = driver.FindElement(NewUniversityName).Text;
                string NewCountryText = driver.FindElement(NewCountry).Text;
                string NewTitleText = driver.FindElement(NewTitle).Text;
                string NewDegreeText = driver.FindElement(NewDegree).Text;
                string NewGraduationYearText = driver.FindElement(NewGraduationYear).Text;            
            return $"{NewUnivName}, {NewCountryText}, {NewTitleText}, {NewDegreeText}, {NewGraduationYearText}";
            
        }

        public void InvalidEducationRecord(EducationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(UniversityName).SendKeys(data.UniversityName);
            driver.FindElement(Country).SendKeys(data.Country);
            driver.FindElement(Title).SendKeys(data.Title);
            driver.FindElement(Degree).SendKeys(data.Degree);
            driver.FindElement(GraduationYear).SendKeys(data.GraduationYear);
            driver.FindElement(AddButton).Click();
        }

        public void AddBlankUniversityRecord(EducationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(UniversityName).SendKeys(data.UniversityName);
            driver.FindElement(Country).SendKeys(data.Country);
            driver.FindElement(Title).SendKeys(data.Title);
            driver.FindElement(Degree).SendKeys(data.Degree);
            driver.FindElement(GraduationYear).SendKeys(data.GraduationYear);
            driver.FindElement(AddButton).Click();
        }

        public void AddBlankCountryRecord(EducationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(UniversityName).SendKeys(data.UniversityName);
            driver.FindElement(Country).SendKeys(data.Country);
            driver.FindElement(Title).SendKeys(data.Title);
            driver.FindElement(Degree).SendKeys(data.Degree);
            driver.FindElement(GraduationYear).SendKeys(data.GraduationYear);
            driver.FindElement(AddButton).Click();
        }

        public void AddBlankTitleRecord(EducationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(UniversityName).SendKeys(data.UniversityName);
            driver.FindElement(Country).SendKeys(data.Country);
            driver.FindElement(Title).SendKeys(data.Title);
            driver.FindElement(Degree).SendKeys(data.Degree);
            driver.FindElement(GraduationYear).SendKeys(data.GraduationYear);
            driver.FindElement(AddButton).Click();
        }

        public void AddBlankDegreeRecord(EducationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(UniversityName).SendKeys(data.UniversityName);
            driver.FindElement(Country).SendKeys(data.Country);
            driver.FindElement(Title).SendKeys(data.Title);
            driver.FindElement(Degree).SendKeys(data.Degree);
            driver.FindElement(GraduationYear).SendKeys(data.GraduationYear);
            driver.FindElement(AddButton).Click();
        }

        public void AddBlankGraduationYearRecord(EducationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(UniversityName).SendKeys(data.UniversityName);
            driver.FindElement(Country).SendKeys(data.Country);
            driver.FindElement(Title).SendKeys(data.Title);
            driver.FindElement(Degree).SendKeys(data.Degree);
            driver.FindElement(GraduationYear).SendKeys(data.GraduationYear);
            driver.FindElement(AddButton).Click();
        }
         
        public string BlankUniversityRecordValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }

        public string BlankCountryRecordValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }

        public string BlankTitleRecordValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }

        public string BlankDegreeRecordValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }

        public string BlankGraduationYearRecordValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }

        public string DuplicateEducationRecordValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }

        public void EditEducationRecord(EducationTestCase data)
        {

            driver.FindElement(EditButton).Click();
            driver.FindElement(EditUniversityName).Click();
            Thread.Sleep(2000);
            driver.FindElement(EditUniversityName).SendKeys(Keys.Control + "a");
            driver.FindElement(EditUniversityName).SendKeys(Keys.Delete);            
            driver.FindElement(EditUniversityName).SendKeys(data.UniversityName);
            driver.FindElement(EditCountryName).Click();            
            driver.FindElement(EditCountryName).SendKeys(data.Country);
            driver.FindElement(EditTitleText).Click();
            driver.FindElement(EditTitleText).SendKeys(Keys.Control + "a");
            driver.FindElement(EditTitleText).SendKeys(Keys.Delete);            
            driver.FindElement(EditTitleText).SendKeys(data.Title);
            driver.FindElement(EditDegreeName).Click();
            driver.FindElement(EditDegreeName).SendKeys(Keys.Control + "a");
            driver.FindElement(EditDegreeName).SendKeys(Keys.Delete);
            driver.FindElement(EditDegreeName).SendKeys(data.Degree);
            Console.WriteLine(data.Degree);
            driver.FindElement(EditYear).Click();
            driver.FindElement(EditYear).SendKeys(Keys.Control + "a");
            driver.FindElement(EditYear).SendKeys(Keys.Delete);
            driver.FindElement(EditYear).SendKeys(data.GraduationYear);
            driver.FindElement(UpdateButton).Click();

            try
            {
               driver.FindElement(CancelButton).Click();
               
            }
            catch (NoSuchElementException)
            {
                // Do nothing if the cancel button is not found
            }
        }

        public string EditEducationRecordValidation()
        {
            Thread.Sleep(2000);
            string NewUnivName = driver.FindElement(NewUniversityName).Text;
            string NewCountryText = driver.FindElement(NewCountry).Text;
            string NewTitleText = driver.FindElement(NewTitle).Text;
            string NewDegreeText = driver.FindElement(NewDegree).Text;
            string NewGraduationYearText = driver.FindElement(NewGraduationYear).Text;
            return $"{NewUnivName}, {NewCountryText}, {NewTitleText}, {NewDegreeText}, {NewGraduationYearText}";
        }

        public void CancelEditEducationRecord(EducationTestCase data)
        {
            driver.FindElement(EditButton).Click();
            driver.FindElement(EditUniversityName).Click();
            Thread.Sleep(2000);
            driver.FindElement(EditUniversityName).SendKeys(Keys.Control + "a");
            driver.FindElement(EditUniversityName).SendKeys(Keys.Delete);
            driver.FindElement(EditUniversityName).SendKeys(data.UniversityName);
            driver.FindElement(EditCountryName).Click();
            driver.FindElement(EditCountryName).SendKeys(data.Country);
            driver.FindElement(EditTitleText).Click();
            driver.FindElement(EditTitleText).SendKeys(Keys.Control + "a");
            driver.FindElement(EditTitleText).SendKeys(Keys.Delete);
            driver.FindElement(EditTitleText).SendKeys(data.Title);
            driver.FindElement(EditDegreeName).Click();
            driver.FindElement(EditDegreeName).SendKeys(Keys.Control + "a");
            driver.FindElement(EditDegreeName).SendKeys(Keys.Delete);
            driver.FindElement(EditDegreeName).SendKeys(data.Degree);
            Console.WriteLine(data.Degree);
            driver.FindElement(EditYear).Click();
            driver.FindElement(EditYear).SendKeys(Keys.Control + "a");
            driver.FindElement(EditYear).SendKeys(Keys.Delete);
            driver.FindElement(EditYear).SendKeys(data.GraduationYear);
            driver.FindElement(CancelButton).Click();
        }
        public void DeleteEducationRecord()
        {
            Thread.Sleep(5000);
            driver.FindElement(DeleteButton).Click();
        }

        
        public void DeleteRecordValidation()
        {
            try
            {
                driver.FindElement(DeleteButton);
                Assert.Fail("Education record was not deleted successfully.");
            }
            catch (NoSuchElementException)
            {
                Assert.Pass("Education record was deleted successfully.");
            }
        }

    }

    //internal class SelectElement
    //{
      //  private IWebElement webElement;

       // public SelectElement(IWebElement webElement)
        //{
          //  this.webElement = webElement;
        //}

    //internal void SelectByText(string country)
    //{
      //  throw new NotImplementedException();
    //}
//}
}
