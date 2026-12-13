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
    public partial class Students : Form
    {
        public Students()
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

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Form gobackstudent = new Menu();
            gobackstudent.Show();
            this.Hide();
        }

        /// <summary>
        /// Called when the Students form is loaded.
        /// Loads all customers into the DataGridView and applies rounded corners to all PictureBox controls on the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Students_Load(object sender, EventArgs e)
        {
            Customers_Load();

            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pb)
                {
                    MakeRounded(pb);
                }

            }
        }

        /// <summary>
        /// Loads all customers from the database and displays them in the DataGridView.
        /// </summary>
        private void Customers_Load()
        {
            using(SqlConnection conn = new SqlConnection(ServerConnector.GetConString()))
            {
                conn.Open();
                string sql = "SELECT * FROM customers";
                
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            Rent rent = new Rent();
            rent.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Return ret = new Return();
            ret.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Books book = new Books();
            book.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Form1 log = new Form1();
            log.Show();
            this.Hide();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Advanced_Menu ad = new Advanced_Menu();
            ad.Show();
            this.Hide();
        }

        /// <summary>
        /// Adds a new customer (reader) to the database using the values enterd in the input controls.
        /// Validates required fields before inserting the record.
        /// After a successful insert operation, the customer list is refreshed and a confirmation message is displayed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_add_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtname.Text.Trim();
                string lastname = txtLastName.Text.Trim();
                string gender = txtGender.Text.Trim();
                int age = (int)NUDAge.Value;
                string readerGroup = txtGroup.Text.Trim();
                //CLASSID IS NOT YET IMPLEMENTED, NEEDS TO BE ADDED!!!

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(gender))
                {
                    MessageBox.Show("Bitte alle Felder ausfüllen.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString()))
                {
                    conn.Open();

                    string sql = "INSERT INTO customers (name, lastname, gender, age, reader_group) VALUES (@name, @lastname, @gender, @age, @readerGroup)";


                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@lastname", lastname);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@readerGroup", readerGroup);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Leser:in erfolgreich hinzugefügt!");
                    Customers_Load();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Hinzufügen des Lesers: " + ex.Message);
            }
        }
    } 
}
