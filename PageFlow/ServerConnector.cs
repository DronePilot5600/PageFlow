using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace PageFlow
{

    internal class ServerConnector
    {
        public static string _constring = "";
        //perposes until it works TvT

        public static string unameadm;
        public static string pwdadm;

        public static SqlConnection con;
        public static SqlCommand com;
        private static string _commandtext;


        public static void SetConStringFromFile(String path)
        {
            //#region GetFixedFilePath //This is very important when seeting up Pageflow, before starting there needs to be a file created in the Documents of the User named "PageFlow_Properties.txt" otherwise the Programm will not start.

            //#endregion

            #region GetStuffFromFile
            string servername = "";
            bool sspi = false;
            string uname = "";
            string upasswd = "";

            try
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    servername = sr.ReadLine();
                    sspi = bool.Parse(sr.ReadLine());
                    uname = sr.ReadLine();
                    upasswd = sr.ReadLine();
                }
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
            #endregion

            #region UseStuffFromFileToBuildConstring

            if (sspi == false)
            {
                string tmpsspi = "false";

                _constring = "Data Source=" + servername + "; Integrated Security = " + tmpsspi + "; User Id =" + uname + "; Password=" + upasswd + ";";

                //_constring = "Data Source=10.0.0.202; Integrated Security = false;User Id = sa; Password = h29klu3505B#*;"; //debug

                Debug.WriteLine(_constring); //to check Constring
            }

            else if (sspi == true)
            {
                string tmpsspi = "true";
                _constring = "Data Source=" + servername + "; Integrated Security = " + tmpsspi + ";";

                Debug.WriteLine(_constring);
            }

            Debug.WriteLine("Constring built successfully");
            Debug.WriteLine("Constring: " + _constring);

            con = new SqlConnection(_constring);
            com = new SqlCommand("", con);
            #endregion
        }

        public static void GetStuffToCreateAdmin(String Path)
        {

            try
            {
                using (StreamReader sr = new StreamReader(Path))
                {
                    unameadm = sr.ReadLine();

                    pwdadm = sr.ReadLine();
                }

                Debug.WriteLine("Admin Creation File read successfully" + unameadm + " " + pwdadm);

            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }

            File.Delete(Path);
        }

        public static bool CheckConnetion()//Do i really need to explain that TvT
        {
            if(_constring.Equals(null))
            {
                Debug.WriteLine("Kein Serverweg spiezifiziert");
                return false;
            }

            try
            {
                con.Open();
                con.Close();
            }
            catch(Exception ex)
            {
                return false;
                throw ex; 
            }

            return true;

        }

        public static void CreateFileStructure() //checks whole Filesystem and creates Tables where needed, uses the public con mentioned above
        {
            bool needtocreateadmin = false;


            #region Check/Create Database and open con
            _commandtext = "SELECT name FROM sys.databases WHERE name = 'PageFlow_Development'"; //Sakrament Sackel Zement, wos isn des für a Schaß hier ~Pletzer
            com.CommandText = _commandtext;

            con.Open();


            var result = com.ExecuteScalar();

            if (result == null)
            {
                Debug.WriteLine("Creating Database");
                _commandtext = "CREATE DATABASE[PageFlow_Development] COLLATE SQL_Latin1_General_CP1_CI_AS;";
                com.CommandText = _commandtext;
                com.ExecuteNonQuery();
            }
            #endregion

            #region Select Database
            con.ChangeDatabase("PageFlow_Development");

            _constring = _constring.Replace("master", "PageFlow_Development"); //i know this is maybe not the most efficient to do this, but it works TvT

            #endregion

            #region  Check/Create Tbl Customers
            Debug.WriteLine("Check for Customers");
            _commandtext = "SELECT name FROM sys.tables WHERE name = 'customers'";
            com.CommandText = _commandtext;
            result = com.ExecuteScalar();

            if (result == null)
            {
                Debug.WriteLine("Creating Customers");
                _commandtext = "CREATE TABLE [dbo].[customers] ( [id]           INT          IDENTITY (1, 1) NOT NULL,  [name]         VARCHAR (32) NOT NULL, [lastname]     VARCHAR (32) NOT NULL, [gender]       VARCHAR (1)  NOT NULL, [age]          SMALLINT     NOT NULL,[reader_group] VARCHAR (50) NULL,PRIMARY KEY CLUSTERED ([id] ASC) );";
                com.CommandText = _commandtext;
                com.ExecuteNonQuery();
            }
            #endregion

            #region Check/Create Tbl Users
            Debug.WriteLine("Check for Tbl Users");
            _commandtext = "SELECT name FROM sys.tables WHERE name = 'users'";
            com.CommandText = _commandtext;
            result = com.ExecuteScalar();

            if(result == null)
            {
                Debug.WriteLine("Begin Creating TBL users");
                _commandtext = "CREATE TABLE [dbo].[Users] (\r\n    [id]                    INT           IDENTITY (1, 1) NOT NULL,\r\n    [username]              VARCHAR (32)  NULL,\r\n    [pwd]                   VARCHAR (150) NULL,\r\n    [IsAdmin]               BIT           NULL,\r\n    [RentReturn]           BIT           NULL,\r\n    [AddEditCustomer]      BIT           NULL,\r\n    [ResetPasswordCustomer] BIT           NULL,\r\n    [AddManageUser]         BIT           NULL,\r\n    [ResetPasswordUser]     BIT           NULL,\r\n    [AddManageBooks]        BIT           NULL,\r\n    [AddManageGroups]       BIT           NULL,\r\n    [ExportDataFromBooks]   BIT           NULL,\r\n    PRIMARY KEY CLUSTERED ([id] ASC)\r\n);\r\n\r\n";
                com.CommandText = _commandtext;
                com.ExecuteNonQuery();

                needtocreateadmin = true;

               
                //_commandtext = "INSERT INTO [dbo].[Users] ([username],[pwd],[IsAdmin],[RentReturn],[AddEditCustomer],[ResetPasswordCustomer],[AddManageUser],[ResetPasswordUser],[AddManageBooks],[AddManageGroups],[ExportDataFromBooks]) VALUES (@username,@pwd,1,1,1,1,1,1,1,1,1);";
                //com.CommandText = _commandtext;

                //Debug.WriteLine("Admin User created with Username: " + unameadm + " and Password: " + pwdadm);


                //com.Parameters.AddWithValue("@username", unameadm);
                //com.Parameters.AddWithValue("@pwd", pwdadm);



                //com.ExecuteNonQuery();

            }
            #endregion

            #region Check/Create Tbl books
            Debug.WriteLine("Check for Tbl books");
            _commandtext = "SELECT name FROM sys.tables WHERE name = 'books'";
            com.CommandText = _commandtext;
            result= com.ExecuteScalar();

            if(result == null)
            {
                Debug.WriteLine("Creating Tbl Books");
                _commandtext = "CREATE TABLE [dbo].[books] ([id] INT IDENTITY (1, 1) NOT NULL, [title]     VARCHAR (64) NULL, [author]    VARCHAR (32) NULL,[publisher] VARCHAR (32) NULL, [isbn]      VARCHAR (32) NULL,[edition]   INT          NULL, [language]  VARCHAR (32) NULL,[pages]     SMALLINT     NULL, [fsk]       SMALLINT     NULL,[amount]    SMALLINT     NULL, [year]      INT          NULL,PRIMARY KEY CLUSTERED ([id] ASC)); ";
                com.CommandText = _commandtext;
                com.ExecuteNonQuery();
            }
            #endregion

            #region Check/Create Tbl Genres
            Debug.WriteLine("Check for Tbl Books");
            _commandtext = "SELECT name FROM sys.tables WHERE name = 'Genre'";
            com.CommandText = _commandtext;
            result= com.ExecuteScalar();

            if (result == null)
            {
                Debug.WriteLine("Create TBL Genres");
                _commandtext = "CREATE Table Genre (id INT NOT NULL PRIMARY KEY, name VARCHAR(32), description TEXT);";
                com.CommandText = _commandtext;
                com.ExecuteNonQuery();
            }
            #endregion

            #region Check/Create Tbl ReadingSkill
            Debug.WriteLine("Check for Tbl ReadingSkill");
            com.CommandText = "SELECT name FROM sys.tables WHERE name = 'Reading_skill'";//Dunno why i used the variable in between in the cases above, i fix them later(hopefully)
            result = com.ExecuteScalar();

            if (result == null)
            {
                Debug.WriteLine("Create Tbl ReadingSKill");
                com.CommandText = "CREATE TABLE Reading_skill (id INT NOT NULL PRIMARY KEY, skillclass INT NOT NULL UNIQUE, description TEXT);";
                com.ExecuteNonQuery();

                com.CommandText = "ALTER TABLE [dbo].[Reading_skill]\r\nADD\r\n    [name]         NVARCHAR(100)  NOT NULL DEFAULT '',\r\n    [reader_level] TINYINT        NOT NULL DEFAULT 0,\r\n    [min_class]    TINYINT        NOT NULL DEFAULT 0;";
                com.ExecuteNonQuery();

                com.CommandText = "INSERT INTO [dbo].[Reading_skill]\r\n    ([id], [skillclass], [name], [reader_level], [min_class], [description])\r\nVALUES\r\n(1, 1, 'Leserabe Stufe 1', 1, 1, 'Einfache kurze Textabschnitte, sehr hoher Bildanteil, extragroße Fibelschrift, mit Leserätsel'),\r\n(2, 2, 'Leserabe Stufe 2', 2, 2, 'Geschichten mit kurzen Kapiteln, hoher Bildanteil, große Fibelschrift, mit Leserätsel'),\r\n(3, 3, 'Leserabe Stufe 3', 3, 3, 'Geschichten mit längeren Kapiteln, hoher Textanteil, Fibelschrift, mit Leserätsel');";
                com.ExecuteNonQuery();
            }
            #endregion

            #region Check/Create Tbl Groups
            Debug.WriteLine("Check for Groups");
            com.CommandText = "SELECT name FROM sys.tables WHERE name = 'Groups'";
            result = com.ExecuteScalar();

            if (result == null)
            {
                Debug.WriteLine("Create Tbl Grouüs");
                com.CommandText = "CREATE TABLE Groups (class_id INT NOT NULL PRIMARY KEY, class_name VARCHAR(50));";
                com.ExecuteNonQuery();
            }
            #endregion

            #region Check/Create Tbl Rental_Con
            Debug.WriteLine("Check for Rental_Con");
            com.CommandText = "SELECT name FROM sys.tables WHERE name = 'Rental_Con'";
            result = com.ExecuteScalar();

            if (result == null)
            {
                Debug.WriteLine("Create Tbl Rental_Con");
                com.CommandText = "CREATE TABLE [dbo].[Rental_Con] (\r\n    [book_id]     INT NOT NULL,\r\n    [customer_id] INT NOT NULL,\r\n    CONSTRAINT [PK_Rental_Conn] PRIMARY KEY CLUSTERED ([book_id] ASC, [customer_id] ASC),\r\n    CONSTRAINT [FK_Rental_Conn_Customer] FOREIGN KEY ([customer_id]) REFERENCES [dbo].[customers] ([id]),\r\n    CONSTRAINT [FK_Rental_Conn_Book] FOREIGN KEY ([book_id]) REFERENCES [dbo].[books] ([id])\r\n);";
                com.ExecuteNonQuery ();           
            }
            #endregion

            #region Check/Create Tbl Genre_Con
            Debug.WriteLine("Check for Tbl Genre_Con");
            com.CommandText = "SELECT name FROM sys.tables WHERE name = 'Genre_Con'";
            result = com.ExecuteScalar();

            if (result == null)
            {
                Debug.WriteLine("Creating Tbl Genre_Con");
                com.CommandText = "CREATE TABLE Genre_Con (genre_id INT NOT NULL, book_id INT NOT NULL, CONSTRAINT PK_Genre_Conn PRIMARY KEY (genre_id, book_id), CONSTRAINT FK_Genre_Conn_Genre FOREIGN KEY (genre_id) REFERENCES Genre(id), CONSTRAINT FK_Genre_Conn_Book FOREIGN KEY (book_id) REFERENCES books(id));";
                com.ExecuteNonQuery();
            }
            #endregion

            #region Check/Create Tbl Reading_Skill_Con
            Debug.WriteLine("Check for Tbl Reading_Skill_Con");
            com.CommandText = "SELECT name FROM sys.tables WHERE name = 'Reading_Skill_Con'";
            result = com.ExecuteScalar();

            if (result == null)
            {
                Debug.WriteLine("C´reating Tbl Reading_Skill_Con");
                com.CommandText = "CREATE TABLE Reading_skill_con (class_id INT NOT NULL, book_id INT NOT NULL, CONSTRAINT PK_Reading_skill_conn PRIMARY KEY (class_id, book_id), CONSTRAINT FK_Reading_skill_conn_Class FOREIGN KEY (class_id) REFERENCES Reading_skill(skillclass), CONSTRAINT FK_Reading_skill_conn_Book FOREIGN KEY (book_id) REFERENCES books(id));";
                com.ExecuteNonQuery();
            }
            #endregion

            

            Debug.WriteLine("#################################################################");
            Debug.WriteLine("Successfully Created FilesSystem/File System is intact");
            Debug.WriteLine("#################################################################");

            _constring = _constring + ("Initial Catalog = PageFlow_Development;");
            Debug.WriteLine("Succesfully changed constring to new db");
            Debug.WriteLine(_constring);

            if( needtocreateadmin == true)
            {
                Debug.WriteLine("Create Admin User");

                UserManagement.CreateUser(unameadm, pwdadm, true, true, true, true, true, true, true, true, true);
            }
           
        }



        //##################################################################Dunno if needed, it stays here now ig
        #region Do Evrything PLease Method
        //public static bool DoEverythingPlease(string servername, bool sspi, string uname, string upasswd) //does basically all the important methods above, without worrying about gettin the wrong order
        //{

        //    //BuildConnectionString(servername, sspi, uname, upasswd); //currently working on it
        //    Debug.WriteLine("Done Building Constring");
        //    Debug.WriteLine("Constring: " + _constring);
        //    Debug.WriteLine("Continue with Con Check");
        //    bool check = CheckConnetion();

        //    if (check == false)
        //    {
        //        return false;
        //    }

        //    Debug.WriteLine("Check succesfull");
        //    Debug.WriteLine("Creating Filestructure");
        //    CreateFileStructure();

        //    Debug.WriteLine("Everyhting done!");
        //    Debug.WriteLine("Have a nice Day");

        //    return true;
        //}
        #endregion

        public static string GetConString() //Yea, please dont execute me for that, i just didnt know how a gett/setter was fromatted.......(Fabian is innocent)
        {
            return _constring;
        }

        public static void SetUpProgrambyFiles(string Folder)
        {
            Debug.WriteLine("Start Setting up the program");
            Debug.WriteLine("Getting Constring from File");
            SetConStringFromFile(Folder + "\\PageFlow_Properties.txt");
            GetStuffToCreateAdmin(Folder + "\\AdminCreationFile.txt");
            Debug.WriteLine("Done getting Constring from File");
            Debug.WriteLine("Checking if Admin is needed and file is present");
        }

       
    }

}