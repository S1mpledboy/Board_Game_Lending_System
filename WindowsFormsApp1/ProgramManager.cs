using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Data;

namespace WindowsFormsApp1
{
    public static class ProgramManager
    {
        public static Logowanie loginForm = new Logowanie();
        public static MainMenu mainMenuForm = new MainMenu();
        public static AddLender addLenderForm = new AddLender();
        public static LendGameForm lendGameForm = new LendGameForm();
        public static DataTable lenders = new DataTable();
        public static DataTable games = new DataTable();
        public static string userName = null;
        public static SQLiteConnection connection;
        public static Dictionary<string, SQLiteCommand> commandsSet = new Dictionary<string, SQLiteCommand>() ;
        public static void StartProgrm()
        {
            commandsSet.Add("GetLendersListCommand", new SQLiteCommand("Select Name from LendersTable"));
            commandsSet.Add("GetAvailableGameListCommand", new SQLiteCommand("Select GameName from BoardGames Where Event = true AND LendedBy IS NULL OR LendedBy = ''"));
            commandsSet.Add("LendGameCommand", new SQLiteCommand("UPDATE BoardGames SET LendedBy = @lenderName WHERE Event = 1 AND GameName = @gameName"));
            commandsSet.Add("AddLender", new SQLiteCommand("INSERT INTO LendersTable(Name, Surname, PhoneNumber) VALUES(@Name, @Surname, @PhoneNumber)"));
            commandsSet.Add("GetLenderID", new SQLiteCommand("SELECT ID FROM LendersTable WHERE Name = @lenderName"));
            Application.Run(loginForm);
        }

        public static void ShowCurrentTime(Label clockLabel)
        {
            clockLabel.Text = DateTime.Now.ToString("HH:mm" + "\n" + "dd.MM.yyy");
        }
        public static void ChangeTab(Form currentForm, Form newForm)
        {
            currentForm.Hide();
            newForm.Show();
        }
    }
}
