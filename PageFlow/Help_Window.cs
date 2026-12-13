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
    public partial class Help_Window : Form
    {
        public Help_Window()
        {
            InitializeComponent();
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

        private void Help_Window_Load(object sender, EventArgs e)
        {
            MakeRoundedBT(btn_Menu);
        }

        private void btn_Menu_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }
    }
}
