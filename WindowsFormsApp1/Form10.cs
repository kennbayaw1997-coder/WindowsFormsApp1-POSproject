using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace WindowsFormsApp1
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Visible = false;     // this = is the current form
            ProfitHistory s = new ProfitHistory();  //SignUp is the name of  my other form
            s.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Visible = false;     // this = is the current form
            Form7 s = new Form7();  //SignUp is the name of  my other form
            s.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // code for security
         
            SF_SalesHistory si = new SF_SalesHistory();
            si.ShowDialog();
            if (si.IsAuthenticated3)
            {
                this.Hide();
                this.Close();
            }
            else
            {
                MessageBox.Show("Access denied!");
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            // code for security
            SF_Profittable si = new SF_Profittable();
            si.ShowDialog();
            if (si.IsAuthenticated2)
            {
                this.Hide();
                this.Close();
            }
            else
            {
                MessageBox.Show("Access denied!");
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Visible = false;     // this = is the current form
            ITEMDETAILS s = new ITEMDETAILS();  //SignUp is the name of  my other form
            s.Visible = true;
        }

        private void SALESMODULE_Click(object sender, EventArgs e)
        {
            SF_Salesmodule si = new SF_Salesmodule();
            si.ShowDialog();
            if (si.IsAuthenticated1)
            {
                this.Hide();
                this.Close();
            }
            else
            {
                MessageBox.Show("Access denied!");
            }
        }

        private void MASPROLIST_Click(object sender, EventArgs e)
        {
            SF_MasterProductlist n = new SF_MasterProductlist();
            n.ShowDialog();
            if (n.IsAuthenticated)
            {
                this.Hide();
                this.Close();
            }
            else
            {
                MessageBox.Show("Access denied!");
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
           
        }

        private void back_Click(object sender, EventArgs e)
        {
            {
                MessageBox.Show("You are Leaving the POS SYSTEM ");
            }
            this.Visible = false;
            Form1 s = new Form1();
            s.Show();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            this.Visible = false;
            PaymentHistory s = new PaymentHistory();
            s.Show();
        }
    }
}
