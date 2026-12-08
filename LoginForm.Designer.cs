namespace CricStatUI
{
    partial class LoginForm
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
            LabelTitle = new Label();
            buttonAnalyst = new Button();
            LabelUser = new Label();
            TextUsername = new TextBox();
            LabelPass = new Label();
            TextPass = new TextBox();
            ButtonAdmin = new Button();
            PanelLeft = new Panel();
            DiscLabel = new Label();
            CricLabel = new Label();
            PanelLeft.SuspendLayout();
            SuspendLayout();
            // 
            // LabelTitle
            // 
            LabelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelTitle.ForeColor = Color.White;
            LabelTitle.Location = new Point(438, 62);
            LabelTitle.Name = "LabelTitle";
            LabelTitle.Size = new Size(428, 75);
            LabelTitle.TabIndex = 0;
            LabelTitle.Text = "Welcome Back";
            LabelTitle.TextAlign = ContentAlignment.MiddleCenter;
            LabelTitle.Click += LabelTitle_Click;
            // 
            // buttonAnalyst
            // 
            buttonAnalyst.BackColor = Color.FromArgb(29, 233, 214);
            buttonAnalyst.Cursor = Cursors.Hand;
            buttonAnalyst.FlatStyle = FlatStyle.Flat;
            buttonAnalyst.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAnalyst.ForeColor = Color.FromArgb(15, 30, 38);
            buttonAnalyst.Location = new Point(510, 140);
            buttonAnalyst.Name = "buttonAnalyst";
            buttonAnalyst.Size = new Size(280, 45);
            buttonAnalyst.TabIndex = 1;
            buttonAnalyst.Text = "Login As Analyst";
            buttonAnalyst.UseVisualStyleBackColor = false;
            buttonAnalyst.Click += buttonAnalyst_Click;
            // 
            // LabelUser
            // 
            LabelUser.AutoSize = true;
            LabelUser.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelUser.ForeColor = SystemColors.ButtonHighlight;
            LabelUser.Location = new Point(510, 205);
            LabelUser.Name = "LabelUser";
            LabelUser.Size = new Size(99, 28);
            LabelUser.TabIndex = 2;
            LabelUser.Text = "Username";
            // 
            // TextUsername
            // 
            TextUsername.BackColor = Color.FromArgb(26, 47, 58);
            TextUsername.BorderStyle = BorderStyle.FixedSingle;
            TextUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextUsername.ForeColor = Color.White;
            TextUsername.Location = new Point(615, 205);
            TextUsername.Name = "TextUsername";
            TextUsername.Size = new Size(175, 37);
            TextUsername.TabIndex = 3;
            // 
            // LabelPass
            // 
            LabelPass.AutoSize = true;
            LabelPass.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelPass.ForeColor = SystemColors.ButtonFace;
            LabelPass.Location = new Point(510, 275);
            LabelPass.Name = "LabelPass";
            LabelPass.Size = new Size(93, 28);
            LabelPass.TabIndex = 4;
            LabelPass.Text = "Password";
            // 
            // TextPass
            // 
            TextPass.BackColor = Color.FromArgb(26, 47, 58);
            TextPass.BorderStyle = BorderStyle.FixedSingle;
            TextPass.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextPass.ForeColor = Color.White;
            TextPass.Location = new Point(615, 275);
            TextPass.Name = "TextPass";
            TextPass.Size = new Size(175, 37);
            TextPass.TabIndex = 5;
            TextPass.UseSystemPasswordChar = true;
            // 
            // ButtonAdmin
            // 
            ButtonAdmin.BackColor = Color.FromArgb(29, 233, 214);
            ButtonAdmin.Cursor = Cursors.Hand;
            ButtonAdmin.FlatStyle = FlatStyle.Flat;
            ButtonAdmin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ButtonAdmin.ForeColor = Color.FromArgb(15, 30, 38);
            ButtonAdmin.Location = new Point(510, 355);
            ButtonAdmin.Name = "ButtonAdmin";
            ButtonAdmin.Size = new Size(280, 45);
            ButtonAdmin.TabIndex = 6;
            ButtonAdmin.Text = "Admin Login";
            ButtonAdmin.UseVisualStyleBackColor = false;
            ButtonAdmin.Click += ButtonAdmin_Click;
            // 
            // PanelLeft
            // 
            PanelLeft.BackColor = Color.FromArgb(11, 59, 68);
            PanelLeft.Controls.Add(DiscLabel);
            PanelLeft.Controls.Add(CricLabel);
            PanelLeft.Dock = DockStyle.Left;
            PanelLeft.ForeColor = SystemColors.ControlLight;
            PanelLeft.Location = new Point(0, 0);
            PanelLeft.Name = "PanelLeft";
            PanelLeft.Size = new Size(400, 464);
            PanelLeft.TabIndex = 7;
            // 
            // DiscLabel
            // 
            DiscLabel.AutoSize = true;
            DiscLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DiscLabel.ForeColor = Color.LightGray;
            DiscLabel.Location = new Point(24, 251);
            DiscLabel.Name = "DiscLabel";
            DiscLabel.Size = new Size(360, 30);
            DiscLabel.TabIndex = 1;
            DiscLabel.Text = "Cricket Analytics And Match Insights";
            DiscLabel.Click += DiscLabel_Click;
            // 
            // CricLabel
            // 
            CricLabel.AutoSize = true;
            CricLabel.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CricLabel.ForeColor = Color.White;
            CricLabel.Location = new Point(77, 168);
            CricLabel.Name = "CricLabel";
            CricLabel.Size = new Size(236, 74);
            CricLabel.TabIndex = 0;
            CricLabel.Text = "CricStat";
            CricLabel.Click += CricLabel_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 30, 38);
            ClientSize = new Size(878, 464);
            Controls.Add(PanelLeft);
            Controls.Add(ButtonAdmin);
            Controls.Add(TextPass);
            Controls.Add(LabelPass);
            Controls.Add(TextUsername);
            Controls.Add(LabelUser);
            Controls.Add(buttonAnalyst);
            Controls.Add(LabelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            PanelLeft.ResumeLayout(false);
            PanelLeft.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelTitle;
        private Button buttonAnalyst;
        private Label LabelUser;
        private TextBox TextUsername;
        private Label LabelPass;
        private TextBox TextPass;
        private Button ButtonAdmin;
        private Panel PanelLeft;
        private Label DiscLabel;
        private Label CricLabel;
    }
}