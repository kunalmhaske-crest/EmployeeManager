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

            // Act
            string result = frmEmpData.FormatSaveMessage(firstName, lastName);

            // Assert
            string expected = "First Name : Kunal\nLast Name : Mhaske";

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void SaveData_ShouldHandleEmptyNames()
        {
            // Arrange & Act
            string result = frmEmpData.FormatSaveMessage("", "");

            // Assert
            Assert.AreEqual("First Name : \nLast Name : ", result);
        }

        [TestMethod]
        public void ClearInputs_ShouldClearBothTextBoxes()
        {
            RunOnStaThread(() =>
            {
                // Arrange
                using (var form = new frmEmpData())
                {
                    form.SetInputValuesForTest("Kunal", "Mhaske");

                    // Act
                    form.ClearInputs();

                    // Assert
                    Assert.AreEqual("", form.FirstNameForTest);
                    Assert.AreEqual("", form.LastNameForTest);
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
