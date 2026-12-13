using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PageFlow
{
    public partial class JustDebugPanel : Form
    {
        public JustDebugPanel()
        {
            InitializeComponent();
        }

        private void bt_add_debugpanel_Click(object sender, EventArgs e)
        {
            UserManagement.CreateUser(user.Text, pwd.Text, true, true, false, false, false, false, false,false, false);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void JustDebugPanel_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            
            
            Debug.WriteLine("Trying Login");
            bool Login_dec = UserManagement.CheckUserCredentials(User_L.Text, pwd_L.Text);
            Debug.WriteLine("Login Succesful \rCredential match:" + Login_dec);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool result = UserManagement.CheckUserPermissions(tb_perm.Text);
            MessageBox.Show(result.ToString());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UserManagement.GetAllUsernames();
        }
    }
}
