using System;
using System.Drawing;
using System.Windows.Forms;

namespace CricStatUI
{
    public class PlayerEditDialog : Form
    {
        public PlayerEditDialog(PlayerModel p)
        {
            Text = "Update Player";
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(22, 36, 46);
            ForeColor = Color.White;
            ClientSize = new Size(320, 330);
            StartPosition = FormStartPosition.CenterParent;

            string[] fields = { "Name", "Matches", "Runs", "Average",
                                "Centuries", "Wickets", "Economy" };
            var boxes = new TextBox[fields.Length];

            for (int i = 0; i < fields.Length; i++)
            {
                Controls.Add(new Label { Text = fields[i], Left = 20, Top = 23 + i * 38, Width = 90 });
                boxes[i] = new TextBox
                {
                    Left = 120,
                    Top = 20 + i * 38,
                    Width = 180,
                    BackColor = Color.FromArgb(40, 70, 90),
                    ForeColor = Color.White,
                    Text = Convert.ToString(typeof(PlayerModel).GetProperty(fields[i])!.GetValue(p))
                };
                Controls.Add(boxes[i]);
            }

            var save = new Button
            {
                Text = "Save",
                Left = 120,
                Top = 285,
                Width = 180,
                Height = 32,
                BackColor = Color.FromArgb(150, 255, 235),
                ForeColor = Color.Black
            };
            save.Click += (s, e) =>
            {
                try
                {
                    if (boxes[0].Text.Trim() == "") throw new Exception();
                    var values = new object[fields.Length];
                    for (int i = 0; i < fields.Length; i++)
                        values[i] = Convert.ChangeType(boxes[i].Text.Trim(),
                            typeof(PlayerModel).GetProperty(fields[i])!.PropertyType);
                    for (int i = 0; i < fields.Length; i++)
                        typeof(PlayerModel).GetProperty(fields[i])!.SetValue(p, values[i]);
                    DialogResult = DialogResult.OK;
                }
                catch { MessageBox.Show("Sahi values likho."); }
            };
            Controls.Add(save);
        }
    }
}