using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text;
            if (textBox1.Text == string.Empty)
            {
                MessageBox.Show("Please input your email! ");
                textBox1.Focus();
                return;
            }
            string Pass = textBox2.Text;
            if (textBox2.Text == string.Empty)
            {
                MessageBox.Show("Plese input your Password! ");
                textBox2.Focus();
                return;
            }
            if (email != "User")
            {
                MessageBox.Show(" Email is Incorrect");
                textBox1.Text = string.Empty;
                textBox1.Focus();
            }
            else if (Pass != "bayawan")
            {
                MessageBox.Show(" Password is Incorrect");
                textBox2.Text = string.Empty;
                textBox2.Focus();
            }
            else
            {
                MessageBox.Show(" Welcome to POS System");

                this.Visible = false;     // this = is the current form
                DashBoard s = new DashBoard();  //SignUp is the name of  my other form
                s.Visible = true;
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox2.Focus();
                e.SuppressKeyPress = true;
                return;
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.KeyCode == Keys.Up)
            {
                button1.Focus();
                e.SuppressKeyPress = true;
                return;
            }
        }

        private void button1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox1.Focus();
                e.SuppressKeyPress = true;
                return;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
