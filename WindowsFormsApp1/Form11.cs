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
    public partial class SF_MasterProductlist : Form
    {
        public bool IsAuthenticated { get; private set; }
        public SF_MasterProductlist()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
                if (textBox7.Text == "bayawan123")
                {
                    IsAuthenticated = true;
                    ProductsInStock s1 = new ProductsInStock();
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

     
        private void SecurityForm_Load(object sender, EventArgs e)
        {
            
        }

        private void textBox7_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button5.PerformClick();
                return;
            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }
    }
}
