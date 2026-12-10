using EmployeeManager;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;

namespace frmEmpDataTestProject
{
    [TestClass]
    public class frmEmpDataTests
    {
        [TestMethod]
        public void SaveData_ShouldReturnCorrectMessage()
        {
            // Arrange
            string firstName = "Kunal";
            string lastName = "Mhaske";
            string age = "27";
            string gender = "Male";
            // Act
            string result = frmEmpData.FormatSaveMessage(firstName, lastName, age, gender);

            // Assert
            string expected = "First Name : Kunal\nLast Name : Mhaske\nAge : 27\nGender : Male";

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void SaveData_ShouldHandleEmptyNames()
        {
            // Arrange & Act
            string result = frmEmpData.FormatSaveMessage("", "","0","Select");

            // Assert
            Assert.AreEqual("First Name : \nLast Name : \nAge : 0\nGender : Select", result);
        }

        [TestMethod]
        public void ClearInputs_ShouldClearBothTextBoxes()
        {
            RunOnStaThread(() =>
            {
                // Arrange
                using (var form = new frmEmpData())
                {
                    form.SetInputValuesForTest("Kunal", "Mhaske","27","Select");

                    // Act
                    form.ClearInputs();

                    // Assert
                    Assert.AreEqual("", form.FirstNameForTest);
                    Assert.AreEqual("", form.LastNameForTest);
                    Assert.AreEqual("0", form.AgeForTest);
                    Assert.AreEqual("Select", form.GenderForTest);
                }
            });
        }
        private void RunOnStaThread(Action action)
        {
            Exception exception = null;

            Thread thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    exception = ex;
                }
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            if (exception != null)
                throw exception;
        }
    }
}
