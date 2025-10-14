using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace Student_Registry.Pages
{
    public class ViewStudents: BasePage
    {
        public ViewStudents(IWebDriver driver) : base(driver)
        {
        }
        public override string PageUrl => "http://localhost:8080/students";

        public ReadOnlyCollection<IWebElement> registeredStudentsList => driver.FindElements(By.XPath("//ul/li"));

        public string[] GetStudentsList() { 
        
        var studentsList = this.registeredStudentsList.Select(s => s.Text).ToArray();
            return studentsList;

        }
    }
}
