using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CricStatUI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            TextPass.UseSystemPasswordChar = true;
        }

        private void LabelTitle_Click(object sender, EventArgs e)
        {

        }

        private void DiscLabel_Click(object sender, EventArgs e)
        {

        }

        private void CricLabel_Click(object sender, EventArgs e)
        {

        }

        private void buttonAnalyst_Click(object sender, EventArgs e)
        {
            Session.Role = "Analyst";
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }

        private void ButtonAdmin_Click(object sender, EventArgs e)
        {
            if(TextUsername.Text == "admin" && TextPass.Text == "1234")
            {
                Session.Role = "Admin";
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Incorrect password. Please try again.");
            }
        }
    }
}
