using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Diagnostics;

namespace PageFlow
{
    public partial class Form1 : Form
    {
        private string currentFilePath = "C:\\Users\\hetze\\OneDrive - BHAK BHAS Kitzbühel\\Desktop\\Pageflow_Connection.txt";

        public bool Login_succeded = false;

        public Form1()
        {
            InitializeComponent();



            tb_usern.Text = "Benutzername";
            tb_pwd.Text = "Passwort";
            try
            {
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            UserManagement.Session_Uname = "";
        }

        private void textBox2_Enter(object sender, EventArgs e) //usern textbox
        {
            tb_usern.Text = "";
        }

        private void tb_pwd_Enter(object sender, EventArgs e)
        {
            tb_pwd.Text = "";
        }

        private void tb_pwd_Leave(object sender, EventArgs e)
        {
            if (tb_pwd.Text == "")
            {
                tb_pwd.Text = "Passwort";
            }
        }

        private void tb_usern_Leave(object sender, EventArgs e)
        {
            if (tb_usern.Text == "")
            {
                tb_usern.Text = "Benutzername";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Disable_tb();

            if (string.IsNullOrEmpty(currentFilePath))
            {
                MessageBox.Show("Bitte zuerste einen Dateipfad angeben!");
                return;
            }
            if (
                tb_usern.Text == "" ||
                tb_usern.Text == "Benutzername" ||

                tb_pwd.Text == "" ||
                tb_pwd.Text == "Passwort"
              )
            {
                MessageBox.Show("Ungültige Zugangsdaten, Bitte versuchen Sie es erneut!");
                Enable_tb();
            }

            else
            {
              
                Debug.WriteLine("Begin checking User Credentials");

                string usern = tb_usern.Text.ToLower(); //ich würde es kleingeschreiben lassen da die Leute den Name immer anders schreiben, und is decht egal wenn der Benutzername groß oder klein geschrieben is
                string pwd = tb_pwd.Text;

                Login_succeded = UserManagement.CheckUserCredentials(usern, pwd);

                if (Login_succeded == true)
                {

                    Form Menu = new Menu();
                    Menu.Show();
                    this.Hide();
                }

                else if (Login_succeded == false)
                {
                    MessageBox.Show("Falsches Passwort oder Falscher Benutzername. \n Bitte versuchen sie es erneut");
                    Enable_tb();
                    return;
                }
            }
        }
        private void MakeRounded(PictureBox pb)
            {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int radius = 30;
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pb.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(pb.Width - radius, pb.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, pb.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            pb.Region = new System.Drawing.Region(path); // <-- Region is from System.Drawing
        }

        private void MakeRoundedBT(Button bt)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int radius = 30;
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(bt.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(bt.Width - radius, bt.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, bt.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            bt.Region = new System.Drawing.Region(path); // <-- Region is from System.Drawing
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pb)
                {
                    MakeRounded(pb);
                    
                }

                if(c is Button bt)
                {
                    MakeRoundedBT(bt);
                }

            }
        }

        private void btn_gobacklogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Disable_tb()
        {
            tb_usern.Enabled = false;
            tb_pwd.Enabled = false;
        }

        private void Enable_tb()
        {
            tb_usern.Enabled = true;
            tb_pwd.Enabled = true;
        }
    }
}
