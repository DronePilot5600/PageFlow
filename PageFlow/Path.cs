using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PageFlow
{
    public partial class Path : Form
    {
       private string currentFilePath = "";

        public Path()
        {
            InitializeComponent();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Textdateien (*.txt)|*.txt"
            };
            
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = ofd.FileName;

                using(StreamReader sr = new StreamReader(currentFilePath))
                {
                    textBox1.Text = sr.ReadToEnd();
                }
            }
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            Form1 path = new Form1();
            path.Show();
            this.Hide();
        }
    }
}
