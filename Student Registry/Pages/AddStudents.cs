using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace Student_Registry.Pages
{
    public class AddStudents : BasePage
    {
        public AddStudents(IWebDriver driver) : base(driver)
        {
        }

        public override string PageUrl => "http://localhost:8080/add-student";

        public IWebElement nameInputField => driver.FindElement(By.CssSelector("input#name"));

        public IWebElement emailInputField => driver.FindElement(By.Id("email"));

        public IWebElement submitButton => driver.FindElement(By.CssSelector("body > form > button[type = 'submit']"));

        public IWebElement errorMessage => driver.FindElement(By.XPath("//div[text()='Cannot add student. Name and email fields are required!']"));
        public void AddStudent(string name, string email) { 
        
        nameInputField.SendKeys(name);
        emailInputField.SendKeys(email);
        submitButton.Click();

        }
        public string GetErrorMsg() {
        
            return errorMessage.Text;
        
        }
    }
}
