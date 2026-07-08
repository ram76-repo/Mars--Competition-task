using Education_and_certification.Helpers;
using Education_and_certification.Models;
using Education_and_certification.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Education_and_certification.Pages
{
        
    public class Certification:Commondriver
    {
        public static IEnumerable<CertificationTestCase> CertificationTestCases => Jsondataloader.LoadCertificationjson("Testdata/Certificationtestdata.json")["CertificationTestCases"];

        By AddNewButton = By.XPath("//div[@class='ui bottom attached tab segment tooltip-target active']//div[contains(@class,'ui teal button')][normalize-space()='Add New']");

        By CertificateName = By.XPath("//input[@placeholder='Certificate or Award']");
        By CertifiedFrom = By.XPath("//input[@placeholder='Certified From (e.g. Adobe)']");
        By Year = By.XPath("//select[@name='certificationYear']");
        By AddButton = By.XPath("//input[@value='Add']");
        By NewCertificateName = By.CssSelector("tbody tr td:nth-child(1)");
        By NewCertificateFrom = By.CssSelector("tbody tr td:nth-child(2)");
        By NewCertificateYear = By.CssSelector("tbody tr td:nth-child(3)");
        By DeleteButton = By.XPath("//i[@class='remove icon']");
        By EditButton = By.XPath("//td[@class='right aligned']//i[@class='outline write icon']");
        By EditCertificateName = By.XPath("//input[@placeholder='Certificate or Award']");
        By EditCertificateFrom = By.XPath("//input[@placeholder='Certified From (e.g. Adobe)']");
        By EditYear = By.XPath("//select[@name='certificationYear']");
        By BlankErrorMessage = By.CssSelector("body > div.ns-box.ns-growl.ns-effect-jelly.ns-type-error.ns-show");
        By UpdateButton = By.XPath("//input[@value='Update']");
        By CancelButton = By.XPath("//input[@value='Cancel']");

        public void AddCertificationRecord(CertificationTestCase data)
        {
            
            driver.FindElement(AddNewButton).Click();
            
            Thread.Sleep(3000);
            driver.FindElement(CertificateName).Click();
            driver.FindElement(CertificateName).SendKeys(data.CertificateName);

            driver.FindElement(CertifiedFrom).Click();
            driver.FindElement(CertifiedFrom).SendKeys(data.CertifiedFrom);


            driver.FindElement(Year).SendKeys(data.Year);
                        
            driver.FindElement(AddButton).Click();
        }

                
        public string AddCertificationRecordValidation()
        {
            
            Thread.Sleep(2000);
            string NewCertiName = driver.FindElement(NewCertificateName).Text;
                string NewCertiFrom = driver.FindElement(NewCertificateFrom).Text;
                string NewCertiYear = driver.FindElement(NewCertificateYear).Text;
            
            return $"{NewCertiName}, {NewCertiFrom}, {NewCertiYear}";
            
        }

        public void InvalidCertificationRecord(CertificationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(CertificateName).SendKeys(data.CertificateName);
            driver.FindElement(CertifiedFrom).SendKeys(data.CertifiedFrom);
            driver.FindElement(Year).SendKeys(data.Year);
            driver.FindElement(AddButton).Click();
        }

        public void AddBlankCertificationName(CertificationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(CertificateName).SendKeys(data.CertificateName);
            driver.FindElement(CertifiedFrom).SendKeys(data.CertifiedFrom);
            driver.FindElement(Year).SendKeys(data.Year);
            driver.FindElement(AddButton).Click();
        }

        public void AddBlankCertificationFrom(CertificationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(CertificateName).SendKeys(data.CertificateName);
            driver.FindElement(CertifiedFrom).SendKeys(data.CertifiedFrom);
            driver.FindElement(Year).SendKeys(data.Year);
            driver.FindElement(AddButton).Click();
        }

        public void AddBlankCertificationYear(CertificationTestCase data)
        {
            driver.FindElement(AddNewButton).Click();
            driver.FindElement(CertificateName).SendKeys(data.CertificateName);
            driver.FindElement(CertifiedFrom).SendKeys(data.CertifiedFrom);
            driver.FindElement(Year).SendKeys(data.Year);
            driver.FindElement(AddButton).Click();
        }


                 
        public string ErrorMessageValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }

        public string BlankCertificationFromValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }

        public string BlankCertificationYearValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }
        
        public string DuplicateCertificationRecordValidation()
        {
            Thread.Sleep(2000);
            string errorMessage = driver.FindElement(BlankErrorMessage).Text;
            return errorMessage;
        }

        public void EditCertificationRecord(CertificationTestCase data)
        {

            driver.FindElement(EditButton).Click();
            driver.FindElement(EditCertificateName).Click();
            Thread.Sleep(2000);
            driver.FindElement(EditCertificateName).SendKeys(Keys.Control + "a");
            driver.FindElement(EditCertificateName).SendKeys(Keys.Delete);            
            driver.FindElement(EditCertificateName).SendKeys(data.CertificateName);
            driver.FindElement(EditCertificateFrom).Click();
            driver.FindElement(EditCertificateFrom).SendKeys(Keys.Control + "a");
            driver.FindElement(EditCertificateFrom).SendKeys(Keys.Delete);
            driver.FindElement(EditCertificateFrom).SendKeys(data.CertifiedFrom);
            driver.FindElement(EditYear).Click();
            driver.FindElement(EditYear).SendKeys(data.Year);
            driver.FindElement(UpdateButton).Click();

            try
            {
                driver.FindElement(CancelButton).Click();
            }
            catch (StaleElementReferenceException)
            {
                // Do nothing if the Cancel button is not found
            }

        }

        public string EditCertificationRecordValidation()
        {
            Thread.Sleep(2000);
            string NewUnivName = driver.FindElement(NewCertificateName).Text;
            string NewCountryText = driver.FindElement(NewCertificateFrom).Text;
            string NewTitleText = driver.FindElement(NewCertificateYear).Text;
            return $"{NewUnivName}, {NewCountryText}, {NewTitleText}";
        }

        public void CancelCertificationRecord(CertificationTestCase data)
        {

            driver.FindElement(EditButton).Click();
            driver.FindElement(EditCertificateName).Click();
            Thread.Sleep(2000);
            driver.FindElement(EditCertificateName).SendKeys(Keys.Control + "a");
            driver.FindElement(EditCertificateName).SendKeys(Keys.Delete);
            driver.FindElement(EditCertificateName).SendKeys(data.CertificateName);
            driver.FindElement(EditCertificateFrom).Click();
            driver.FindElement(EditCertificateFrom).SendKeys(Keys.Control + "a");
            driver.FindElement(EditCertificateFrom).SendKeys(Keys.Delete);
            driver.FindElement(EditCertificateFrom).SendKeys(data.CertifiedFrom);
            driver.FindElement(EditYear).Click();
            driver.FindElement(EditYear).SendKeys(data.Year);
            driver.FindElement(CancelButton).Click();            
        }


        public void DeleteCertificationRecord()
        {
            driver.FindElement(DeleteButton).Click();
        }

        
        public void DeleteCertificationRecordValidation()
        {
            try
            {
                driver.FindElement(DeleteButton);
                Assert.Fail("Certification record was not deleted successfully.");
            }
            catch (NoSuchElementException)
            {
                Assert.Pass("Certification record was deleted successfully.");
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
