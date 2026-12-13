using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PageFlow
{
    internal class UserManagement
    {
        public static string Session_Uname = "";

        public static SqlConnection con = new SqlConnection(ServerConnector.GetConString());

        public static SqlCommand cmd = new SqlCommand("", con);

        /// <summary>
        /// Creates a new user in the system with the specified credentials and permissions.
        /// </summary>
        /// <remarks>This method securely hashes the provided password before storing it in the database. 
        /// Ensure that the provided username is unique to avoid database constraint violations.</remarks>
        /// <param name="Username">The username for the new user. Cannot be null or empty.</param>
        /// <param name="Password">The password for the new user. This will be securely hashed before storage. Cannot be null or empty.</param>
        /// <param name="Admin">A value indicating whether the user has administrative privileges. <see langword="true"/> to grant admin
        /// rights; otherwise, <see langword="false"/>.</param>
        /// <param name="RentReturn">A value indicating whether the user has permission to rent and return items. <see langword="true"/> to grant
        /// this permission; otherwise, <see langword="false"/>.</param>
        /// <param name="AddEditCustomer">A value indicating whether the user has permission to add or edit customer records. <see langword="true"/>
        /// to grant this permission; otherwise, <see langword="false"/>.</param>
        /// <param name="ResetPasswordCustomer">A value indicating whether the user has permission to reset customer passwords. <see langword="true"/> to
        /// grant this permission; otherwise, <see langword="false"/>.</param>
        /// <param name="AddManageUser">A value indicating whether the user has permission to add and manage other users. <see langword="true"/> to
        /// grant this permission; otherwise, <see langword="false"/>.</param>
        /// <param name="ResetPasswordUser">A value indicating whether the user has permission to reset passwords for other users. <see
        /// langword="true"/> to grant this permission; otherwise, <see langword="false"/>.</param>
        /// <param name="AddManageBooks">A value indicating whether the user has permission to add and manage books. <see langword="true"/> to grant
        /// this permission; otherwise, <see langword="false"/>.</param>
        /// <param name="AddManageGroups">A value indicating whether the user has permission to add and manage groups. <see langword="true"/> to grant
        /// this permission; otherwise, <see langword="false"/>.</param>
        /// <param name="ExportDataFromBooks">A value indicating whether the user has permission to export data from books. <see langword="true"/> to
        /// grant this permission; otherwise, <see langword="false"/>.</param>
        /// <returns><see langword="true"/> if the user was successfully created; otherwise, <see langword="false"/> if an error
        /// occurred.</returns>
        public static bool CreateUser(string Username, string Password, bool Admin, bool RentReturn, bool AddEditCustomer, bool ResetPasswordCustomer, bool AddManageUser, bool ResetPasswordUser, bool AddManageBooks, bool AddManageGroups, bool ExportDataFromBooks)
        {
            Debug.WriteLine("Start creating User");
            string Hashedpwd = BCrypt.Net.BCrypt.HashPassword(Password);
            string connStr = ServerConnector.GetConString();

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(
            "INSERT INTO Users (Username, pwd, IsAdmin, RentReturn, AddEditCustomer, ResetPasswordCustomer, AddManageUser, ResetPasswordUser, AddManageBooks, AddManageGroups, ExportDataFromBooks) " +
            "VALUES (@Username, @Password, @Admin, @RentReturn, @AddEditCustomer, @ResetPasswordCustomer, @AddManageUser, @ResetPasswordUser, @AddManageBooks, @AddManageGroups, @ExportDataFromBooks)", con))
                {
                    //cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@Username", Username);
                    cmd.Parameters.AddWithValue("@Password", Hashedpwd);
                    cmd.Parameters.AddWithValue("@Admin", Admin ? 1 : 0);
                    cmd.Parameters.AddWithValue("@RentReturn", RentReturn ? 1 : 0);
                    cmd.Parameters.AddWithValue("@AddEditCustomer", AddEditCustomer ? 1 : 0);
                    cmd.Parameters.AddWithValue("@ResetPasswordCustomer", ResetPasswordCustomer ? 1 : 0);
                    cmd.Parameters.AddWithValue("@AddManageUser", AddManageUser ? 1 : 0);
                    cmd.Parameters.AddWithValue("@ResetPasswordUser", ResetPasswordUser ? 1 : 0);
                    cmd.Parameters.AddWithValue("@AddManageBooks", AddManageBooks ? 1 : 0);
                    cmd.Parameters.AddWithValue("@AddManageGroups", AddManageGroups ? 1 : 0);
                    cmd.Parameters.AddWithValue("@ExportDataFromBooks", ExportDataFromBooks ? 1 : 0);


                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    Debug.WriteLine("User created successfully");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Verifies whether the provided username and password match a valid user account.
        /// </summary>
        /// <remarks>This method checks the provided credentials against the stored hashed password for
        /// the specified username. If the username does not exist or the password does not match, the method returns
        /// <see langword="false"/>.</remarks>
        /// <param name="uname">The username to authenticate. Cannot be null or empty.</param>
        /// <param name="pwd">The plaintext password to verify. Cannot be null or empty.</param>
        /// <returns><see langword="true"/> if the username and password combination is valid; otherwise, <see
        /// langword="false"/>.</returns>
        public static bool CheckUserCredentials(string uname, string pwd)
        {
            try
            {
                con.Open();
                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT pwd FROM Users WHERE Username = @Username";
                cmd.Parameters.AddWithValue("@Username", uname);
                object hashedpwd = cmd.ExecuteScalar();

                cmd.Parameters.Clear();

                if (hashedpwd == null)
                {
                    con.Close();
                    return false;
                }

                bool result = BCrypt.Net.BCrypt.Verify(pwd, hashedpwd.ToString());
                con.Close();
                cmd.Parameters.Clear();
                Debug.WriteLine("Result Login:" + result);
                Session_Uname = uname;
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }


        }

        /// <summary>
        /// Checks whether the current user has the specified permission.
        /// </summary>
        /// <remarks>This method verifies the user's permission by querying the database for the 
        /// specified permission. The current session username must be set for the check  to succeed. If the session
        /// username is missing or the permission number is  invalid, the method returns <see
        /// langword="false"/>.</remarks>
        /// <param name="PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks">A string representing the permission to check. Valid values are: "1" for administrative permissions, "2" for
        /// rent/return operations,  "3" for adding or editing customers, "4" for resetting customer passwords,  "5" for
        /// adding or managing users, "6" for resetting user passwords,  "7" for adding or managing books, "8" for
        /// adding or managing groups,  and "9" for exporting data from books.</param>
        /// <returns><see langword="true"/> if the current user has the specified permission;  otherwise, <see
        /// langword="false"/>.</returns>
        public static bool CheckUserPermissions(string PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks)
        {
            string PermissionNeeded = "";

            if (PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks.Equals("1"))
            {
                PermissionNeeded = "IsAdmin";
            }
            else if (PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks.Equals("2"))
            {
                PermissionNeeded = "RentReturn";
            }
            else if (PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks.Equals("3"))
            {
                PermissionNeeded = "AddEditCustomer";
            }
            else if (PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks.Equals("4"))
            {
                PermissionNeeded = "ResetPasswordCustomer";
            }
            else if (PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks.Equals("5"))
            {
                PermissionNeeded = "AddManageUser";
            }
            else if (PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks.Equals("6"))
            {
                PermissionNeeded = "ResetPasswordUser";
            }
            else if (PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks.Equals("7"))
            {
                PermissionNeeded = "AddManageBooks";
            }
            else if (PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks.Equals("8"))
            {
                PermissionNeeded = "AddManageGroups";
            }
            else
            {
                Debug.WriteLine("Error: Permission Number in wrong format");
                return false;
            }

            Debug.WriteLine("Cehcking for Permission" + PermissionNumber_1IsAdmin_2RentReturn_3AddEditCustomers_4ResetPWDCustomer_5AddManageUsers_6AddResetPWDUser_7AddManageBooks_8AddManageGroups_9ExportDataFromBooks + "( " + PermissionNeeded + " ) From User " + Session_Uname);
            Debug.WriteLine("Whole Command: " + "SELECT " + PermissionNeeded + " FROM Users WHERE Username = @Username AND " + PermissionNeeded + "= 1");

            if (!Session_Uname.Equals(""))
            {
                try
                {
                    cmd.CommandText = "SELECT " + PermissionNeeded + " FROM Users WHERE Username = @Username AND " + PermissionNeeded + "= 1";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@Username", Session_Uname);
                    con.Open();


                    if (cmd.ExecuteScalar() != null)
                    {
                        con.Close();
                        return true;
                    }
                    else
                    {
                        con.Close();
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    return false;
                }
            }
            else
            {
                Debug.WriteLine("Error: Current Session Username missing");
                return false;
            }


        }

        /// <summary>
        /// Retrieves a list of all usernames from the database.
        /// </summary>
        /// <remarks>This method queries the database to fetch all usernames from the "users" table. If an
        /// error occurs during the database operation, the method returns <see langword="null"/>.</remarks>
        /// <returns>A <see cref="List{T}"/> of <see cref="string"/> containing all usernames, or <see langword="null"/> if an
        /// error occurs.</returns>
        public static List<string> GetAllUsernames()
        {
            DataGrid Usernames = new DataGrid();

            List<string> usernames = new List<string>();

            try
            {
                con.Open();
                cmd.CommandText = "SELECT * FROM users";
                SqlDataReader reader = cmd.ExecuteReader();

                Debug.WriteLine("StartListingUsers#################################################################");

                while (reader.Read())
                {
                    usernames.Add(reader[0].ToString());
                    Debug.WriteLine("Username: " + reader.Read().ToString());
                }

                Debug.WriteLine("EndListingUsers#################################################################");

                con.Close();
                return usernames;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }



            return null;
        }

        /// <summary>
        /// Determines whether the specified user has administrative privileges.
        /// </summary>
        /// <remarks>This method checks the database for the specified user's administrative status.  If
        /// the user does not exist or an error occurs during the operation, the method returns <see
        /// langword="false"/>.</remarks>
        /// <param name="Username">The username of the user to check. This value cannot be <see langword="null"/> or empty.</param>
        /// <returns><see langword="true"/> if the user has administrative privileges; otherwise, <see langword="false"/>.</returns>
        public static bool IsAdmin(String Username)
        {
            try
            {
                con.Open();
                cmd.CommandText = "SELECT IsAdmin FROM Users WHERE Username = @Username AND IsAdmin= 1";
                cmd.Parameters.AddWithValue("@Username", Username);
                if (cmd.ExecuteScalar() != null)
                {
                    con.Close();
                    return true;
                }
                else
                {
                    con.Close();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Retrieves a user from the database based on the specified user ID.
        /// The user data is returned as a DataTable containing all columns from the Users table.
        /// </summary>
        /// <param name="userId">The unique ID of the user to retrieve.</param>
        /// <returns>
        /// A Datatable containing the user's information.
        /// If no matching user is found, the DataTable will be empty
        /// </returns>
        public static DataTable GetUserById(int userId)
        {
            // Create an empty DataTable to store the query result
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(ServerConnector.GetConString()))
            {
                conn.Open();

                // Select the user with the specified ID
                string sql = "SELECT * FROM Users WHERE UserId = @UserID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // Add the user ID parameter to the query
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    // Execute the query and fill the DataTable with the result
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            // Return the user data
            return dt;
        }
    }
}
