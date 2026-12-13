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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btn_rent_Click(object sender, EventArgs e)
        {
            Form rent = new Rent();
            rent.Show();
            this.Hide();
        }

        private void btn_return_Click(object sender, EventArgs e)
        {
            Form btn_return = new Return();
            btn_return.Show();
            this.Hide();
        }

        private void btn_books_Click(object sender, EventArgs e)
        {
            Form books = new Books();
            books.Show();
            this.Hide();
        }

        private void btn_students_Click(object sender, EventArgs e)
        {
            Form students = new Students();
            students.Show();
            this.Hide();
        }

        private void btn_gobacklogin_Click(object sender, EventArgs e)
        {
            Form gobacklogin = new Form1();
            gobacklogin.Show();
            this.Hide();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Form Advanced_menu = new Advanced_Menu();
            Advanced_menu.Show();
            this.Hide();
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

        private void Menu_Load(object sender, EventArgs e)
        {
            MakeRounded(pictureBox1);
            MakeRoundedBT(btn_Help);
        }

        private void btn_admin_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin();
            admin.Show();
            this.Hide();
        }

        private void btn_Help_Click(object sender, EventArgs e)
        {
            Help_Window help = new Help_Window();
            help.Show();
            this.Hide();
        }
    }
}
