using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class SF_Profittable : Form
    {
        public bool IsAuthenticated2  { get; private set; }
        public SF_Profittable()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox7.Text == "bayawan123")
            {
                IsAuthenticated2 = true;
                Form9 s1 = new Form9();
                s1.Show();
                this.Hide();
                this.Close();
            }
            else
            {
                MessageBox.Show("Password is wrong");
                textBox7.Clear();
                textBox7.Focus();
            }
        }

        private void textBox7_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button5.PerformClick();
                return;
            }
        }
    }
}
