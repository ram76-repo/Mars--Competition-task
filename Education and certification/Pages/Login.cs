using Education_and_certification.Utilities;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_and_certification.Pages
{
    public class Loginpage : Commondriver
    {

        By SignInButton = By.XPath("//*[@id=\"home\"]/div/div/div[1]/div/a");
        By EmailField = By.XPath("/html/body/div[2]/div/div/div[1]/div/div[1]/input");
        By PasswordField = By.XPath("/html/body/div[2]/div/div/div[1]/div/div[2]/input");
        By LoginButton = By.XPath("/html/body/div[2]/div/div/div[1]/div/div[4]/button");
        By EducationPage = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[1]/a[3]");
        By CertificationPage = By.XPath("//a[normalize-space()='Certifications']");

        public void LoginAction()
        {

            //Enter valid credentials
            string email = "ram_login@yahoo.co.uk";
            string password = "rithika";

            //click on signin button

            Thread.Sleep(5000);

            driver.FindElement(SignInButton).Click();
            driver.FindElement(EmailField).SendKeys(email);
            driver.FindElement(PasswordField).SendKeys(password);
            driver.FindElement(LoginButton).Click();
        }

        public void NavigateToEducationPage()
        {
            Thread.Sleep(3000);
            driver.FindElement(EducationPage).Click();
        }

        public void NavigateToCertificationPage()
        {
            Thread.Sleep(3000);
            driver.FindElement(CertificationPage).Click();
        }
    }
}
