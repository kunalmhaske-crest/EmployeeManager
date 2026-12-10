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
        private void SaveData()
        {
            try
            {
                var firstName = txtFirstName.Text;
                var lastName = txtLastName.Text;
                MessageBox.Show($"First Name : {firstName}\nLast Name : {lastName}", System.Reflection.MethodBase.GetCurrentMethod().Name, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception Message - " + ex.Message + "\n" + "Exception Line No. - " + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), System.Reflection.MethodBase.GetCurrentMethod().Name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                txtFirstName.Text = txtLastName.Text = "";
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveData();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Text = txtLastName.Text = "";
        }
        #endregion
    }
    #endregion
}