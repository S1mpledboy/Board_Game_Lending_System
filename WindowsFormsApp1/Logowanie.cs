using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;


namespace WindowsFormsApp1
{
    public partial class Logowanie : Form
    {
        private string connectioAddress, password ;
        private bool isConnectionSucceful = false;
        SQLiteConnectionStringBuilder connectionString = new SQLiteConnectionStringBuilder();
        public Logowanie()
        {
            InitializeComponent();

        }


        private void Logowanie_Load(object sender, EventArgs e)
        {
            
        }

        private void CloseAppBTN_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void LogInBTN_Click(object sender, EventArgs e)
        {
            #region Login Logic
            if (String.IsNullOrWhiteSpace(LoginInput.Text))
            {
                MessageBox.Show("Wprowadż Login!");
            }
            else if (String.IsNullOrWhiteSpace(PasswordInputBar.Text))
            {
                MessageBox.Show("Wprowadż Hasło!");
            }
            else
            {
                connectioAddress = IPAddress.Text;
                ProgramManager.userName = LoginInput.Text;
                password = PasswordInputBar.Text;
                try 
                {
                    ConnectToDataBase(connectioAddress, ProgramManager.userName, password); 
                }
                catch(SQLiteException ex)
                {
                    if(ex.ErrorCode == 1)
                    {
                        MessageBox.Show("Niepoprawny IP adres");
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Niepoprawnie wprowadzony/-e login/hasło");
                        return;
                    }
                    
                }
                
            }
            #endregion

            if (isConnectionSucceful)
            {
                ProgramManager.ChangeTab(ActiveForm, ProgramManager.mainMenuForm);
                foreach(KeyValuePair<string, SQLiteCommand>command in ProgramManager.commandsSet)
                {
                    command.Value.Connection = ProgramManager.connection;
                }
                if(ProgramManager.lenders == null) 
                {
                    ProgramManager.lenders.Columns.Add("LenderName"); 

                }else if (ProgramManager.games == null) 
                {
                    ProgramManager.games.Columns.Add("GameName"); 
                }
                
                

            }
        }
        private void ConnectToDataBase(string baseAddrese, string user, string userPassword)
        {
            
            connectionString.DataSource = baseAddrese;
            connectionString.InitialCatalog = "LendAppDataBase";
            connectionString.TrustServerCertificate = true;
            connectionString.Authentication = SqlAuthenticationMethod.SqlPassword;
            connectionString.UserID = user;
            connectionString.Password = userPassword;
            ProgramManager.connection = new SqlConnection(connectionString.ConnectionString);
            ProgramManager.connection.Open();
            isConnectionSucceful = true;
            
        }

    }
}
