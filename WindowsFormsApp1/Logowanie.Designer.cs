
namespace WindowsFormsApp1
{
    partial class Logowanie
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Logowanie));
            this.LogInBTN = new System.Windows.Forms.Button();
            this.PasswordInputBar = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.LoginInput = new System.Windows.Forms.TextBox();
            this.CloseAppBTN = new System.Windows.Forms.Button();
            this.DatabaseAddrese = new System.Windows.Forms.Label();
            this.IPAddress = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // LogInBTN
            // 
            this.LogInBTN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LogInBTN.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.LogInBTN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LogInBTN.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.LogInBTN.FlatAppearance.BorderSize = 20;
            this.LogInBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LogInBTN.Location = new System.Drawing.Point(408, 407);
            this.LogInBTN.Margin = new System.Windows.Forms.Padding(4);
            this.LogInBTN.Name = "LogInBTN";
            this.LogInBTN.Size = new System.Drawing.Size(170, 56);
            this.LogInBTN.TabIndex = 0;
            this.LogInBTN.Text = "Zaloguj";
            this.LogInBTN.UseVisualStyleBackColor = false;
            this.LogInBTN.Click += new System.EventHandler(this.LogInBTN_Click);
            // 
            // PasswordInputBar
            // 
            this.PasswordInputBar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.PasswordInputBar.HideSelection = false;
            this.PasswordInputBar.Location = new System.Drawing.Point(193, 224);
            this.PasswordInputBar.Margin = new System.Windows.Forms.Padding(4);
            this.PasswordInputBar.Name = "PasswordInputBar";
            this.PasswordInputBar.PasswordChar = '*';
            this.PasswordInputBar.Size = new System.Drawing.Size(385, 24);
            this.PasswordInputBar.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(189, 190);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Hasło";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(194, 87);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Login";
            // 
            // LoginInput
            // 
            this.LoginInput.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LoginInput.HideSelection = false;
            this.LoginInput.Location = new System.Drawing.Point(198, 120);
            this.LoginInput.Margin = new System.Windows.Forms.Padding(4);
            this.LoginInput.Name = "LoginInput";
            this.LoginInput.Size = new System.Drawing.Size(385, 24);
            this.LoginInput.TabIndex = 3;
            // 
            // CloseAppBTN
            // 
            this.CloseAppBTN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.CloseAppBTN.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.CloseAppBTN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseAppBTN.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseAppBTN.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.CloseAppBTN.FlatAppearance.BorderSize = 20;
            this.CloseAppBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CloseAppBTN.Location = new System.Drawing.Point(198, 407);
            this.CloseAppBTN.Margin = new System.Windows.Forms.Padding(4);
            this.CloseAppBTN.Name = "CloseAppBTN";
            this.CloseAppBTN.Size = new System.Drawing.Size(170, 56);
            this.CloseAppBTN.TabIndex = 5;
            this.CloseAppBTN.Text = "Anuluj";
            this.CloseAppBTN.UseVisualStyleBackColor = false;
            this.CloseAppBTN.Click += new System.EventHandler(this.CloseAppBTN_Click);
            // 
            // DatabaseAddrese
            // 
            this.DatabaseAddrese.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.DatabaseAddrese.AutoSize = true;
            this.DatabaseAddrese.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DatabaseAddrese.Location = new System.Drawing.Point(195, 284);
            this.DatabaseAddrese.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.DatabaseAddrese.Name = "DatabaseAddrese";
            this.DatabaseAddrese.Size = new System.Drawing.Size(101, 25);
            this.DatabaseAddrese.TabIndex = 7;
            this.DatabaseAddrese.Text = "Adres IP";
            // 
            // IPAddress
            // 
            this.IPAddress.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.IPAddress.HideSelection = false;
            this.IPAddress.Location = new System.Drawing.Point(199, 318);
            this.IPAddress.Margin = new System.Windows.Forms.Padding(4);
            this.IPAddress.Name = "IPAddress";
            this.IPAddress.Size = new System.Drawing.Size(385, 24);
            this.IPAddress.TabIndex = 6;
            this.IPAddress.Text = "WIN-60PDT1RLSD6\\BOARDGAMELEND";
            // 
            // Logowanie
            // 
            this.AcceptButton = this.LogInBTN;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CancelButton = this.CloseAppBTN;
            this.ClientSize = new System.Drawing.Size(811, 598);
            this.Controls.Add(this.DatabaseAddrese);
            this.Controls.Add(this.IPAddress);
            this.Controls.Add(this.CloseAppBTN);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LoginInput);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PasswordInputBar);
            this.Controls.Add(this.LogInBTN);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Logowanie";
            this.Text = "Logowanie";
            this.Load += new System.EventHandler(this.Logowanie_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button LogInBTN;
        private System.Windows.Forms.TextBox PasswordInputBar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox LoginInput;
        private System.Windows.Forms.Button CloseAppBTN;
        private System.Windows.Forms.Label DatabaseAddrese;
        private System.Windows.Forms.TextBox IPAddress;
    }
}

