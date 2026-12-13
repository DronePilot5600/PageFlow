using System;
using System.Data.SqlClient;
using System.Net;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace PageFlow
{
    public partial class Return : Form
    {
        public Return()
        {
            InitializeComponent();
        }

        private void btn_goback_Click(object sender, EventArgs e)
        {
            Form btn_goback = new Menu();
            btn_goback.Show();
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
        /// Called when the Return form is loaded.
        /// Loads books, customers and active rentals into their DataGridViews.
        /// Addionally, it applies rounded corners to all PictureBox controls on the form for a more polished UI appearance.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Return_Load(object sender, EventArgs e)
        {
            LoadBooks();
            LoadCustomers();

            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pb)
                {
                    MakeRounded(pb);
                }

            }

            LoadRentals();
        }

        /// <summary>
        /// Loads all books from the database and displays them in the books DataGridView.
        /// </summary>
        private void LoadBooks()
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

        /// <summary>
        /// Loads all customers from the database and displays them in the customers DataGridView.
        /// </summary>
        private void LoadCustomers()
        {
            using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString()))
            {
                conn.Open();

                string sql = "SELECT * FROM customers";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DGV_ReaderID.DataSource = dt;
            }
        }

        /// <summary>
        /// Loads all active rentals from the database by joining customer and book information with the rental table.
        /// The results are displayed in the rentals DataGridView.
        /// </summary>
        private void LoadRentals()
        {
            using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString()))
            {
                conn.Open();
                string sql = "SELECT customers.id AS CustomerID, customers.name, customers.lastname, books.id as BookID, books.title FROM Rental_Con INNER JOIN customers ON Rental_Con.customer_id = customers.id INNER JOIN books ON Rental_Con.book_id = books.id";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);
                DGV_Rentals.DataSource = dt;

            }
        }
        private void pictureBox7_Click(object sender, EventArgs e)
        {
            Rent rent = new Rent();
            rent.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Books book = new Books();
            book.Show();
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
        /// Returns a rented book by removing the corresponding rental record from the database and increasing the available book amount by one.
        /// After a successful return, all DataGridViews are refreshed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_lent_Click(object sender, EventArgs e)
        {
            
            try
            {
                int CustomerId = int.Parse(txtreaderID.Text);
                int BookId = int.Parse(txtbookID.Text);

                using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString()))
                {
                    conn.Open();

                    string deleteSQL = "DELETE FROM Rental_Con WHERE customer_Id = " + CustomerId + " AND book_id = " + BookId;

                    using (SqlCommand cmd = new SqlCommand(deleteSQL, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string updateSQL = "UPDATE books SET amount = amount + 1 WHERE id = " + BookId;

                    using (SqlCommand cmd2 = new SqlCommand(updateSQL, conn))
                    {
                        cmd2.ExecuteNonQuery();
                    }

                    string checkSql = "SELECT amount FROM books WHERE id = @bookId";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@bookId", BookId);
                        object result = checkCmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Buch-ID existiert nicht. Bitte geben Sie eine gültige Buch-ID ein.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Buch erfolgreich zurückgegeben!");
                LoadBooks();
                LoadCustomers();
                LoadRentals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler:" + ex.Message);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
