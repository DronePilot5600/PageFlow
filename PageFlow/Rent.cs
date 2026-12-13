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
    public partial class Rent : Form
    {
        public Rent()
        {
            InitializeComponent();
        }

        private void btn_goback_Click(object sender, EventArgs e)
        {
            Form goback = new Menu();
            goback.Show();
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
        /// Called when the Rent form is loaded.
        /// Loads all books, students and active rentals into the DataGridViews.
        /// Additionally applies rounded corners to all PictureBox controls on the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Rent_Load(object sender, EventArgs e)
        {
            Load_Books_DataGridView();
            Load_Students_DataGridView();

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

        /// <summary>
        /// Loads all customers (readers/students) from the database and displays them in the customers DataGridView.
        /// </summary>
        private void Load_Students_DataGridView()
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
        /// Loads all active rentals from the database.
        /// Joins customers and book information with the rental table and displays the result in the rentals DataGridView.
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
        /// Creates a new rental for the selected customer and book.
        /// Checks whether the book exists and whether copies are avialable.
        /// If successful, a rental record is created and the available book amount is reduces by one.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_lent_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    int customerId = int.Parse(txtCustomerId.Text);
            //    int bookId = int.Parse(txtBookId.Text);

            //    if (customerId <= 0 || bookId <= 0)
            //    {
            //        MessageBox.Show("Bitte geben Sie gültige positive Zahlen für Kunden-ID und Buch-ID ein.");
            //        return;
            //    }

            //    using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString())) //HERE NEEDS TO BE ADDED GETCONNSTRING!!! THIS NEEDS TO BE CHANGED
            //    {
            //        conn.Open();

            //        string useDB = "USE PageFlow_Development;";
            //        using (SqlCommand useCmd = new SqlCommand(useDB, conn))
            //        {
            //            useCmd.ExecuteNonQuery();
            //        }


            //        string checkSql = "SELECT amount FROM books WHERE id = @id";
            //        using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
            //        {
            //            checkCmd.Parameters.AddWithValue("@id", bookId);
            //            object result = checkCmd.ExecuteScalar();

            //            if (result == null)
            //            {
            //                MessageBox.Show("Buch-ID existiert nicht. Bitte geben Sie eine gültige Buch-ID ein.");
            //                return;
            //            }
            //        }


            //        string insertSql = "INSERT INTO Rental_Con (id, customer_id) VALUES (@id, @customerId)";
            //        using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
            //        {
            //            insertCmd.Parameters.AddWithValue("@id", bookId);
            //            insertCmd.Parameters.AddWithValue("@customerId", customerId); 
            //            insertCmd.ExecuteNonQuery();
            //        }

            //        string checkbook = "INSERT INTO Rental_Con (id, customer_id) VALUES (@id, @customerId)";

            //        using (SqlCommand checkCmd = new SqlCommand(checkbook, conn))
            //        {
            //            checkCmd.Parameters.AddWithValue("@id", bookId);
            //            int bookCount = (int)checkCmd.ExecuteScalar();

            //            if (bookCount == 0)
            //            {
            //                MessageBox.Show("Buch-ID existiert nicht. Bitte geben Sie eine gültige Buch-ID ein.");
            //                return;
            //            }
            //        }
            //    }

            //    MessageBox.Show("Buch erfolgreich ausgeliehen!");
            //    Load_Books_DataGridView();
            //    Load_Students_DataGridView();
            //    txtCustomerId.Clear();
            //    txtBookId.Clear();
            //}
            //catch (FormatException)
            //{
            //    MessageBox.Show("Ungültige Eingabe. Bitte geben Sie gültige Werte ein.");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Fehler: " + ex.Message);

            try
            {
                int customerId = int.Parse(txtCustomerId.Text);
                int bookId = int.Parse(txtBookId.Text);

                using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString()))
                {
                    conn.Open();

                    //Check if the book exists and has available copies
                    string checkSql = "SELECT amount FROM books WHERE id = @bookid";

                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        // The @ symbol marks a SQL parameter (placeholder).
                        // The actual value is assigned later using checkCmd.Paramters.AddWithValue
                        // Using parameters helps prevent SQL injection attacks and ensures correct data type handling.
                        checkCmd.Parameters.AddWithValue("@bookId", bookId);

                        // Executes the query and returns the value of the first column in the first row of the result set.
                        // All other rows and columns are ignored.
                        object result = checkCmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Buch existiert nicht.");
                            return;
                        }

                        int amount = Convert.ToInt32(result);

                        if (amount <= 0)
                        {
                            MessageBox.Show("Buch nicht verfügbar.");
                            return;
                        }
                    }

                    //Insert rental record
                    string insertSql = "INSERT INTO Rental_Con (book_id, customer_id) " + "VALUES (@bookId, @customerId)";

                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@bookId", bookId);
                        insertCmd.Parameters.AddWithValue("@customerId", customerId);
                        insertCmd.ExecuteNonQuery();
                    }

                    //Update book amount

                    string updateSql = "UPDATE books SET amount = amount - 1 WHERE id = @bookId";

                    using (SqlCommand updateCmd = new SqlCommand(updateSql, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@bookId", bookId);
                        updateCmd.ExecuteNonQuery();
                    }

                    LoadRentals();

                    MessageBox.Show("Buch erfolgreich ausgeliehen!");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler: " + ex.Message);
            }
        }
    }
}
