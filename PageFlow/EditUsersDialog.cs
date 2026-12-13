using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PageFlow
{
    public partial class EditUsersDialog : Form
    {
        public int UserID { get; set; }


        public EditUsersDialog()
        {
            InitializeComponent();
        }

        private void bt_save_Click(object sender, EventArgs e)
        {

        }

        private void EditUsersDialog_Load(object sender, EventArgs e)
        {
            //DataTable dt = UserManagement.GetUserById(UserID);
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        //public static class UserManagement
        //{

        //}
    }
}