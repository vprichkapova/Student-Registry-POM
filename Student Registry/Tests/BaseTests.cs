using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Student_Registry.Tests
{
    public class BaseTests
    {
        protected IWebDriver driver;

        [OneTimeSetUp]
        public void OneTimeSetUP() { 
        
            driver = new ChromeDriver();
        
        }
        [OneTimeTearDown]
        public void OneTimeRTearDown() {

            driver.Quit();

        driver.Dispose();

        
        }
    }
}
