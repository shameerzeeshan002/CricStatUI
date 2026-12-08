using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CricStatUI
{
    public class RankingControl : UserControl
    {
        public RankingControl()
        {
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(22, 36, 46);

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(22, 36, 46)
            };
            grid.DefaultCellStyle.BackColor = Color.FromArgb(40, 70, 90);
            grid.DefaultCellStyle.ForeColor = Color.White;

            var type = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            type.Items.AddRange(new object[] { "Batting (Runs)", "Bowling (Wickets)" });

            type.SelectedIndexChanged += (s, e) =>
            {
                var players = new PlayerRepo().GetPlayers();
                var sorted = type.SelectedIndex == 0
                    ? players.OrderByDescending(p => p.Runs)
                    : players.OrderByDescending(p => p.Wickets);

                grid.DataSource = sorted.Select((p, i) =>
                    new { Rank = i + 1, p.Name, p.Matches, p.Runs, p.Wickets }).ToList();
            };

            Controls.Add(grid);
            Controls.Add(type);
            Load += (s, e) => type.SelectedIndex = 0;
        }
    }
}