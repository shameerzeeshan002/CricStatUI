namespace CricStatUI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PanelMenu = new Panel();
            ButtonLogout = new Button();
            ButtonRanking = new Button();
            ButtonPlayers = new Button();
            PanelContent = new Panel();
            PanelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // PanelMenu
            // 
            PanelMenu.BackColor = Color.FromArgb(11, 59, 68);
            PanelMenu.Controls.Add(ButtonLogout);
            PanelMenu.Controls.Add(ButtonRanking);
            PanelMenu.Controls.Add(ButtonPlayers);
            PanelMenu.Dock = DockStyle.Left;
            PanelMenu.Location = new Point(0, 0);
            PanelMenu.Name = "PanelMenu";
            PanelMenu.Size = new Size(200, 544);
            PanelMenu.TabIndex = 0;
            // 
            // ButtonLogout
            // 
            ButtonLogout.Cursor = Cursors.Hand;
            ButtonLogout.Dock = DockStyle.Top;
            ButtonLogout.FlatAppearance.BorderSize = 0;
            ButtonLogout.FlatStyle = FlatStyle.Flat;
            ButtonLogout.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ButtonLogout.ForeColor = Color.White;
            ButtonLogout.Location = new Point(0, 100);
            ButtonLogout.Name = "ButtonLogout";
            ButtonLogout.Size = new Size(200, 50);
            ButtonLogout.TabIndex = 2;
            ButtonLogout.Text = "Logout";
            ButtonLogout.UseVisualStyleBackColor = true;
            ButtonLogout.Click += ButtonLogout_Click;
            // 
            // ButtonRanking
            // 
            ButtonRanking.Cursor = Cursors.Hand;
            ButtonRanking.Dock = DockStyle.Top;
            ButtonRanking.FlatAppearance.BorderSize = 0;
            ButtonRanking.FlatStyle = FlatStyle.Flat;
            ButtonRanking.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ButtonRanking.ForeColor = Color.White;
            ButtonRanking.Location = new Point(0, 50);
            ButtonRanking.Name = "ButtonRanking";
            ButtonRanking.Size = new Size(200, 50);
            ButtonRanking.TabIndex = 1;
            ButtonRanking.Text = "ICC Ranking";
            ButtonRanking.UseVisualStyleBackColor = true;
            ButtonRanking.Click += ButtonRanking_Click;
            // 
            // ButtonPlayers
            // 
            ButtonPlayers.Cursor = Cursors.Hand;
            ButtonPlayers.Dock = DockStyle.Top;
            ButtonPlayers.FlatAppearance.BorderSize = 0;
            ButtonPlayers.FlatStyle = FlatStyle.Flat;
            ButtonPlayers.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ButtonPlayers.ForeColor = Color.White;
            ButtonPlayers.Location = new Point(0, 0);
            ButtonPlayers.Name = "ButtonPlayers";
            ButtonPlayers.Size = new Size(200, 50);
            ButtonPlayers.TabIndex = 0;
            ButtonPlayers.Text = "Players";
            ButtonPlayers.UseVisualStyleBackColor = true;
            ButtonPlayers.Click += ButtonPlayers_Click;
            // 
            // PanelContent
            // 
            PanelContent.Dock = DockStyle.Fill;
            PanelContent.Location = new Point(200, 0);
            PanelContent.Name = "PanelContent";
            PanelContent.Size = new Size(778, 544);
            PanelContent.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 30, 38);
            ClientSize = new Size(978, 544);
            Controls.Add(PanelContent);
            Controls.Add(PanelMenu);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CricStat";
            FormClosed += MainForm_FormClosed;
            PanelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelMenu;
        private Button ButtonPlayers;
        private Button ButtonLogout;
        private Button ButtonRanking;
        private Panel PanelContent;
    }
}
