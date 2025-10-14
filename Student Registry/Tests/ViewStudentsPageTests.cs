using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework.Internal;
using Student_Registry.Pages;

namespace Student_Registry.Tests
{
    public class ViewStudentsPageTests: BaseTests
    {
        [Test]
        public void Test_ViewStudentsPage_Content() {

            var viewStudentsPage = new ViewStudents(driver);
            viewStudentsPage.Open();

            Assert.AreEqual("Students", viewStudentsPage.GetPageTitle());
            Assert.AreEqual("Registered Students", viewStudentsPage.GetPageHeadingText());

            var registeredStudents = viewStudentsPage.GetStudentsList();

            foreach (var st in registeredStudents)
            {

                Assert.Multiple(() =>

                {
                    Assert.That(st.IndexOf("(") > 0, Is.True);
                    Assert.That(st.LastIndexOf(")") == st.Length - 1, Is.True);

                });
            }
            
        }
        [Test]
        public void Test_ViewStudentsPage_links() {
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
