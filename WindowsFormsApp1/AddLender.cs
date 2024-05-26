using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace WindowsFormsApp1
{
    public partial class AddLender : Form
    {
        readonly string pattern = "(-\\.?)";
        string trimedPhoneNumber;
        public AddLender()
        {
            InitializeComponent();
           PhoneNumberInput.Click += new EventHandler(PhoneNumberInput_Click);
        }
        
        private void AddLender_Load(object sender, EventArgs e)
        {
            UserLabel.Text = ProgramManager.userName;
            ProgramManager.ShowCurrentTime(Clock);
        }

        private void ClockTick_Tick(object sender, EventArgs e)
        {
            ProgramManager.ShowCurrentTime(Clock);
        }

        private void HomeBTN_Click(object sender, EventArgs e)
        {
            ProgramManager.ChangeTab(ActiveForm, ProgramManager.mainMenuForm);
        }

        private void AddLenderBTN_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(LednderNameInput.Text)
                && !string.IsNullOrWhiteSpace(LenderSurnameInput.Text)
                && !string.IsNullOrWhiteSpace(PhoneNumberInput.Text))
            {

                GetLenderInfo();
                ProgramManager.commandsSet["AddLender"].ExecuteNonQuery();
                MessageBox.Show("Nowy wypozyczajacy został dodany");
                ClearInfo();
                
            }
            else
            {
                MessageBox.Show("Upewnij się że są podane Imię i nazwisko oraz numer telefonu");
            }

        }
        private string TrimPhoneNumber(string stringToTrim)
        {
            trimedPhoneNumber = Regex.Replace(stringToTrim, pattern, string.Empty);
            return trimedPhoneNumber;
        }
        private void GetLenderInfo()
        {
            ProgramManager.commandsSet["AddLender"].Parameters.AddWithValue("@Name", LednderNameInput.Text);
            ProgramManager.commandsSet["AddLender"].Parameters.AddWithValue("@Surname", LenderSurnameInput.Text);
            //The phone number should be trimmed before added to the database
            ProgramManager.commandsSet["AddLender"].Parameters.AddWithValue("@PhoneNumber", TrimPhoneNumber(PhoneNumberInput.Text));
            ProgramManager.commandsSet["AddLender"].Parameters.AddWithValue("@Description", AdditionalInfo.Text);
        }
        private void ClearInfo()
        {
            LednderNameInput.Text = string.Empty;
            LenderSurnameInput.Text = string.Empty;
            PhoneNumberInput.Text = string.Empty;
            AdditionalInfo.Text = string.Empty;
            ProgramManager.commandsSet["AddLender"].Parameters.Clear();
        }
        
        private void PhoneNumberInput_Click(object sender, EventArgs e)
        {
            PhoneNumberInput.SelectionStart = 0;
        }
    }

}
