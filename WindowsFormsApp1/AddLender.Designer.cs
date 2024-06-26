
namespace WindowsFormsApp1
{
    partial class AddLender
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
            this.components = new System.ComponentModel.Container();
            this.LenderNameLabel = new System.Windows.Forms.Label();
            this.LednderNameInput = new System.Windows.Forms.TextBox();
            this.LenderSurnameInput = new System.Windows.Forms.TextBox();
            this.LenderSurnameLabel = new System.Windows.Forms.Label();
            this.LenderPhoneNumberLabel = new System.Windows.Forms.Label();
            this.AddLenderBTN = new System.Windows.Forms.Button();
            this.UserLabel = new System.Windows.Forms.Label();
            this.Clock = new System.Windows.Forms.Label();
            this.ClockTick = new System.Windows.Forms.Timer(this.components);
            this.HomeBTN = new System.Windows.Forms.Button();
            this.PhoneNumberInput = new System.Windows.Forms.MaskedTextBox();
            this.LendersList = new System.Windows.Forms.ListView();
            this.Imie = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Nazwisko = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Numer_ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // LenderNameLabel
            // 
            this.LenderNameLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LenderNameLabel.AutoSize = true;
            this.LenderNameLabel.Location = new System.Drawing.Point(44, 25);
            this.LenderNameLabel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.LenderNameLabel.Name = "LenderNameLabel";
            this.LenderNameLabel.Size = new System.Drawing.Size(51, 25);
            this.LenderNameLabel.TabIndex = 0;
            this.LenderNameLabel.Text = "Imię";
            // 
            // LednderNameInput
            // 
            this.LednderNameInput.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LednderNameInput.Location = new System.Drawing.Point(49, 69);
            this.LednderNameInput.MaxLength = 30;
            this.LednderNameInput.Name = "LednderNameInput";
            this.LednderNameInput.Size = new System.Drawing.Size(234, 31);
            this.LednderNameInput.TabIndex = 1;
            // 
            // LenderSurnameInput
            // 
            this.LenderSurnameInput.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LenderSurnameInput.Location = new System.Drawing.Point(300, 69);
            this.LenderSurnameInput.MaxLength = 30;
            this.LenderSurnameInput.Name = "LenderSurnameInput";
            this.LenderSurnameInput.Size = new System.Drawing.Size(234, 31);
            this.LenderSurnameInput.TabIndex = 3;
            // 
            // LenderSurnameLabel
            // 
            this.LenderSurnameLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LenderSurnameLabel.AutoSize = true;
            this.LenderSurnameLabel.Location = new System.Drawing.Point(295, 25);
            this.LenderSurnameLabel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.LenderSurnameLabel.Name = "LenderSurnameLabel";
            this.LenderSurnameLabel.Size = new System.Drawing.Size(104, 25);
            this.LenderSurnameLabel.TabIndex = 2;
            this.LenderSurnameLabel.Text = "Nazwisko";
            // 
            // LenderPhoneNumberLabel
            // 
            this.LenderPhoneNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LenderPhoneNumberLabel.AutoSize = true;
            this.LenderPhoneNumberLabel.Location = new System.Drawing.Point(160, 140);
            this.LenderPhoneNumberLabel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.LenderPhoneNumberLabel.Name = "LenderPhoneNumberLabel";
            this.LenderPhoneNumberLabel.Size = new System.Drawing.Size(158, 25);
            this.LenderPhoneNumberLabel.TabIndex = 4;
            this.LenderPhoneNumberLabel.Text = "Numer telefonu";
            // 
            // AddLenderBTN
            // 
            this.AddLenderBTN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.AddLenderBTN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddLenderBTN.Location = new System.Drawing.Point(282, 311);
            this.AddLenderBTN.Name = "AddLenderBTN";
            this.AddLenderBTN.Size = new System.Drawing.Size(229, 78);
            this.AddLenderBTN.TabIndex = 8;
            this.AddLenderBTN.Text = "Dodaj Wypożyczającego";
            this.AddLenderBTN.UseVisualStyleBackColor = true;
            this.AddLenderBTN.Click += new System.EventHandler(this.AddLenderBTN_Click);
            // 
            // UserLabel
            // 
            this.UserLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.UserLabel.AutoSize = true;
            this.UserLabel.Location = new System.Drawing.Point(64, 364);
            this.UserLabel.Name = "UserLabel";
            this.UserLabel.Size = new System.Drawing.Size(57, 25);
            this.UserLabel.TabIndex = 9;
            this.UserLabel.Text = "User";
            // 
            // Clock
            // 
            this.Clock.AutoSize = true;
            this.Clock.Location = new System.Drawing.Point(682, 364);
            this.Clock.Name = "Clock";
            this.Clock.Size = new System.Drawing.Size(86, 25);
            this.Clock.TabIndex = 10;
            this.Clock.Text = "00/00/))";
            // 
            // ClockTick
            // 
            this.ClockTick.Tick += new System.EventHandler(this.ClockTick_Tick);
            // 
            // HomeBTN
            // 
            this.HomeBTN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeBTN.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.HomeBTN.Image = global::WindowsFormsApp1.Properties.Resources.house_619153__1_;
            this.HomeBTN.Location = new System.Drawing.Point(687, 33);
            this.HomeBTN.Name = "HomeBTN";
            this.HomeBTN.Size = new System.Drawing.Size(77, 73);
            this.HomeBTN.TabIndex = 11;
            this.HomeBTN.UseVisualStyleBackColor = true;
            this.HomeBTN.Click += new System.EventHandler(this.HomeBTN_Click);
            // 
            // PhoneNumberInput
            // 
            this.PhoneNumberInput.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.PhoneNumberInput.BackColor = System.Drawing.SystemColors.Window;
            this.PhoneNumberInput.Culture = new System.Globalization.CultureInfo("pl-PL");
            this.PhoneNumberInput.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.PhoneNumberInput.ImeMode = System.Windows.Forms.ImeMode.On;
            this.PhoneNumberInput.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite;
            this.PhoneNumberInput.Location = new System.Drawing.Point(165, 181);
            this.PhoneNumberInput.Mask = "000-000-000";
            this.PhoneNumberInput.Name = "PhoneNumberInput";
            this.PhoneNumberInput.Size = new System.Drawing.Size(234, 31);
            this.PhoneNumberInput.TabIndex = 12;
            this.PhoneNumberInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // LendersList
            // 
            this.LendersList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Imie,
            this.Nazwisko,
            this.Numer_ID});
            this.LendersList.HideSelection = false;
            this.LendersList.Location = new System.Drawing.Point(534, 112);
            this.LendersList.Name = "LendersList";
            this.LendersList.Size = new System.Drawing.Size(234, 225);
            this.LendersList.TabIndex = 13;
            this.LendersList.UseCompatibleStateImageBehavior = false;
            this.LendersList.View = System.Windows.Forms.View.List;
            // 
            // Imie
            // 
            this.Imie.Text = "Imie";
            // 
            // Nazwisko
            // 
            this.Nazwisko.Text = "Nazwisko";
            // 
            // Numer_ID
            // 
            this.Numer_ID.Text = "Numer_ID";
            // 
            // AddLender
            // 
            this.AcceptButton = this.AddLenderBTN;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.CancelButton = this.HomeBTN;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LendersList);
            this.Controls.Add(this.PhoneNumberInput);
            this.Controls.Add(this.HomeBTN);
            this.Controls.Add(this.Clock);
            this.Controls.Add(this.UserLabel);
            this.Controls.Add(this.AddLenderBTN);
            this.Controls.Add(this.LenderPhoneNumberLabel);
            this.Controls.Add(this.LenderSurnameInput);
            this.Controls.Add(this.LenderSurnameLabel);
            this.Controls.Add(this.LednderNameInput);
            this.Controls.Add(this.LenderNameLabel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "AddLender";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dodaj Wypożyczającego";
            this.Load += new System.EventHandler(this.AddLender_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LenderNameLabel;
        private System.Windows.Forms.TextBox LednderNameInput;
        private System.Windows.Forms.TextBox LenderSurnameInput;
        private System.Windows.Forms.Label LenderSurnameLabel;
        private System.Windows.Forms.Label LenderPhoneNumberLabel;
        private System.Windows.Forms.Button AddLenderBTN;
        private System.Windows.Forms.Label UserLabel;
        private System.Windows.Forms.Label Clock;
        private System.Windows.Forms.Timer ClockTick;
        private System.Windows.Forms.Button HomeBTN;
        private System.Windows.Forms.MaskedTextBox PhoneNumberInput;
        private System.Windows.Forms.ListView LendersList;
        private System.Windows.Forms.ColumnHeader Imie;
        private System.Windows.Forms.ColumnHeader Nazwisko;
        private System.Windows.Forms.ColumnHeader Numer_ID;
    }
}