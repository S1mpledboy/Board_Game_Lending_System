using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class MainMenu : Form
    {
       
        public MainMenu()
        {
            InitializeComponent();
            
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            UserLabel.Text += ProgramManager.userName;
            ProgramManager.ShowCurrentTime(TimeLabel);
        }


        private void TimeUpdate_Tick(object sender, EventArgs e)
        {
            ProgramManager.ShowCurrentTime(TimeLabel);
        }

        private void ExitBTN_Click(object sender, EventArgs e)
        {
            ProgramManager.ChangeTab(ActiveForm, ProgramManager.loginForm);
        }

        private void AddLenderBTN_Click(object sender, EventArgs e)
        {
            ProgramManager.ChangeTab(ActiveForm, ProgramManager.addLenderForm);
        }

        private void LendGameBTN_Click(object sender, EventArgs e)
        {
            ProgramManager.ChangeTab(ActiveForm, ProgramManager.lendGameForm);
        }
    }
}
