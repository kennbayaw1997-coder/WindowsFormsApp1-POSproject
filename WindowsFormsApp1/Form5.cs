using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Reflection;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;


namespace WindowsFormsApp1
{
    public partial class HistoryForm : Form
    {
        DataTable DtAftersales = new DataTable();
        MySqlConnection sqlConn = new MySqlConnection();
        //   MySqlCommand sqlCommand = new MySqlCommand();
        MySqlDataAdapter DA = new MySqlDataAdapter();


        DataSet Ds = new DataSet();
        string server = "localhost";
        string username = "root";
        string password = "@Holyholy/08";
        string database = "posproject";
        int Index;
        public HistoryForm()
        {
            InitializeComponent();


            this.KeyDown += HistoryForm_KeyDown;
        }
        private void AftersalesLoad()
        {
            sqlConn.ConnectionString = "server=" + server + ";"
              + "username=" + username + ";"
            + "password=" + password + ";"
          + "database=" + database + ";";
            using (MySqlConnection conn1 = new MySqlConnection(sqlConn.ConnectionString))
            {
                conn1.Open();
                string sqlquery = "Select * from posproject.SalesHistory1";
                MySqlDataAdapter da = new MySqlDataAdapter(sqlquery, conn1);
                da.Fill(DtAftersales);
                conn1.Close();
            }
            dataGridAfterSales.DataSource = DtAftersales;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //  DtAftersales = dtCopy;
        }
        private void cleardata()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox5.Clear();
            textBox3.Clear();
            textBox6.Clear();
            textBox4.Clear();
            //    textBox8.Text = row["Item_TotalPrice"].ToString();
            textBox9.Clear();
        }
        private void accessdata()
        {
            if (DtAftersales.Rows.Count <= 0)  // inform the user that table is empty
            {
                MessageBox.Show("Warning: No row in Table!!!");
                return;
            }
            DataRow row = DtAftersales.Rows[Index];

            // to access the database
            textBox1.Text = row["Id"].ToString();                // hidden ID
            textBox2.Text = row["Item_Name"].ToString();
            textBox13.Text = row["Item_code"].ToString();
            textBox5.Text = row["Item_Description"].ToString();
            textBox3.Text = row["Item_Price"].ToString();
            textBox6.Text = row["Item_Qty"].ToString();
            textBox4.Text = row["Item_Discount"].ToString();
            //    textBox8.Text = row["Item_TotalPrice"].ToString();
            textBox9.Text = row["Date_Saved"].ToString();

        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {

            DtAftersales.Columns.Add("Id", typeof(int));
            DtAftersales.Columns.Add("Item_code", typeof(string));
            DtAftersales.Columns.Add("Item_Name", typeof(string));
            DtAftersales.Columns.Add("Item_Description", typeof(string));
            DtAftersales.Columns.Add("Item_Price", typeof(double));
            DtAftersales.Columns.Add("Item_Qty", typeof(double));
            DtAftersales.Columns.Add("Item_Discount", typeof(double));
            DtAftersales.Columns.Add("Item_TotalPrice", typeof(double));
            DtAftersales.Columns.Add("Date_Saved", typeof(string));
            dataGridAfterSales.DataSource = DtAftersales;
            AftersalesLoad();
        }

        private void dataGridAfterSales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Index = e.RowIndex;
            accessdata();
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            DashBoard s = new DashBoard();
            s.Show();
        }

        private void Procduct_Click(object sender, EventArgs e)
        {
        }

        private void HistoryForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.U) // shortcut key for Update
            {
                UPDATE.PerformClick();
                return;
            }

            if (e.KeyCode == Keys.Enter) // shortcut key for ITEM NAME TEXTBOX
            {
                textBox2.Focus();
                return;
            }
            if (e.Alt && e.KeyCode == Keys.D) // shortcut key for DELETE
            {
                DELETE.PerformClick();
                return;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void UPDATE_Click(object sender, EventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("Are you Sure that all Details are Correct?", "UPDATE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    textBox6.Focus();
                    return;
                }
            }
            if (dataGridAfterSales.SelectedRows.Count == 0)
            {
                MessageBox.Show("Data table is Empty!!");
                return;
            }

            //  NullTextbox();
            double Price = Convert.ToDouble(textBox3.Text);
            double Qty = Convert.ToDouble(textBox6.Text);
            double Discount = Convert.ToDouble(textBox4.Text);
            double Fdiscount = Price - (Price * (Discount / 100));
            double withdistotal = Qty * (Price - Fdiscount);
            double totalprice = (Price * Qty) - withdistotal;
            //    textBox7.Text = withdistotal.ToString();

            //******** adding into database*****

            sqlConn.ConnectionString =
              "server=" + server + ";" +
              "user=" + username + ";" +
              "password=" + password + ";" +
              "database=" + database + ";";

            using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            {
                conn.Open();

                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlQuerry = @"UPDATE posproject.saleshistory1
                                    SET
                                    Item_Name = @Item_Name,
                                    Item_code = @Item_code,
                                    Item_Description = @Item_Description,
                                    Item_Price = @Item_Price,
                                    Item_Qty = @Item_Qty,
                                    Item_Discount = @Item_Discount,
                                    Item_TotalPrice = @Item_TotalPrice,
                                    Date_Saved = @Date_Saved
                                    WHERE Id = @Id";

                        // foreach (DataRow row in tableitem.Rows)
                        //  {
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Id", textBox1.Text);
                            cmd.Parameters.AddWithValue("@Item_code", textBox13.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Item_Description", textBox5.Text);
                            cmd.Parameters.AddWithValue("@Item_Price", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Qty", textBox6.Text);
                            cmd.Parameters.AddWithValue("@Item_Discount", textBox4.Text);
                            cmd.Parameters.AddWithValue("@Item_TotalPrice", totalprice);
                            cmd.Parameters.AddWithValue("@Date_Saved", textBox9.Text);
                            cmd.ExecuteNonQuery();

                        }
                        // }

                        trans.Commit();

                        MessageBox.Show("Updated successfully!");
                        cleardata();
                        DtAftersales.Rows.Clear();
                        AftersalesLoad();

                        textBox2.Focus();

                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                    conn.Close();
                }

            }
        }

        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            double Price = Convert.ToDouble(textBox3.Text);
            double Qty = Convert.ToDouble(textBox6.Text);
            double Discount = Convert.ToDouble(textBox4.Text);
            double Fdiscount = Price - (Price * (Discount / 100));
            double withdistotal = Qty * (Price - Fdiscount);
            double totalprice = (Price * Qty) - withdistotal;
            //  textBox7.Text = withdistotal.ToString();
        }

        private void DELETE_Click(object sender, EventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("Are you Sure to Delete the Selected Row?", "DELETE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    textBox6.Focus();
                    return;
                }
            }
            if (dataGridAfterSales.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Warning: No Selected row in Table!!!");
                return;
            }
            if (dataGridAfterSales.SelectedRows.Count >= 1)
            {

                //******** adding into database*****

                sqlConn.ConnectionString =
                  "server=" + server + ";" +
                  "user=" + username + ";" +
                  "password=" + password + ";" +
                  "database=" + database + ";";

                using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string sqlQuerry = @"
                                        DELETE FROM saleshistory1
                                        WHERE Id = @Id";

                            using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Id", textBox1.Text);
                                cmd.ExecuteNonQuery();
                            }

                            trans.Commit();

                            MessageBox.Show("Deleted  selected row successfully!");
                            cleardata();
                            DtAftersales.Rows.Clear();
                            AftersalesLoad();

                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            MessageBox.Show("Error: " + ex.Message);
                        }
                        conn.Close();
                    }
                }
            }
        }

        private void DELETETABLE_Click(object sender, EventArgs e)
        {
            //{
            //    DialogResult result = MessageBox.Show("Warning: CLicking Delete table will Clear the Table!!!", "DELETE Button Clicked", MessageBoxButtons.YesNo);
            //    if (result == DialogResult.No)
            //    {
            //        textBox6.Focus();
            //        return;
            //    }
            //}
            //if (dataGridAfterSales.Rows.Count <= 0)
            //{
            //    MessageBox.Show("Warning: No Data in DataTable!!!");
            //    return;
            //}
            //if (dataGridAfterSales.Rows.Count >= 1)
            //{

            //    //******** adding into database*****

            //    sqlConn.ConnectionString =
            //      "server=" + server + ";" +
            //      "user=" + username + ";" +
            //      "password=" + password + ";" +
            //      "database=" + database + ";";

            //    using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            //    {
            //        conn.Open();

            //        using (MySqlTransaction trans = conn.BeginTransaction())
            //        {
            //            try
            //            {
            //                string sqlQuerry = @"Truncate table posproject.saleshistory1 ";

            //                using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
            //                {
            //                    cmd.ExecuteNonQuery();
            //                }

            //                trans.Commit();

            //                MessageBox.Show("Deleted Table Successfully!");
            //                cleardata();
            //                DtAftersales.Rows.Clear();
            //                AftersalesLoad();

            //            }
            //            catch (Exception ex)
            //            {
            //                trans.Rollback();
            //                MessageBox.Show("Error: " + ex.Message);
            //            }
            //            conn.Close();
            //        }
            //    }
            //}
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void Search_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }
    }
}
