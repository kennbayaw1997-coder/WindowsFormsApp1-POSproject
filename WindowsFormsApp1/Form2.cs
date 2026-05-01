using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        int Moneycos;
        string CurrentDate;
        string CurrentTime;
        int Exchange1;
        int Grandtotal;
        public Form2()
        {
            InitializeComponent();
        }
        private void Exchange()
        {
            Moneycos = Convert.ToInt16(textBox7.Text);
            Exchange1 = Moneycos - Grandtotal;
            textBox8.Text = Exchange1 + " Pesos".ToString();
        }
        private void empty()
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
        }

        private void updategrandtotal()
        {
            int total = 0;
            foreach (var item in listBox1.Items)
            {
                string line = item.ToString();
                string[] parts = line.Split(' ');
                int price = int.Parse(parts[1]);

                total = total + price;
            }

            Grandtotal = total;
            textBox6.Text = Grandtotal + " Pesos".ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

            if (textBox1.Text == string.Empty)
            {
                MessageBox.Show(" please fill the Item Name Box");
            }
            else if (textBox2.Text == string.Empty)
            {
                MessageBox.Show(" please fill the Price Box");
            }
            else if (textBox3.Text == string.Empty)
            {
                MessageBox.Show(" please fill the Quantity Box");
            }

            else
            {
                string item = textBox1.Text;
                if (!int.TryParse(textBox2.Text.Trim(), out int Price))
                {
                    MessageBox.Show("Warning: Price must be a valid number!!!");
                    textBox2.Text = string.Empty;
                    return;
                }
                if (!int.TryParse(textBox3.Text.Trim(), out int Quantity))
                {
                    MessageBox.Show("Warning: Quantity must be a valid number!!!");
                    textBox3.Text = string.Empty;
                    return;
                }
                int total = Price * Quantity;
                string dis = textBox4.Text;

                if (dis != string.Empty)
                {
                    MessageBox.Show(" are you sure of the value of Discount?");
                    int disc = Convert.ToInt16(textBox4.Text);
                    int discount = total * disc / 100;
                    int discountedtotal = total - discount;
                    textBox5.Text = discountedtotal + " Pesos".ToString();
                    listBox1.Items.Add(item + " " + discountedtotal);
                    Grandtotal = Grandtotal + discountedtotal;
                    textBox6.Text = Grandtotal + " Pesos ".ToString();
                    empty();
                }
                else
                {
                    MessageBox.Show(" No Discount Applied");
                    textBox5.Text = total + " Pesos".ToString();
                    listBox1.Items.Add(item + " " + total);
                    Grandtotal = Grandtotal + total;
                    textBox6.Text = Grandtotal + " Pesos ".ToString();
                    empty();
                }

            }


        }

        private void button7_Click(object sender, EventArgs e)
        {
            //int moneycos = Convert.ToInt16(textBox7.Text);
            //int exchange = moneycos - grandtotal;
            //textBox8.Text = exchange + " Pesos".ToString();
            Exchange();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show(" Please Select an Item in listbox");
                return;
            }
            if (textBox10.Text == string.Empty && textBox9.Text == string.Empty)
            {
                MessageBox.Show(" Warning: Both Item and Price is Empty!!!");
                return;
            }
            if (textBox9.Text == string.Empty)
            {
                MessageBox.Show("Warning: Item is Empty!!");
                return;
            }
            if (textBox10.Text == string.Empty)
            {
                MessageBox.Show("Warning: Price is empty!!");
                return;
            }

            string itemname = textBox9.Text;
            int Price = Convert.ToInt16(textBox10.Text);
            listBox1.Items[listBox1.SelectedIndex] = $"{itemname} {Price}";
            updategrandtotal();
            textBox9.Text = string.Empty;
            textBox10.Text = string.Empty;
        }



        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }


        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            string selected = listBox1.SelectedItem.ToString();
            string[] parts = selected.Split(' ');

            textBox9.Text = parts[0];        // item name
            textBox10.Text = parts[1];

        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show(" Please Select an Item in listbox");
            }
            if (listBox1.SelectedIndex >= 0)
            {
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
                textBox9.Text = string.Empty;
                textBox10.Text = string.Empty;
                updategrandtotal();

            }

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            textBox5.Text = string.Empty;
            textBox6.Text = string.Empty;
            textBox9.Text = string.Empty;
            textBox10.Text = string.Empty;

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MessageBxReceipt_Click(object sender, EventArgs e)
        {

            int num = 0;
            while (num < listBox1.Items.Count)
            {
                num = num + 1;
            }
            string receipt = "";
            foreach (string rec in listBox1.Items)
            {
                receipt = receipt + rec + "          Pesos" + "\n";

            }
            CurrentDate = dateTimePicker1.Value.ToString(" dddd, dd MMMM yyyy");
            CurrentTime = dateTimePicker1.Value.ToString(" hh:mm tt");

            MessageBox.Show(

               "Date:  " + CurrentDate + "\n"
               + "Time: " + CurrentTime + "\n"
                + "****************************" + "\n"
                + "GIF Innovations and Services." + "\n" // GOD is Faithful ( 1 Cor.1:9) 
                + "***************************" + "\n"
                + " **Items and its Price Purchased**" + "\n"
                + ".................................." + "\n"
               + receipt + "\n"
                   + "................................" + "\n"
                  + "***************************" + "\n"
                + "Grand Total:  " + Grandtotal
                + " Pesos" + "\n"
                + "****************************" + "\n"
                + "\n"
                + "Costumer Cash; " + Moneycos + "  Pesos" + "\n"
                + "Costumer Exchange: " + Exchange1
                + " Pesos " + "\n"
                + "Total Items: " + num + "\n"
                   + "****************************" + "\n"
                + " ******End of Receipt*******" + "\n"
                + "***************************" + "\n"
                , " Temporary Receipt"

                );


        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void samplecode_Click(object sender, EventArgs e)
        {
            int totality = listBox1.Items.Count;

            int num = 0;
            while (num < totality)
            {
                num = num + 1;
            }
            MessageBox.Show(num.ToString());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Visible = false;     // this = is the current form
            ProductsInStock s1 = new ProductsInStock();  //SignUp is the name of  my other form
            s1.Visible = true;

        }

        private void button10_Click(object sender, EventArgs e)
        {
            MessageBox.Show(" Are you Sure you want to Quit?");
            this.Visible = false;     // this = is the current form
            Form1 s = new Form1();  //SignUp is the name of  my other form
            s.Visible = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
