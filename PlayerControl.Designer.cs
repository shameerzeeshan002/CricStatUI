namespace CricStatUI
{
    partial class PlayerControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TextSearch = new TextBox();
            ButtonSearch = new Button();
            GridPlayers = new DataGridView();
            ButtonAdd = new Button();
            ButtonDelete = new Button();
            ButtonUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)GridPlayers).BeginInit();
            SuspendLayout();
            // 
            // TextSearch
            // 
            TextSearch.BackColor = Color.FromArgb(26, 47, 58);
            TextSearch.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextSearch.ForeColor = Color.White;
            TextSearch.Location = new Point(326, 17);
            TextSearch.Name = "TextSearch";
            TextSearch.Size = new Size(300, 37);
            TextSearch.TabIndex = 0;
            TextSearch.TextChanged += TextSearch_TextChanged;
            // 
            // ButtonSearch
            // 
            ButtonSearch.BackColor = Color.FromArgb(29, 233, 214);
            ButtonSearch.FlatStyle = FlatStyle.Flat;
            ButtonSearch.ForeColor = Color.FromArgb(15, 30, 38);
            ButtonSearch.Location = new Point(670, 17);
            ButtonSearch.Name = "ButtonSearch";
            ButtonSearch.Size = new Size(110, 40);
            ButtonSearch.TabIndex = 1;
            ButtonSearch.Text = " Search";
            ButtonSearch.UseVisualStyleBackColor = false;
            ButtonSearch.Click += ButtonSearch_Click;
            // 
            // GridPlayers
            // 
            GridPlayers.AllowUserToAddRows = false;
            GridPlayers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GridPlayers.BackgroundColor = Color.FromArgb(26, 47, 58);
            GridPlayers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GridPlayers.Location = new Point(20, 70);
            GridPlayers.Name = "GridPlayers";
            GridPlayers.RowHeadersWidth = 62;
            GridPlayers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            GridPlayers.Size = new Size(760, 380);
            GridPlayers.TabIndex = 2;
            // 
            // ButtonAdd
            // 
            ButtonAdd.BackColor = Color.FromArgb(29, 233, 214);
            ButtonAdd.FlatStyle = FlatStyle.Flat;
            ButtonAdd.ForeColor = Color.FromArgb(15, 30, 38);
            ButtonAdd.Location = new Point(20, 470);
            ButtonAdd.Name = "ButtonAdd";
            ButtonAdd.Size = new Size(120, 40);
            ButtonAdd.TabIndex = 3;
            ButtonAdd.Text = "Add";
            ButtonAdd.UseVisualStyleBackColor = false;
            ButtonAdd.Click += ButtonAdd_Click;
            // 
            // ButtonDelete
            // 
            ButtonDelete.BackColor = Color.FromArgb(226, 75, 74);
            ButtonDelete.FlatStyle = FlatStyle.Flat;
            ButtonDelete.ForeColor = Color.White;
            ButtonDelete.Location = new Point(280, 470);
            ButtonDelete.Name = "ButtonDelete";
            ButtonDelete.Size = new Size(120, 40);
            ButtonDelete.TabIndex = 4;
            ButtonDelete.Text = "Delete";
            ButtonDelete.UseVisualStyleBackColor = false;
            ButtonDelete.Click += ButtonDelete_Click;
            // 
            // ButtonUpdate
            // 
            ButtonUpdate.BackColor = Color.FromArgb(29, 233, 214);
            ButtonUpdate.FlatStyle = FlatStyle.Flat;
            ButtonUpdate.ForeColor = Color.FromArgb(15, 30, 38);
            ButtonUpdate.Location = new Point(150, 470);
            ButtonUpdate.Name = "ButtonUpdate";
            ButtonUpdate.Size = new Size(120, 40);
            ButtonUpdate.TabIndex = 5;
            ButtonUpdate.Text = "Update";
            ButtonUpdate.UseVisualStyleBackColor = false;
            ButtonUpdate.Click += ButtonUpdate_Click;
            // 
            // PlayerControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(12, 30, 38);
            Controls.Add(ButtonUpdate);
            Controls.Add(ButtonDelete);
            Controls.Add(ButtonAdd);
            Controls.Add(GridPlayers);
            Controls.Add(ButtonSearch);
            Controls.Add(TextSearch);
            Name = "PlayerControl";
            Size = new Size(800, 560);
            Load += PlayerControl_Load;
            ((System.ComponentModel.ISupportInitialize)GridPlayers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextSearch;
        private Button ButtonSearch;
        private DataGridView GridPlayers;
        private Button ButtonAdd;
        private Button ButtonDelete;
        private Button ButtonUpdate;
    }
}
