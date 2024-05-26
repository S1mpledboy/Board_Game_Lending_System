
namespace WindowsFormsApp1
{
    partial class MainMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenu));
            this.UserLabel = new System.Windows.Forms.Label();
            this.AddLenderBTN = new System.Windows.Forms.Button();
            this.LendGameBTN = new System.Windows.Forms.Button();
            this.ReturnGameBTN = new System.Windows.Forms.Button();
            this.TimeLabel = new System.Windows.Forms.Label();
            this.TimeUpdate = new System.Windows.Forms.Timer(this.components);
            this.ExitBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // UserLabel
            // 
            resources.ApplyResources(this.UserLabel, "UserLabel");
            this.UserLabel.Name = "UserLabel";
            // 
            // AddLenderBTN
            // 
            resources.ApplyResources(this.AddLenderBTN, "AddLenderBTN");
            this.AddLenderBTN.Name = "AddLenderBTN";
            this.AddLenderBTN.UseVisualStyleBackColor = true;
            this.AddLenderBTN.Click += new System.EventHandler(this.AddLenderBTN_Click);
            // 
            // LendGameBTN
            // 
            resources.ApplyResources(this.LendGameBTN, "LendGameBTN");
            this.LendGameBTN.Name = "LendGameBTN";
            this.LendGameBTN.UseVisualStyleBackColor = true;
            this.LendGameBTN.Click += new System.EventHandler(this.LendGameBTN_Click);
            // 
            // ReturnGameBTN
            // 
            resources.ApplyResources(this.ReturnGameBTN, "ReturnGameBTN");
            this.ReturnGameBTN.Name = "ReturnGameBTN";
            this.ReturnGameBTN.UseVisualStyleBackColor = true;
            // 
            // TimeLabel
            // 
            resources.ApplyResources(this.TimeLabel, "TimeLabel");
            this.TimeLabel.Name = "TimeLabel";
            // 
            // TimeUpdate
            // 
            this.TimeUpdate.Enabled = true;
            this.TimeUpdate.Tick += new System.EventHandler(this.TimeUpdate_Tick);
            // 
            // ExitBTN
            // 
            resources.ApplyResources(this.ExitBTN, "ExitBTN");
            this.ExitBTN.Image = global::WindowsFormsApp1.Properties.Resources.exit_9509812__1_;
            this.ExitBTN.Name = "ExitBTN";
            this.ExitBTN.UseVisualStyleBackColor = true;
            this.ExitBTN.Click += new System.EventHandler(this.ExitBTN_Click);
            // 
            // MainMenu
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.Controls.Add(this.ExitBTN);
            this.Controls.Add(this.TimeLabel);
            this.Controls.Add(this.ReturnGameBTN);
            this.Controls.Add(this.LendGameBTN);
            this.Controls.Add(this.AddLenderBTN);
            this.Controls.Add(this.UserLabel);
            this.Name = "MainMenu";
            this.Load += new System.EventHandler(this.MainMenu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label UserLabel;
        private System.Windows.Forms.Button AddLenderBTN;
        private System.Windows.Forms.Button LendGameBTN;
        private System.Windows.Forms.Button ReturnGameBTN;
        private System.Windows.Forms.Label TimeLabel;
        private System.Windows.Forms.Timer TimeUpdate;
        private System.Windows.Forms.Button ExitBTN;
    }
}