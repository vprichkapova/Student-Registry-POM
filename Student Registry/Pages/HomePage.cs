using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace Student_Registry.Pages
{
    public class HomePage : BasePage
    {

        public HomePage(IWebDriver driver) : base(driver) { 
        
        }

        public override string PageUrl => "http://localhost:8080/";

        public IWebElement registeredStudentCount => driver.FindElement(By.XPath("//p/b"));

        public int GetStudentsCount() { 

           string studentsCountText = registeredStudentCount.Text;

            return int.Parse(studentsCountText);
        }
        
    }
}
