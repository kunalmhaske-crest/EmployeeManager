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
        private string SaveData(string firstName, string lastName)
        {
            return $"First Name : {firstName}\nLast Name : {lastName}";
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string message = SaveData(txtFirstName.Text, txtLastName.Text);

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
        public static string FormatSaveMessage(string firstName, string lastName)
        {
            return $"First Name : {firstName}\nLast Name : {lastName}";
        }

        public void SetInputValuesForTest(string firstName, string lastName)
        {
            txtFirstName.Text = firstName;
            txtLastName.Text = lastName;
        }

        public string FirstNameForTest => txtFirstName.Text;

        public string LastNameForTest => txtLastName.Text;
        public void ClearInputs()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
        }

        #endregion
    }
    #endregion
}