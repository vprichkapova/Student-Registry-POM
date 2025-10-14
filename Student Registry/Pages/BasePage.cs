using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace Student_Registry.Pages
{
    public class BasePage
    {
        protected readonly IWebDriver driver;

        public BasePage(IWebDriver driver) {

            this.driver = driver;
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
        }

        public virtual string PageUrl { get; }

        public IWebElement HomePageLink => driver.FindElement(By.XPath("//a[text()='Home']"));

        public IWebElement ViewStudentsPageLink => driver.FindElement(By.XPath("//a[text()='View Students']"));

        public IWebElement AddStudentsLink => driver.FindElement(By.XPath("//a[text()='Add Student']"));

        public IWebElement PageTitle => driver.FindElement(By.TagName("h1"));

        public void Open() { 
        
            driver.Navigate().GoToUrl(PageUrl);
        }

        public bool IsOpen() {

            return driver.Url == PageUrl;
        
        }

        public string GetPageTitle() {

            return driver.Title;
        
        }

        public string GetPageHeadingText() {

            return PageTitle.Text;
        }
    }
}
