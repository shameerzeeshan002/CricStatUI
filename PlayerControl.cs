using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CricStatUI
{
    public partial class PlayerControl : UserControl
    {
        public PlayerControl()
        {
            InitializeComponent();
            ButtonAdd.Visible = Session.IsAdmin;
            ButtonUpdate.Visible = Session.IsAdmin;
            ButtonDelete.Visible = Session.IsAdmin;

            GridPlayers.DataSource = new PlayerRepo().GetPlayers();

        }

        private void PlayerControl_Load(object sender, EventArgs e)
        {

        }

        private void ButtonSearch_Click(object sender, EventArgs e)
        {
            string s = TextSearch.Text.Trim();
            GridPlayers.DataSource = new PlayerRepo().GetPlayers()
                .Where(x => x.Name.ToLower().Contains(s.ToLower()))
                .ToList();
        }

        private void TextSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new PlayerDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    new PlayerRepo().Add(dialog.Player);
                    GridPlayers.DataSource = new PlayerRepo().GetPlayers();
                }
            }
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            var p = GridPlayers.CurrentRow?.DataBoundItem as PlayerModel;
            if (p == null)
            {
                MessageBox.Show("Select a player");
                return;
            }

            using (var dlg = new PlayerEditDialog(p))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    var repo = new PlayerRepo();
                    repo.Update(p);
                    GridPlayers.DataSource = null;
                    GridPlayers.DataSource = repo.GetPlayers();

                }
            }
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            var p = GridPlayers.CurrentRow?.DataBoundItem as PlayerModel;
            if (p == null)
            {
                MessageBox.Show("Select Player First");
                return;
            }

            var answer = MessageBox.Show(" Are you sure you want to delete " + p.Name + "?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes)
            {
                var repo = new PlayerRepo();
                repo.Delete(p);
                GridPlayers.DataSource = null;
                GridPlayers.DataSource = repo.GetPlayers();
            }
        }
    }
}
