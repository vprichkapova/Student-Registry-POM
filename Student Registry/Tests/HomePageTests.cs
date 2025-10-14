using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Student_Registry.Pages;

namespace Student_Registry.Tests
{
    public class HomePageTests : BaseTests
    {
        [Test]
        public void Test_Home_Page_Content() {

            var page = new HomePage(driver);
            page.Open();

            Assert.AreEqual("MVC Example", page.GetPageTitle());
            Assert.AreEqual("Students Registry", page.GetPageHeadingText());

            page.GetStudentsCount();
        
        }
        [Test]
        public void Test_Home_page_Links() {

            var page = new HomePage(driver);
            page.Open();
            page.HomePageLink.Click();
            Assert.IsTrue(new HomePage(driver).IsOpen());

            page.Open();
            page.AddStudentsLink.Click();
            Assert.IsTrue(new AddStudents(driver).IsOpen());


            page.Open();
            page.ViewStudentsPageLink.Click();
            Assert.IsTrue(new ViewStudents(driver).IsOpen());
            
        }

        
    }
}
