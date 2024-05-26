
namespace WindowsFormsApp1
{
    partial class LendGameForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.HomeBTN = new System.Windows.Forms.Button();
            this.LendersListBox = new System.Windows.Forms.ComboBox();
            this.GameListBox = new System.Windows.Forms.ComboBox();
            this.Name = new System.Windows.Forms.Label();
            this.GameName = new System.Windows.Forms.Label();
            this.dateTextBox = new System.Windows.Forms.TextBox();
            this.DateOfLendLabel = new System.Windows.Forms.Label();
            this.lendGameBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // HomeBTN
            // 
            this.HomeBTN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.HomeBTN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeBTN.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.HomeBTN.Image = global::WindowsFormsApp1.Properties.Resources.house_619153__1_;
            this.HomeBTN.Location = new System.Drawing.Point(687, 33);
            this.HomeBTN.Name = "HomeBTN";
            this.HomeBTN.Size = new System.Drawing.Size(77, 73);
            this.HomeBTN.TabIndex = 12;
            this.HomeBTN.UseVisualStyleBackColor = true;
            this.HomeBTN.Click += new System.EventHandler(this.HomeBTN_Click);
            // 
            // LendersListBox
            // 
            this.LendersListBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LendersListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LendersListBox.FormattingEnabled = true;
            this.LendersListBox.Location = new System.Drawing.Point(62, 73);
            this.LendersListBox.Name = "LendersListBox";
            this.LendersListBox.Size = new System.Drawing.Size(352, 33);
            this.LendersListBox.TabIndex = 14;
            // 
            // GameListBox
            // 
            this.GameListBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.GameListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.GameListBox.FormattingEnabled = true;
            this.GameListBox.ItemHeight = 25;
            this.GameListBox.Location = new System.Drawing.Point(62, 173);
            this.GameListBox.MaxDropDownItems = 10;
            this.GameListBox.Name = "GameListBox";
            this.GameListBox.Size = new System.Drawing.Size(352, 33);
            this.GameListBox.TabIndex = 15;
            // 
            // Name
            // 
            this.Name.AutoSize = true;
            this.Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name.Location = new System.Drawing.Point(59, 28);
            this.Name.Name = "Name";
            this.Name.Size = new System.Drawing.Size(162, 25);
            this.Name.TabIndex = 16;
            this.Name.Text = "Wypozyczajacy";
            // 
            // GameName
            // 
            this.GameName.AutoSize = true;
            this.GameName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.GameName.Location = new System.Drawing.Point(59, 128);
            this.GameName.Name = "GameName";
            this.GameName.Size = new System.Drawing.Size(99, 25);
            this.GameName.TabIndex = 17;
            this.GameName.Text = "Tytuł Gry";
            // 
            // dateTextBox
            // 
            this.dateTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTextBox.Location = new System.Drawing.Point(62, 267);
            this.dateTextBox.Name = "dateTextBox";
            this.dateTextBox.Size = new System.Drawing.Size(352, 31);
            this.dateTextBox.TabIndex = 18;
            // 
            // DateOfLendLabel
            // 
            this.DateOfLendLabel.AutoSize = true;
            this.DateOfLendLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DateOfLendLabel.Location = new System.Drawing.Point(57, 229);
            this.DateOfLendLabel.Name = "DateOfLendLabel";
            this.DateOfLendLabel.Size = new System.Drawing.Size(203, 25);
            this.DateOfLendLabel.TabIndex = 19;
            this.DateOfLendLabel.Text = "Data Wypożyczenia";
            // 
            // lendGameBTN
            // 
            this.lendGameBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lendGameBTN.Location = new System.Drawing.Point(548, 151);
            this.lendGameBTN.Name = "lendGameBTN";
            this.lendGameBTN.Size = new System.Drawing.Size(216, 165);
            this.lendGameBTN.TabIndex = 20;
            this.lendGameBTN.Text = "Wypożycz grę";
            this.lendGameBTN.UseVisualStyleBackColor = true;
            this.lendGameBTN.Click += new System.EventHandler(this.lendGameBTN_Click);
            // 
            // LendGameForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lendGameBTN);
            this.Controls.Add(this.DateOfLendLabel);
            this.Controls.Add(this.dateTextBox);
            this.Controls.Add(this.GameName);
            this.Controls.Add(this.Name);
            this.Controls.Add(this.GameListBox);
            this.Controls.Add(this.LendersListBox);
            this.Controls.Add(this.HomeBTN);
            
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Wypożycz";
            this.Load += new System.EventHandler(this.LendGameForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button HomeBTN;
        private System.Windows.Forms.ComboBox LendersListBox;
        private System.Windows.Forms.ComboBox GameListBox;
        private System.Windows.Forms.Label Name;
        private System.Windows.Forms.Label GameName;
        private System.Windows.Forms.TextBox dateTextBox;
        private System.Windows.Forms.Label DateOfLendLabel;
        private System.Windows.Forms.Button lendGameBTN;
    }
}