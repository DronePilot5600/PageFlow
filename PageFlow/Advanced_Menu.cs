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
    public partial class Advanced_Menu : Form
    {
        public Advanced_Menu()
        {
            InitializeComponent();
            menuStrip1.ForeColor = Color.White;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

            Form gobackstudent = new Menu();
            gobackstudent.Show();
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

        private void Advanced_Menu_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if(c is PictureBox pb)
                {
                    MakeRounded(pb);
                }

            }
            
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Menu mn = new Menu();
            mn.Show();
            this.Hide();
        }

        private void thing1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Admin ad = new Admin();
            ad.Show();
            this.Hide();
        }
    }
}
