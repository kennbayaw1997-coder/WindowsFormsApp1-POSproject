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
    public partial class SF_Salesmodule : Form
    {
        public bool IsAuthenticated1 { get;private set; }
        public SF_Salesmodule()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
                if (textBox7.Text == "bayawan123")
                {
                IsAuthenticated1 = true;
                    SalesModule s1 = new SalesModule();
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
