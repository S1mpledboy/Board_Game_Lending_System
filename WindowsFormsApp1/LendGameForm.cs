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
    public partial class LendGameForm : Form
    {

        SQLiteDataReader reader;
        public LendGameForm()
        {
            InitializeComponent();
        }

        private void LendGameForm_Load(object sender, EventArgs e)
        {
            
            ProgramManager.lenders = LoadData(ProgramManager.commandsSet["GetLendersListCommand"]);
            PopulateComboBox(LendersListBox, ProgramManager.lenders, "Name");
            UpdateGameList();

        }
        //display should be uniqe
        private void PopulateComboBox(ComboBox box, DataTable data, string display)
        {
            box.DisplayMember = display;
            box.DataSource = data.DefaultView;
        }
        //LoadData adds only string value type !!!
        private DataTable LoadData(SQLiteCommand command)
        {
            reader = command.ExecuteReader();
            DataTable Table = new DataTable();
            Table.Load(reader);
            reader.Close();
            return Table;
        }

        private void HomeBTN_Click(object sender, EventArgs e)
        {
            ProgramManager.ChangeTab(ActiveForm, ProgramManager.mainMenuForm);
        }

        private void lendGameBTN_Click(object sender, EventArgs e)
        {
            ProgramManager.commandsSet["LendGameCommand"].Parameters.Clear();
            ProgramManager.commandsSet["LendGameCommand"].Parameters.AddWithValue("@gameName", GameListBox.Text);
            ProgramManager.commandsSet["LendGameCommand"].Parameters.AddWithValue("@lenderName", LendersListBox.Text);
            ProgramManager.commandsSet["LendGameCommand"].ExecuteNonQuery();
            GameListBox.Text = string.Empty;
            LendersListBox.Text = string.Empty;
            MessageBox.Show("Gra zostala wypozyczona");
            UpdateGameList();


        }
        private void UpdateGameList()
        {
            ProgramManager.games = LoadData(ProgramManager.commandsSet["GetAvailableGameListCommand"]);
            PopulateComboBox(GameListBox, ProgramManager.games, "GameName");
        }
    }
}
