using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace PageFlow
{
    internal static class Program
    {
        [STAThread]

        static void Main()
        {
            //IMPORTANT
            //This Program needs 2 Initialisation Files that are located in Appdata/Roaming
            //Pageflow_Properties.txt -> Has Things like the Servername and other stuff
            //AdminCReationFile.txt -> Only needed on the first boot up, when starting for the first time and the Table "Users" is empty it will create one Admin User by the Data provided in this file. After theres an Entry in the Table the Files is deleted and never searched for it again
            //To make the Program foolproof that no User can accidentally change the server connection string, the Program relies on the files mentioned above.
            //Because Creating the Files is a bit of a hassle, I created an Installer that can be Downloaded on the following Github repo:
            //https://github.com/DronePilot5600/PageFlowInstaller
            //I really wanted to include the function of changing the Constring without needing to change the Project so that the Librarian Program can be used on multiple Devices simalteniously.
            //Sorry for this really impractical solution, but that was the only Thing i thought could be easily understood by other People
            //And the Installer still has kind of a Problem, it relies on placing the files into the Appdata/Roaming Folder, meaning currently there is need to install the Program for every Single User on the PC
            //Im thinking about changing the Program in a kind that it uses c:/Program Files, but i dont think that you would like to give this Program Admin Rights, so it stays on Appdata for now

            #region Needed to run Program
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);



            Debug.WriteLine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\PageFlow_Properties.txt"); //ForDebug Reason want to check smt
            Debug.WriteLine(File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\PageFlow_Properties.txt"));

            if (!File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\PageFlow_Properties.txt")) //Checks for intialization file, adds foolprof so that the db is still changeable but cant be edited by accident from a User
            {
                MessageBox.Show("Information für Herr Professor Küppers \nUnser Program braucht nen Art \"Installer\" \nWeitere Infos und den Link zum Github Repo für den Installer finden Sie in der Program.cs");

                MessageBox.Show("PageFlow fehlt eine wichtige Datei. \n Dies kann daran liegen das der Installer noch nicht ausgeführt wurde. \n Bitte wenden Sie sich an Ihren Systemadministrator \n \n Details: \n Error: \n File missing(" + Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\PageFlow_Properties.txt" + ")");



                Environment.Exit(0);
            }

            ServerConnector.SetUpProgrambyFiles(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));

            ServerConnector.CreateFileStructure();


            #endregion

            //Application.Run(new Admin());
            //Application.Run(new Menu());
            //Parallel.Invoke(() => Application.Run(new Form1()), () => Application.Run(new JustDebugPanel())); //statring main Program and Debug Panel simalteniously so ist nice to test
            Application.Run(new Form1()); //The Entry Point meant for the User after finishing the Program
            //Application.Run(new JustDebugPanel());   
            //hopefully this will help
            

        }
    }


}

