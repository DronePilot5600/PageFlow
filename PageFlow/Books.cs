using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PageFlow
{
    public partial class Books : Form
    {
        //This needed to be added because the id of the books is auto increment and the user can't decide which id the book should have
        private int selected_book_id = -1;

        public Books()
        {
            InitializeComponent();
        }

        private void btn_gobackbooks_Click(object sender, EventArgs e)
        {
            Form gobackbooks = new Menu();
            gobackbooks.Show();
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

        /// <summary>
        /// Called when the Books form is loaded.
        /// Loads all books into the DataGridView and applies rounded corners to all PictureBox controls on the form for a more polished UI appearance.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Books_Load(object sender, EventArgs e)
        {
            Load_Books_DataGridView();
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pb)
                {
                    MakeRounded(pb);
                }

            }
        }

        /// <summary>
        /// Loads all books from the database and displas them in the books DataGridView.
        /// </summary>
        private void Load_Books_DataGridView()
        {
            using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString()))
            {
                conn.Open();
                string sql = "SELECT * FROM books";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DGV_BookID.DataSource = dt;
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            Rent enter = new Rent();
            enter.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Return ret = new Return();
            ret.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Students stud = new Students();
            stud.Show();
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
        /// Adds a new book to the database using the values entered in the input controls.
        /// After a successful inser operation, a confirmation message is displayed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_lent_Click(object sender, EventArgs e)
        {
            try
            {
                string isbn = txtISBN.Text.Trim();
                string title = txttitle.Text.Trim();
                string author = txtauthor.Text.Trim();
                string publisher = txtpublisher.Text.Trim();
                string edition = txtedition.Text.Trim();
                string language = txtlanguage.Text.Trim();
                string FSK = txtFSK.Text.Trim();
                int pages = (int)NUDpages.Value;
                int year = (int)NUDyear.Value;
                int amount = (int)NUDamount.Value;

                using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString())) //HERE NEEDS TO BE ADDED GETCONNSTRING!!! THIS NEEDS TO BE CHANGED!!!
                {
                    conn.Open();

                    // @ parameters are placeholders for values that will be safely passed into the SQL query to prevent SQL injection and allow dynamic input
                    string sql = "INSERT INTO books (isbn, title, author, publisher, edition, language, FSK, pages, year, amount) VALUES (@isbn, @title, @author, @publisher, @edition, @language, @FSK, @pages, @year, @amount)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@isbn", isbn);
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@author", author);
                        cmd.Parameters.AddWithValue("@publisher", publisher);
                        cmd.Parameters.AddWithValue("@edition", edition);
                        cmd.Parameters.AddWithValue("@language", language);
                        cmd.Parameters.AddWithValue("@FSK", FSK);
                        cmd.Parameters.AddWithValue("@pages", pages);
                        cmd.Parameters.AddWithValue("@year", year);
                        cmd.Parameters.AddWithValue("@amount", amount);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Buch hinzugefügt!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler: " + ex.Message);
            }


            //try
            //{
            //    //int id = int.Parse(txtBookId.Text); //HERE NEEDS TO BE ADDED txtID!!! THIS NEEDS TO BE CHANGED!!!
            //    string title = txttitle.Text.Trim();
            //    string author = txtauthor.Text.Trim();

            //    title = title.Replace("'", "''");
            //    author = author.Replace("'", "''");

            //    using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString())) //HERE NEEDS TO BE ADDED GETCONNSTRING!!! THIS NEEDS TO BE CHANGED!!!
            //    {
            //        conn.Open();
            //        string sql = "UPDATE books SET title = @title, author = @author WHERE id = @id";
            //        using (SqlCommand cmd = new SqlCommand(sql, conn))
            //        {
            //            cmd.Parameters.AddWithValue("@title", title);
            //            cmd.Parameters.AddWithValue("@author", author);
            //            cmd.Parameters.AddWithValue("@id", selected_book_id);
            //            cmd.ExecuteNonQuery();
            //        }
            //    }

            //    MessageBox.Show("Buch aktualisiert!");

            //    Load_Books_DataGridView();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Fehler: " + ex.Message);
            //}


            try
            {
                using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString())) //HERE NEEDS TO BE ADDED GETCONNSTRING!!! THIS NEEDS TO BE CHANGED!!!
                {
                    conn.Open();
                    string sql = "SELECT * FROM books"; //HERE NEEDS TO BE ADDED txtID!!! THIS NEEDS TO BE CHANGED!!!
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        DGV_BookID.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler: " + ex.Message);
            }

            LoadBooks();

            /// <summary>
            /// Reloads all books from the database and refreshes the books DataGridView.
            /// </summary>
            void LoadBooks()
            {
                using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString())) //HERE NEEDS TO BE ADDED GETCONNSTRING!!! THIS NEEDS TO BE CHANGED!!!
                {
                    conn.Open();
                    string sql = "SELECT * FROM books";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        DGV_BookID.DataSource = dt;
                    }
                }
            }
        }
    }
}
