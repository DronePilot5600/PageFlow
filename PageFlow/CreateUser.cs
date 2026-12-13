using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PageFlow
{
    public partial class CreateUser : Form
    {
        public CreateUser()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bt_save_Click(object sender, EventArgs e)
        {
            if(tb_pwd.Text != tb_pwd_control.Text)
            {
                MessageBox.Show("Die Passwörter stimmer nicht überein! \n Bitte überprüfen!");
                return;
            }

            bool result = UserManagement.CreateUser(tb_uname.Text, tb_pwd.Text, cbk_IsAdmin.Checked, cbk_AddEditCustomers.Checked, cbk_AddEditCustomers.Checked, cbk_ResetPWDCustomer.Checked, cbk_AddManageUsers.Checked, cbk_ResetPWDUsers.Checked, cbk_AddManageBooks.Checked, cbk_AddManageGroups.Checked, cbk_AddManage_ReadingSkills.Checked);
            this.Close();


        }

        private void CreateUser_Load(object sender, EventArgs e)
        {

        }
    }
}
