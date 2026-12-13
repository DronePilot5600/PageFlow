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
    public partial class Admin_Groups : Form
    {
        public Admin_Groups()
        {
            InitializeComponent();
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

        private void Admin_Groups_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pb)
                {
                    MakeRounded(pb);
                }

                if (c is Button bt)
                {
                    MakeRoundedBT(bt);
                }

            }
        }

        private void btn_users_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin();
            admin.Show();
            this.Hide();
        }

        private void btn_readers_Click(object sender, EventArgs e)
        {
            Admin_Readers ar = new Admin_Readers();
            ar.Show();
            this.Hide();
        }

        private void btn_books_Click(object sender, EventArgs e)
        {
            Admin_Books ab = new Admin_Books();
            ab.Show();
            this.Hide();
        }

        private void btn_return_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        
    }
}
