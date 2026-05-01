using MySql.Data.MySqlClient;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace WindowsFormsApp1
{
    public partial class SalesModule : Form
    {
        int Index;
        int CostumerNumber;
        decimal UpdateGrossTotal; // update grandtotal
        decimal CostumerMoney;
        decimal CostumerExchange;
        string Time;
        string Date;


        DataTable tableitem = new DataTable();
        PrintDocument PrintDoc = new PrintDocument(); // for Printing purpose

        String sqlQuerry;
        MySqlDataAdapter DtA = new MySqlDataAdapter();

        DataSet Ds = new DataSet();
        String server = "localhost";
        String username = "root";
        String password = "@Holyholy/08";
        String database = "posproject";

        public SalesModule()
        {
            InitializeComponent();
            this.KeyDown += SalesModule_KeyDown;
        }

        private void UpdateGrossTota1l()
        {
            decimal UpdGTotal = 0;
            foreach (DataRow upd in tableitem.Rows)
            {
                decimal TotalPrice = upd.Field<decimal>("TotalPrice");
                UpdGTotal += TotalPrice; // for total gross Price Only
            }
            UpdateGrossTotal = Math.Round((UpdGTotal),2);
        }
        private void SavedPaymentHistory()
        {
            string Refnum = textBox12.Text;
            string Paymethod = textBox7.Text;
            string Cashname = textBox14.Text;
            string GcashRef = textBox10.Text;
            //***********************
            string connStr =
              "server=" + server + ";" +
              "user=" + username + ";" +
              "password=" + password + ";" +
              "database=" + database + ";";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        sqlQuerry = @"INSERT INTO posproject.paymenthistory(Reference_Number,GrossTotal_Amount,Costumer_Money,Costumer_Exchange,Payment_Method,Gcash_Ref,Cashier_Name)
                    VALUES
                   (@Reference_Number,@GrossTotal_Amount,@Costumer_Money,@Costumer_Exchange,@Payment_Method,@Gcash_Ref,@Cashier_Name)";

                            using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Reference_Number",Refnum);
                                cmd.Parameters.AddWithValue("@GrossTotal_Amount",UpdateGrossTotal);
                                cmd.Parameters.AddWithValue("@Costumer_Money",CostumerMoney);
                                cmd.Parameters.AddWithValue("@Costumer_Exchange",CostumerExchange);
                                cmd.Parameters.AddWithValue("@Payment_Method",Paymethod);
                                cmd.Parameters.AddWithValue("@Gcash_Ref", GcashRef);
                                cmd.Parameters.AddWithValue("@Cashier_Name",Cashname);
                                cmd.ExecuteNonQuery();
                            }

                        trans.Commit();
                    //    MessageBox.Show("Saved to Payment History!");
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (tableitem.Rows.Count == 0) // saved button click
            {
                MessageBox.Show("No current sales to Save");
                return;
            }


            string connStr =
              "server=" + server + ";" +
              "user=" + username + ";" +
              "password=" + password + ";" +
              "database=" + database + ";";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        sqlQuerry = @"
                    INSERT INTO posproject.SalesHistory1
                    (Item_code,Item_Name,Item_Description, Item_Price,Item_Qty,Item_Discount, 
                    Item_TotalPrice, Date_Saved)
                    VALUES
                    (@Item_code,@Item_Name,@Item_Description, @Item_Price,@Item_Qty ,@Item_Discount,
                     @Item_TotalPrice, @Date_Saved)";

                        foreach (DataRow row in tableitem.Rows)
                        {
                            using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Item_code", row["Item_code"]);
                                cmd.Parameters.AddWithValue("@Item_Name", row["Item_Name"]);
                                cmd.Parameters.AddWithValue("@Item_Description", row["Description"]);
                                cmd.Parameters.AddWithValue("@Item_Price", row["Price"]);
                                cmd.Parameters.AddWithValue("@Item_Qty", row["Qty"]);
                                cmd.Parameters.AddWithValue("@Item_Discount", row["Discount"]);
                                cmd.Parameters.AddWithValue("@Item_TotalPrice", row["TotalPrice"]);
                                cmd.Parameters.AddWithValue("@Date_Saved", DateTime.Today);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                   //     MessageBox.Show("Saved to Sale History!");
                        tableitem.Rows.Clear();               // clear DataTable
                        cleardata();
                        dataGridView1.Refresh();
                        dataGridView1.DataSource = tableitem;
                        textBox1.Focus();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            DashBoard s = new DashBoard();
            s.Show();
        }
        //******************Printing transaction***************
        private void Change_Click(object sender, EventArgs e)
        {
            CostumerMoney = Math.Round(decimal.Parse(textBox9.Text),2); // math.round if for decimal places
            CostumerExchange = Math.Round((CostumerMoney - UpdateGrossTotal),2);
            textBox11.Text = CostumerExchange.ToString() + " Pesos";
            textBox9.Text = Math.Round((CostumerMoney),2) + ".00 Pesos";

        }
        private void textBox9_KeyDown(object sender, KeyEventArgs e)
        {
                if (e.KeyCode == Keys.Enter)
                {
                            if (!decimal.TryParse(textBox9.Text, out decimal CostumerMoney))
                            {
                             MessageBox.Show("Warning: Costumer Money must be a number!!!");
                             textBox9.Focus();
                             return;
                            }
                   Change.PerformClick();  
                   textBox11.Focus();
                }
        }
        private void textBox11_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Payment.Focus();
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox7.Text = Payment.SelectedItem.ToString();
           // MessageBox.Show("Payment Saved");
            textBox7.Focus();
        }
        private string GeneratePayReference()
        {
            return DateTime.Now.ToString("yyyyMMdd-HHmmss");
        }
        private void PAyref()
        {
            if (textBox7.Text == "GCASH PAYMENT")
            {
                textBox12.Text = "GC-" + GeneratePayReference();
                textBox10.Focus();
                if (textBox10.Text == string.Empty)
                {
                    MessageBox.Show("Warning: Gcash Reference #. is Empty!", "Payment Method Transaction");
                    textBox10.Focus();
                    return;
                }
            }
            else if (textBox7.Text == "CASH ON HAND")
            {
                textBox12.Text = "CH-" + GeneratePayReference();
                textBox10.Text = "NONE";
                button1.Focus();
            }
            else if (textBox7.Text == "UTANG")
            {
                textBox12.Text = "UT-" + GeneratePayReference();
                textBox10.Text = "NONE";
                UTANG.Focus();
            }
            else if (textBox7.Text == "RETURN")
            {
                textBox12.Text = "RT-" + GeneratePayReference();
                textBox10.Text = "NONE";
                button1.Focus();
            }
            else
            {
                MessageBox.Show("Warning: Payment Box is Empty!", "Payment Method Transaction");
                textBox7.Focus();
            }

        }
        private void textBox7_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                    PAyref();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            CostumerNumber = CostumerNumber + 1;
            textBox8.Text = CostumerNumber.ToString();
            if (textBox8.Text == string.Empty)
            {
                MessageBox.Show("Warning: Costumer Number #. is Empty!", "Costumer Number Transaction");
                textBox10.Focus();
            }
            {
                DialogResult = MessageBox.Show(" Are you sure that Payment Transaction is Correct?", "Printing Process", MessageBoxButtons.YesNo);
                if (DialogResult == DialogResult.No)
                {
                    textBox9.Focus();
                }
                else if (DialogResult == DialogResult.Yes)
                {
                    SavedPaymentHistory();
                    Print.PerformClick();
                    SavedtoHistory.PerformClick();
                    NEW.Focus();
                }
                textBox9.Clear();
                textBox11.Clear();
                textBox12.Clear();
              //  textBox8.Clear();
                textBox7.Clear();
                textBox10.Clear();
            }
        }
        private void UTANG_Click(object sender, EventArgs e)
        {
           
            CostumerNumber = CostumerNumber + 1;
            textBox8.Text = CostumerNumber.ToString();
            {
                DialogResult = MessageBox.Show(" Are you sure that Payment Transaction is Correct?", "Printing Process", MessageBoxButtons.YesNo);
                if (DialogResult == DialogResult.No)
                {
                    textBox9.Focus();
                }
                else if (DialogResult == DialogResult.Yes)
                {
                    SavedPaymentHistory();
                    SaveUtangAsPDF();
                    SavedtoHistory.PerformClick();
                    NEW.Focus();
                }
                textBox9.Clear();
                textBox11.Clear();
                textBox12.Clear();
            //    textBox8.Clear();
                textBox7.Clear();
                textBox10.Clear();
            }
        }

        private void textBox10_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.Focus();
            }
        }
        private void textBox8_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Print.Focus();
            }
        }
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
             
                    Font headerFont = new Font("Arial", 12, FontStyle.Bold);
                    Font bodyFont = new Font("Arial", 9);
                    Font totalFont = new Font("Arial", 10, FontStyle.Bold);

                    int startX = 10;
                    int startY = 10;
                    int offsetY = 0;

                    // Store Header
                    e.Graphics.DrawString("MY POS STORE", headerFont, Brushes.Black, startX + 40, startY + offsetY);
                    offsetY += 25;

                    e.Graphics.DrawString("Official Receipt", bodyFont, Brushes.Black, startX + 55, startY + offsetY);
                    offsetY += 20;

                    e.Graphics.DrawString("Date: " + Date, bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;
                    e.Graphics.DrawString("Time: " + Time, bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;

                    e.Graphics.DrawString("Reciept #: " + textBox12.Text, bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;
                    e.Graphics.DrawString("VAT: " + " ", bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;
                    e.Graphics.DrawString("------------------------------------------", bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;

                    // Column headers
                    e.Graphics.DrawString("Item_Name ", bodyFont, Brushes.Black, startX, startY + offsetY);
                    e.Graphics.DrawString("Qty", bodyFont, Brushes.Black, startX + 120, startY + offsetY);
                    e.Graphics.DrawString("Price", bodyFont, Brushes.Black, startX + 160, startY + offsetY);
                    e.Graphics.DrawString("TotalPrice", bodyFont, Brushes.Black, startX + 220, startY + offsetY);
                    offsetY += 15;

                    e.Graphics.DrawString("------------------------------------------", bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 15;

                    // ITEMS FROM DATAGRIDVIEW
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string item = row.Cells["Item_Name"].Value?.ToString();
             
                    string[] words = item.Split(' ');
                    if (words.Length >= 3)
                    {
                        string firstword = words[0].ToUpper();
                        string secondword = words[1];
                        string thirdword = words[2];
                        //string fourthword = words[3];
                    item = firstword + " " + secondword.Substring(0, 3) + "." + " " + thirdword.Substring(0, 3) + "."; 

                    }

                        string qty = row.Cells["Qty"].Value?.ToString();
                        decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                        decimal total = Convert.ToDecimal(row.Cells["TotalPrice"].Value);

                        e.Graphics.DrawString(item, bodyFont, Brushes.Black, startX, startY + offsetY);
                        e.Graphics.DrawString(qty, bodyFont, Brushes.Black, startX + 120, startY + offsetY);
                        e.Graphics.DrawString(price.ToString(), bodyFont, Brushes.Black, startX + 160, startY + offsetY);
                        e.Graphics.DrawString(total.ToString(), bodyFont, Brushes.Black, startX + 220, startY + offsetY);
                        offsetY += 20;
                        //  grandTotal += total;
                    }

                    e.Graphics.DrawString("------------------------------------------", bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;

                    // GRAND TOTAL
                    e.Graphics.DrawString("TOTAL:", totalFont, Brushes.Black, startX + 30, startY + offsetY);
                    e.Graphics.DrawString(UpdateGrossTotal.ToString("0.00" + " Pesos"), totalFont, Brushes.Black, startX + 90, startY + offsetY);
                    offsetY += 30;

                    e.Graphics.DrawString("Costumer Money: " + textBox9.Text + " Pesos", bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;

                    e.Graphics.DrawString("Exchange: " + CostumerExchange + " Pesos", bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;

                    e.Graphics.DrawString("Payment: " + textBox7.Text, bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;

                   e.Graphics.DrawString("Cashier Name: " + textBox14.Text, bodyFont, Brushes.Black, startX, startY + offsetY);
                   offsetY += 20;
                   e.Graphics.DrawString("***_______________________________***", bodyFont, Brushes.Black, startX, startY + offsetY);
                    offsetY += 20;
                    e.Graphics.DrawString("THANK YOU FOR SHOPPING!!", bodyFont, Brushes.Black, startX + 40, startY + offsetY);
        }
        private void SaveUtangAsPDF()
        {
            try
            {
               
                // ===== RECEIPT SIZE =====
                int receiptWidth = 320;     // POS width
                int receiptHeight = 1200;   // enough space

                Bitmap bmp = new Bitmap(receiptWidth, receiptHeight);
                Graphics g = Graphics.FromImage(bmp);

                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                // ===== FONTS =====
                Font headerFont = new Font("Arial", 12, FontStyle.Bold);
                Font bodyFont = new Font("Arial", 9);
                Font totalFont = new Font("Arial", 10, FontStyle.Bold);

                int startX = 10;
                int startY = 10;
                int offsetY = 0;

                // ===== HEADER =====
                g.DrawString("MY POS STORE", headerFont, Brushes.Black, startX + 40, startY + offsetY);
                offsetY += 25;

                g.DrawString("Official Receipt", bodyFont, Brushes.Black, startX + 55, startY + offsetY);
                offsetY += 20;

                g.DrawString("Date: " + DateTime.Now.ToShortDateString(), bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 20;

                g.DrawString("Time: " + DateTime.Now.ToShortTimeString(), bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 20;

                g.DrawString("Receipt #: " + textBox12.Text, bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 20;

                g.DrawString("------------------------------------------", bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 15;

                // ===== COLUMN HEADERS =====
                g.DrawString("Item", bodyFont, Brushes.Black, startX, startY + offsetY);
                g.DrawString("Qty", bodyFont, Brushes.Black, startX + 120, startY + offsetY);
                g.DrawString("Price", bodyFont, Brushes.Black, startX + 160, startY + offsetY);
                g.DrawString("Total", bodyFont, Brushes.Black, startX + 220, startY + offsetY);
                offsetY += 15;

                g.DrawString("------------------------------------------", bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 15;

                // ===== ITEMS FROM DATAGRIDVIEW =====
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;


                    string item = row.Cells["Item_Name"].Value?.ToString();

                    string[] words = item.Split(' ');
                    if (words.Length >= 3)
                    {
                        string firstword = words[0].ToUpper();
                        string secondword = words[1];
                        string thirdword = words[2];
                      //  string fourthword = words[3];
                        item = firstword + " " + secondword.Substring(0, 3) + "." + " " + thirdword.Substring(0, 3) + ".";

                    }
                    string qty = row.Cells["Qty"].Value?.ToString();
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                    decimal total = Convert.ToDecimal(row.Cells["TotalPrice"].Value);

                    g.DrawString(item, bodyFont, Brushes.Black, startX, startY + offsetY);
                    g.DrawString(qty, bodyFont, Brushes.Black, startX + 120, startY + offsetY);
                    g.DrawString(price.ToString("0.00"), bodyFont, Brushes.Black, startX + 160, startY + offsetY);
                    g.DrawString(total.ToString("0.00"), bodyFont, Brushes.Black, startX + 220, startY + offsetY);

                    offsetY += 20;
                }

                g.DrawString("------------------------------------------", bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 20;

                // ===== TOTALS =====
                g.DrawString("TOTAL:", totalFont, Brushes.Black, startX + 30, startY + offsetY);
                g.DrawString(UpdateGrossTotal.ToString("0.00") + " Pesos", totalFont, Brushes.Black, startX + 90, startY + offsetY);
                offsetY += 30;

                g.DrawString("Cash: " + textBox9.Text + " Pesos", bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 20;

                g.DrawString("Change: " + CostumerExchange + " Pesos", bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 20;

                g.DrawString("Payment: " + textBox7.Text, bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 25;
                g.DrawString("Cashier Name: " + textBox14.Text, bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 25;

                g.DrawString("------------------------------------------", bodyFont, Brushes.Black, startX, startY + offsetY);
                offsetY += 20;

                g.DrawString("THANK YOU FOR SHOPPING!!", bodyFont, Brushes.Black, startX + 40, startY + offsetY);


                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Title = "Save Receipt";
                    saveFileDialog.Filter = "PNG Image|*.png";
                    saveFileDialog.FileName = "Utang" + ".png";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        bmp.Save(saveFileDialog.FileName, ImageFormat.Png);
                        MessageBox.Show("Receipt saved successfully:\n" + saveFileDialog.FileName);
                    }
                }

                g.Dispose();
                bmp.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating receipt: " + ex.Message);
            }
        }
        private void Print_Click(object sender, EventArgs e)
        {
         
            Date = dateTimePicker1.Value.ToString(" dddd, dd MMMM yyyy");
            Time = dateTimePicker1.Value.ToString(" hh:mm tt");

            //**************************************************** from AI

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = PrintDoc;
            preview.Width = 800;
            preview.Height = 600;
            preview.ShowDialog();
        }

        //****************Printing Transaction*****************
        private void SalesModule_Load(object sender, EventArgs e)
        {
           // tableitem.Columns.Add("Id", typeof(int));
            tableitem.Columns.Add("Item_code", typeof(string));
            tableitem.Columns.Add("Item_Name", typeof(string));
            tableitem.Columns.Add("Description", typeof(string));
            tableitem.Columns.Add("Price", typeof(decimal));
            tableitem.Columns.Add("Qty", typeof(decimal));
            tableitem.Columns.Add("Discount", typeof(decimal));
            tableitem.Columns.Add("TotalPrice", typeof(decimal));
    

            dataGridView1.DataSource = tableitem;
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 10);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);

            ADD.Text = "ADD (Alt + A)";
            ADD.Enabled = true;
            UPDATE.Text = "UPDATE (Alt + U)";
            UPDATE.Enabled = true;
            DELETE.Text = "DELETE (Alt + D)";
            DELETE.Enabled = true;
            NEW.Text = "NEW (Alt + N)";
            NEW.Enabled = true;

            PrintDoc.PrintPage += printDocument1_PrintPage; // for printing
           // Payment.Width = 250;
        }
       
        private void cleardata()
        {
            textBox1.Clear();
            textBox3.Clear();
            textBox6.Clear();
            textBox2.Clear();
            textBox13.Clear();
            textBox4.Clear();
        }

        private void accessdata()
        {
            DataRow Rowitem = tableitem.Rows[Index];

          //  int ItemId = Rowitem.Field<int>("Id");
            string ItemName = Rowitem.Field<string>("Item_Name");
            string ItemCode = Rowitem.Field<string>("Item_code");
            string Description = Rowitem.Field<string>("Description");
            double Price = Rowitem.Field<double>("Price");
            double Quantity = Rowitem.Field<double>("Qty");
            double Discount = Rowitem.Field<double>("Discount");
            double TotalPrice = Rowitem.Field<double>("TotalPrice");
  //          string itemCode = Rowitem.Field<string>("Sales_Date");
        //    textBox14.Text = ItemId.ToString();
            textBox1.Text = ItemName;
            textBox2.Text = Description;
            textBox3.Text = Price.ToString();
            textBox6.Text = Quantity.ToString();
            textBox4.Text = Discount.ToString();
            textBox13.Text = ItemCode.ToString();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Index = e.RowIndex;
            accessdata();
        }

        private void ADD_Click(object sender, EventArgs e)
        {
       
            if (textBox1.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Item Name!"); 
                textBox1.Focus();
                return;
            }
            if (textBox3.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Price!");
                textBox3.Focus();
                return;
            }
            if (textBox6.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Quantity!");
                textBox6.Focus();
                return;
            }
            if (textBox2.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Description!");
                textBox2.Focus();
                return;
            }
            if (textBox1.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Item Code!");
                textBox1.Focus();
                return;
            }
            //*********** for int checking************

            if (!decimal.TryParse(textBox3.Text, out decimal Price)) // checking if textBox5 is int or not
            {
                MessageBox.Show("Warning: Price must be a number!!!");
                textBox3.Focus();
                return;
            }
            if (!decimal.TryParse(textBox6.Text, out decimal Quantity))
            {
                MessageBox.Show("Warning: Quanity must be a number!!!");
                textBox6.Focus();
                return;
            }
            // for increment in Item Id

            { MessageBox.Show("ADD Button clicked!", " Add Button"); }
                textBox13.Focus();

            decimal Price1 = Math.Round(decimal.Parse(textBox3.Text),2);
            decimal Quantity1 = Math.Round(decimal.Parse(textBox6.Text),2);
            decimal TotalP = Math.Round((Price1 * Quantity1),2);


            DataRow Rowitem = tableitem.NewRow();
            if (textBox4.Text == String.Empty)
                {
                    {
                    //    MessageBox.Show("No Discount Applied!", "Discount");
                        decimal Dis = 0;
                     //   Rowitem["Id"] = textBox14.Text;
                        Rowitem["Item_code"] = textBox13.Text;
                        Rowitem["Item_Name"] = textBox1.Text;
                        Rowitem["Description"] = textBox2.Text;
                        Rowitem["Price"] = textBox3.Text;
                        Rowitem["Qty"] = textBox6.Text;
                        Rowitem["Discount"] = Dis;
                        Rowitem["TotalPrice"] = TotalP;
                        tableitem.Rows.Add(Rowitem);
                        textBox13.Text = dateTimePicker1.Value.ToString(" dddd, dd MMMM yyyy");
                        cleardata();
                }
                    
                }
            if (textBox4.Text != String.Empty)
                {
                    if (!decimal.TryParse(textBox4.Text, out decimal Dis))
                    {
                        MessageBox.Show("Warning: Discount must be a number!!!");
                        textBox4.Focus();
                    }
                {
                  //  MessageBox.Show("Discount Applied!", "Discount");

                    decimal Discount = Math.Round(decimal.Parse(textBox4.Text),2);
                    decimal D1 = TotalP * (Discount / 100);
                    decimal DF = TotalP - D1;
                    decimal DiscountedTotal = DF;

               //     Rowitem["Id"] = textBox14.Text;
                    Rowitem["Item_code"] = textBox13.Text;
                    Rowitem["Item_Name"] = textBox1.Text;
                    Rowitem["Description"] = textBox2.Text;
                    Rowitem["Price"] = textBox3.Text;
                    Rowitem["Qty"] = textBox6.Text;
                    Rowitem["Discount"] = Discount;
                    Rowitem["TotalPrice"] = DiscountedTotal;
                    tableitem.Rows.Add(Rowitem);
                    cleardata();
          
                }
                    
            }

            UpdateGrossTota1l();
            textBox5.Text = UpdateGrossTotal + " Pesos".ToString();
            MessageBox.Show("ADDED SUCCESSFULY!!", "ADD BUTTON CLICKED");
            textBox7_Search.Focus();
        }
        private void UPDATE_Click(object sender, EventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("Are you Sure that all Details are Correct?", "UPDATE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    textBox1.Focus();
                    return;
                }
            }
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Data table is Empty!!");
                return;
            }
            if (textBox1.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Item Name!");
                textBox1.Focus();
                return;
            }
            if (textBox3.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Price!");
                textBox3.Focus();
                return;
            }
            if (textBox6.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Quantity!");
                textBox6.Focus();
                return;
            }
            if (textBox2.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Description!");
                textBox2.Focus();
                return;
            }
            if (textBox1.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Item Code!");
                textBox1.Focus();
                return;
            }
            //*********** for int checking************

            if (!decimal.TryParse(textBox3.Text, out decimal Price)) // checking if textBox5 is int or not
            {
                MessageBox.Show("Warning: Price must be a number!!!");
                textBox3.Focus();
                return;
            }
            if (!decimal.TryParse(textBox6.Text, out decimal Quantity))
            {
                MessageBox.Show("Warning: Quanity must be a number!!!");
                textBox6.Focus();
                return;
            }
            DataRow Rowitem = tableitem.Rows[Index];

                    if (!decimal.TryParse(textBox4.Text, out decimal Disc))
                    {
                        MessageBox.Show("Warning: Discount must be a number!!!");
                        textBox4.Focus();
                        return;
                    }
                    decimal  Discount1 = Math.Round(decimal.Parse(textBox4.Text),2);
                    decimal Price1 = decimal.Parse(textBox3.Text);
                    decimal Quantity1 = decimal.Parse(textBox6.Text);
                    decimal TotalP = Price1 * Quantity1;
                    decimal withdiscount = Price1 - (Price1 * Discount1 / 100);
                    decimal discountedtotal = Quantity1 * (Price1 - withdiscount);
                     decimal finaldiscountotal = TotalP - discountedtotal;
                //    Rowitem["Id"] = textBox14.Text;
                    Rowitem["Item_code"] = textBox13.Text;
                    Rowitem["Item_Name"] = textBox1.Text;
                    Rowitem["Description"] = textBox2.Text;
                    Rowitem["Price"] = Price1;
                    Rowitem["Qty"] = Quantity1;
                    Rowitem["Discount"] = Discount1;
                    Rowitem["TotalPrice"] = finaldiscountotal;
                    dataGridView1.Refresh();
            MessageBox.Show(" UPDATED SUCCESSFULLY!", "UPDATE TABLE TRANSACTION");
            cleardata();
            UpdateGrossTota1l();
            textBox5.Text = UpdateGrossTotal + " Pesos".ToString();
            textBox1.Focus();
        }
        private void NEW_Click(object sender, EventArgs e)
        {
            tableitem.Rows.Clear();
            tableitem.AcceptChanges();
            textBox5.Clear();
            textBox7_Search.Clear();
            CostumerExchange = 0;
            CostumerMoney = 0;
            UpdateGrossTotal = 0;
            textBox7_Search.Focus();
        }
        private void DELETE_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you Sure to Delete the Selected Row?",
                "DELETE Button Clicked", MessageBoxButtons.YesNo);
            if (result == DialogResult.No)
            {
                textBox1.Focus();
                return;
            }
            if (dataGridView1.SelectedRows.Count >= 1)
            {
                DataRow Rowitem = tableitem.Rows[Index];
                Rowitem.Delete();
                tableitem.AcceptChanges();
                UpdateGrossTota1l();
                textBox5.Text = UpdateGrossTotal + " Pesos".ToString();
                dataGridView1.Refresh();
                cleardata();
                return;
            }
        }

        private void SalesModule_KeyDown(object sender, KeyEventArgs e)
        {
        
            if (e.Alt && e.KeyCode == Keys.S) // shortcut key for Add
            {
                textBox1.Focus();
                return;
            }
            if (e.Alt && e.KeyCode == Keys.D) // shortcut key for DELETE
            {
                DELETE.PerformClick();
                return;
            }
            if (e.Alt && e.KeyCode == Keys.N) // shortcut key for NEW
            {
                NEW.PerformClick();
                return;
            }
            if (e.Alt && e.KeyCode == Keys.C) // shortcut key for DELETE
            {
                Change.PerformClick();
                Change.Focus();
                return;
            }

            if (e.Shift && e.KeyCode == Keys.C) // shortcut key for DELETE
            {
                textBox9.Focus();
                return;
            }
            //*********for Buttons

            if (e.Alt && e.KeyCode == Keys.B) // for back
            {
                back.PerformClick();
                return;
            }
     
            if (e.Alt && e.KeyCode == Keys.P) // for Print
            {
                Print.PerformClick();
                return;
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // Item Name
            {
                textBox2.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Control && e.KeyCode == Keys.Z)
            {
                if (textBox1.CanUndo)
                {
                    textBox1.Undo();
                    textBox1.ClearUndo();
                }
                return;
            }
            if (e.Shift && e.KeyCode == Keys.Left) // Item Name
            {
                textBox4.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Alt && e.KeyCode == Keys.U) // shortcut key for Update
            {
                UPDATE.PerformClick();
                return;
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // Description
            {
                textBox3.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Control && e.KeyCode == Keys.Z)
            {
                if (textBox2.CanUndo)
                {
                    textBox2.Undo();
                    textBox2.ClearUndo();
                }
                return;
            }
            if (e.Shift && e.KeyCode == Keys.Left) 
            {
                textBox1.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Alt && e.KeyCode == Keys.U) // shortcut key for Update
            {
                UPDATE.PerformClick();
                return;
            }
        }
        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // Price
            {
                textBox6.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Control && e.KeyCode == Keys.Z)
            {
                if (textBox3.CanUndo)
                {
                    textBox3.Undo();
                    textBox3.ClearUndo();
                }
                return;
            }
            if (e.Shift && e.KeyCode == Keys.Left) // Item Name
            {
                textBox2.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Alt && e.KeyCode == Keys.U) // shortcut key for Update
            {
                UPDATE.PerformClick();
                return;
            }
        }

        private void textBox6_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)// quantity
            {
                textBox4.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Shift && e.Control && e.KeyCode == Keys.Z)
            {
                if (textBox6.CanUndo)
                {
                    textBox6.Undo();
                    textBox6.ClearUndo();
                }
                return;
            }
            if (e.Alt && e.KeyCode == Keys.A) // shortcut key for 
            {
                ADD.PerformClick();
                return;
            }
            if (e.KeyCode == Keys.Left) // Item Name
            {
                textBox3.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Alt && e.KeyCode == Keys.U) // shortcut key for Update
            {
                UPDATE.PerformClick();
                return;
            }
        }

   
        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // discount
            {
                textBox1.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Control && e.KeyCode == Keys.Z)
            {
                if (textBox4.CanUndo)
                {
                    textBox4.Undo();
                    textBox4.ClearUndo();
                }
                return;
            }
            if (e.Alt && e.KeyCode == Keys.A) // shortcut key for 
            {
                ADD.PerformClick();
                return;
            }
            if (e.Shift && e.KeyCode == Keys.Left) // Item Name
            {
                textBox6.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Alt && e.KeyCode == Keys.U) // shortcut key for Update
            {
                UPDATE.PerformClick();
                return;
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_Search_TextChanged(object sender, EventArgs e)
        {
            // for search code

            
        }

        private void SalesModule_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Visible = false;
            DashBoard n = new DashBoard();
            n.Show();
        }

     

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // discount
            {
                button5.Focus();
                e.SuppressKeyPress = true;
                return;
            }
        }

        private void textBox14_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // discount
            {
                textBox7_Search.Focus();
                e.SuppressKeyPress = true;
                return;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //Searchbutton
            
                if (string.IsNullOrWhiteSpace(textBox14.Text))
                {
                    MessageBox.Show("Warning: Please your Name!!!");
                    textBox14.Focus();
                    return;
                }
            

            string searchTerm = textBox7_Search.Text.ToLower();
            if (string.IsNullOrWhiteSpace(textBox7_Search.Text) && textBox7_Search.Focused)
            {
                cleardata();
                return;
            }
            MySqlConnection sqlConn = new MySqlConnection();
            sqlConn.ConnectionString =
                             "server=" + server + ";" +
                              "user=" + username + ";" +
                             "password=" + password + ";" +
                             "database=" + database + ";";

            string query = @"SELECT 
                        Item_Name,
                        Item_Code,
                        Item_Desc,
                       Disp_Price
                     FROM productstockfinal
                     WHERE Item_Name LIKE @search
                        OR Item_Code LIKE @search
                     LIMIT 1";

            using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    conn.Open();

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            textBox1.Text = dr["Item_Name"].ToString();
                            textBox13.Text = dr["Item_Code"].ToString();
                            textBox2.Text = dr["Item_Desc"].ToString();
                            textBox3.Text = dr["Disp_Price"].ToString();
                            textBox6.Focus();
                        }
                        else
                        {
                            MessageBox.Show("No Item Name or Item Code Found!");
                            textBox7_Search.Focus();
                        }
                    }
                }
            }
        }

        private void button5_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter) 
            //{
               
            //    e.SuppressKeyPress = true;
            //    return;
            //}
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }
    }
}