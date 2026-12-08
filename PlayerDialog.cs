using System.Drawing;
using System.Windows.Forms;

namespace CricStatUI
{
    public class PlayerDialog : Form
    {
        public PlayerModel Player { get; private set; } = new PlayerModel();
        private readonly TextBox[] box = new TextBox[7];

        public PlayerDialog(PlayerModel? old = null)
        {
            Text = old == null ? "Add Player" : "Update Player";
            ClientSize = new Size(400, 420);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(22, 36, 46);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            string[] names = { "Name", "Matches", "Runs", "Average", "Centuries", "Wickets", "Economy" };
            for (int i = 0; i < 7; i++)
            {
                Controls.Add(new Label { Text = names[i], Location = new Point(30, 33 + i * 45), AutoSize = true });
                box[i] = new TextBox
                {
                    Location = new Point(150, 30 + i * 45),
                    Width = 210,
                    BackColor = Color.FromArgb(40, 70, 90),
                    ForeColor = Color.White
                };
                Controls.Add(box[i]);
            }

            if (old != null)
            {
                object[] v = { old.Name, old.Matches, old.Runs, old.Average, old.Centuries, old.Wickets, old.Economy };
                for (int i = 0; i < 7; i++) box[i].Text = v[i].ToString();
            }

            var save = new Button
            {
                Text = "Save",
                Location = new Point(150, 355),
                Size = new Size(130, 40),
                BackColor = Color.FromArgb(150, 255, 235),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            save.Click += (s, e) => SavePlayer();
            Controls.Add(save);
        }

        private void SavePlayer()
        {
            if (string.IsNullOrWhiteSpace(box[0].Text) ||
                !int.TryParse(box[1].Text, out int m) ||
                !float.TryParse(box[2].Text, out float r) ||
                !float.TryParse(box[3].Text, out float a) ||
                !float.TryParse(box[4].Text, out float c) ||
                !float.TryParse(box[5].Text, out float w) ||
                !float.TryParse(box[6].Text, out float eco))
            {
                MessageBox.Show("Sab fields sahi bharo.");
                return;
            }
            Player = new PlayerModel
            {
                Name = box[0].Text.Trim(),
                Matches = m,
                Runs = r,
                Average = a,
                Centuries = c,
                Wickets = w,
                Economy = eco
            };
            DialogResult = DialogResult.OK;
        }
    }
}