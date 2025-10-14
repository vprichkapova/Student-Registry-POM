using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Student_Registry.Pages;

namespace Student_Registry.Tests
{
    public class AddStudentsPageTests: BaseTests
    {
        [Test]
        public void Test_AddStudentsPage_Content() {

            var page = new AddStudents(driver);
            page.Open();

            Assert.AreEqual("Add Student", page.GetPageTitle());
            Assert.AreEqual("Register New Student", page.GetPageHeadingText());

            Assert.That(page.nameInputField.Text, Is.EqualTo(string.Empty));
            Assert.That(page.emailInputField.Text, Is.EqualTo(string.Empty));
            Assert.That(page.submitButton.Text, Is.EqualTo("Add"));
      
        }
        [Test]
        public void Test_AddStudentsPage_LInks() { 
        
            var page = new ViewStudents(driver);
            page.Open();
            page.HomePageLink.Click();
            Assert.IsTrue(new HomePage(driver).IsOpen());

            page.Open();
            page.ViewStudentsPageLink.Click();
            Assert.IsTrue(new ViewStudents(driver).IsOpen());

            page.Open();
            page.AddStudentsLink.Click();
            Assert.IsTrue(new AddStudents(driver).IsOpen());
        
        }
        [Test]
        public void Test_AddStudentPage_ValidStudent() {

            var page = new AddStudents(driver);
            page.Open();

            string name = GenerateRandomName();
            string email = GenerateRandomEmail(name);
        
            page.AddStudent(name, email);
            var viewStudents = new ViewStudents(driver);
            Assert.That(viewStudents.IsOpen(), Is.True);
            var students = viewStudents.GetStudentsList();
            string newStudent = name + " (" + email + ")";
            Assert.That(students, Does.Contain(newStudent));
        
        }
        [Test]

        public void Test_AddStudentPage_InvalidStudent() {

            var page = new AddStudents(driver);
            page.Open();
            var name = "";
            var email = "viki@gmail.com";

            page.AddStudent(name, email);
            Assert.Multiple(() => {

                Assert.That(page.IsOpen(), Is.True);
                Assert.That(page.errorMessage.Text, Does.Contain("Cannot add student."));
            
            });
        
        }

        private string GenerateRandomName() {

            var random = new Random();
            string[] names = { "Mario", "Luigi", "Peach", "Toad", "Yoshi" };
            return names[random.Next(names.Length)] + random.Next(1000, 9999).ToString();

        }
        private string GenerateRandomEmail(string name) {

            var random = new Random();
            string domain = "@gmail.com";
            return name.ToLower() + random.Next(1000, 9999).ToString() + domain;
        }
    }
}
