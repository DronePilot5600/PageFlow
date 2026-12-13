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
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void btn_return_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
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

        /// <summary>
        /// Called when the Admin form is loaded.
        /// Loads all users into the DataGridView and applies rounded corners to PictureBox and Button controls.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Admin_Load(object sender, EventArgs e)
        {
            LoadUsers();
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

        private void btn_groups_Click(object sender, EventArgs e)
        {
            Admin_Groups ag = new Admin_Groups();
            ag.Show();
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

        /// <summary>
        /// Opens the CreateUser dialog, allowing an administrator to create a new user account.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_create_user_Click(object sender, EventArgs e)
        {
            var dialog = new CreateUser();
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.ShowDialog();
        }

        /// <summary>
        /// Loads all users from the database and displays their ID, username and administrator status in the users DataGridView.
        /// </summary>
        private void LoadUsers()
        {
            using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString()))
            {
                //The @ symbol allows for multi-line strings, making it easier to write SQL queries without needing to escape characters.
                conn.Open();
                string sql = @"SELECT id, username, IsAdmin FROM users";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvUsers.DataSource = dt;
            }
        }

        /// <summary>
        /// Opens the EditUsersDialog for the currently selected user.
        /// The selected user's ID is passed to the dialog so that the user's information can be modified.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_modify_user_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["id"].Value);


            var dialog = new EditUsersDialog();
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.UserID = userId;
            dialog.ShowDialog();
        }
    }

}