#region Namespaces
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;				
#endregion
namespace EmployeeManager
{
    #region Class
    public partial class frmEmpData : Form
    {
        #region Constructor	
        public frmEmpData()
        {
            InitializeComponent();
            // Git learning test
        }
        #endregion
        #region Private Methods
        private string SaveData(string firstName, string lastName,string age,string gender)
        {
            return $"First Name : {firstName}\nLast Name : {lastName}\nAge : {age}\nGender : {gender}";
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string message = SaveData(txtFirstName.Text, txtLastName.Text, nudAge.Value.ToString(), cmbGender.Text);

                MessageBox.Show(message, "SaveData", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                ClearInputs();
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        //Test Code
        public static string FormatSaveMessage(string firstName, string lastName, string age, string gender)
        {
            return $"First Name : {firstName}\nLast Name : {lastName}\nAge : {age}\nGender : {gender}";
        }

        public void SetInputValuesForTest(string firstName, string lastName,string age, string gender)
        {
            txtFirstName.Text = firstName;
            txtLastName.Text = lastName;
            nudAge.Value = Convert.ToInt32(age);
            cmbGender.Text = gender;
        }

        public string FirstNameForTest => txtFirstName.Text;
        public string LastNameForTest => txtLastName.Text;
        public string AgeForTest => nudAge.Value.ToString();
        public string GenderForTest => cmbGender.Text;

        public void ClearInputs()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            nudAge.Value = 0;
            cmbGender.Text = "Select";
        }

        #endregion
    }
    #endregion
}