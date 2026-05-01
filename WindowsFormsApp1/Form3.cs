using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using PdfSharp.Pdf.Content.Objects;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;


namespace WindowsFormsApp1
{

    public partial class ProductsInStock : Form
    {
        MySqlConnection sqlConn = new MySqlConnection();
        MySqlCommand sqlCmd = new MySqlCommand();
      //  String sqlQuerry;
        MySqlDataAdapter DtA = new MySqlDataAdapter();


        DataSet Ds = new DataSet();
        String server = "localhost";
        String username = "root";
        String password = "@Holyholy/08";
        String database = "posproject";


        DataTable tableitem = new DataTable();
        DataTable totaltable = new DataTable();
        int index;

        public ProductsInStock()
        {
            InitializeComponent();
      
        }
        private void LoadPosDatatable()
        {
            try
            {
                sqlConn.ConnectionString = "server=" + server + ";"
                    + "username=" + username + ";"
                    + "password=" + password + ";"
                    + "database=" + database + ";";

                DataTable tableitem = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
                {
                    conn.Open();
                    string query = " SELECT * FROM posproject.productstockfinal ORDER BY Item_Name ASC";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    da.Fill(tableitem);
                    dataGridView1.DataSource = tableitem;
                    conn.Close();
                }
          
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void TotalLoad()
        {
            sqlConn.ConnectionString = "server=" + server + ";"
             + "username=" + username + ";"
           + "password=" + password + ";"
         + "database=" + database + ";";
            using (MySqlConnection conn2 = new MySqlConnection(sqlConn.ConnectionString))
            {
                conn2.Open();
                string sqlquery = "SELECT * FROM posproject.totalproductinstock ORDER BY Id Limit 1";
                MySqlDataAdapter da = new MySqlDataAdapter(sqlquery, conn2);
                da.Fill(totaltable);
          
            }
            dataGridTotal2.DataSource = totaltable;
        }
        private void NullTextbox()
        {

            //***** if textbox is null 
            if (textBox9.Text == string.Empty)
            {
                MessageBox.Show("Please Input the ID!");
                textBox9.Focus();
                return;
            }
            if (textBox3.Text == string.Empty)
            {
                MessageBox.Show("Please Input the ITEM NAME!");
                textBox3.Focus();
                return;
            }
            if (textBox17.Text == string.Empty)
            {
                MessageBox.Show("Please Input the  DESCRIPTION!");
                textBox17.Focus();
                return;
            }
            if (textBox3.Text == string.Empty)
            {
                MessageBox.Show("Please Input the CATEGORY!");
                textBox3.Focus();
                return;
            }
            if (textBox1.Text == string.Empty)
            {
                MessageBox.Show("Please Input the TOTAL ITEM!");
                textBox1.Focus();
                return;
            }
            if (textBox4.Text == string.Empty)
            {
                MessageBox.Show("Please Input the CAPITAL!");
                textBox4.Focus();
                return;
            }
        
            if (textBox6.Text == string.Empty)
            {
                MessageBox.Show("Please Input the DISPLAYED PRICE!");
                textBox6.Focus();
                return;
            }
            if (textBox8.Text == string.Empty)
            {
                MessageBox.Show("Please Input the DATE EXPIRED!");
                textBox8.Focus();
                return;
            }

        }
        private void TotalProfit1()
        {
            // total transaction from table to table
         //string   Date = dateTimePicker2.Value.ToString("dd/MM/yyyy");
         //  string Time = dateTimePicker2.Value.ToString(" hh:mm tt");
         //   string TimeToday = Date + Time;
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

                        string sqlQuerry = @"
                         Truncate table posproject.totalproductinstock";
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        string sqlQuerry2 = @"
                              INSERT INTO posproject.totalproductinstock
                             (Grand_TotalItem, Total_Capital, GrandTotal_ProfitTotalItem,Total_Stocks)
                             SELECT
                             SUM(Total_Item),
                             SUM(Capital),
                             SUM(Pft_TotalItem),
                             SUM(Stocks)
                             FROM posproject.productstockfinal";

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry2, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                            trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }

        }
        
      
       
        private void accessdata()
        {
            DataGridViewRow Row = dataGridView1.Rows[index];

            textBox9.Text = Row.Cells["Id"].Value.ToString();
            textBox13.Text = Row.Cells["Item_Code"].Value.ToString();
            textBox3.Text = Row.Cells["Item_Name"].Value.ToString();
            textBox17.Text = Row.Cells["Item_Desc"].Value.ToString();
            textBox2.Text = Row.Cells["Item_Category"].Value.ToString();
            textBox4.Text = Row.Cells["Capital"].Value.ToString();
            textBox1.Text = Row.Cells["Total_Item"].Value.ToString();
            textBox5.Text = Row.Cells["Each_Price"].Value.ToString();
            textBox6.Text =Row.Cells["Disp_Price"].Value.ToString();
            textBox7.Text = Row.Cells["Stocks"].Value.ToString();
            textBox8.Text = Row.Cells["Date_Expired"].Value.ToString();

        }
        private void cleardata()
        {
            textBox9.Clear();
            textBox3.Clear();
            textBox17.Clear();
            textBox2.Clear();
            textBox4.Clear();
            textBox1.Clear();
            textBox6.Clear();
            textBox8.Clear();
            textBox5.Clear();
            textBox13.Clear();
            textBox7.Clear();

        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Visible = false;     // this = is the current form
            Form2 s = new Form2();  //SignUp is the name of  my other form
            s.Visible = true;
        }

        private void BACK_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            DashBoard s = new DashBoard();
            s.Show();
        }

        private void NEW_Click(object sender, EventArgs e)
        {
            {
                MessageBox.Show("New Button clicked!");
            }
            cleardata();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
          
            tableitem.Columns.Add("Id", typeof(int));
            tableitem.Columns.Add("Item_Code", typeof(int));
            tableitem.Columns.Add("Item_Name", typeof(string));
            tableitem.Columns.Add("Item_Desc", typeof(string));
            tableitem.Columns.Add("Item_Category", typeof(string));
            tableitem.Columns.Add("Total_Item", typeof(double));
            tableitem.Columns.Add("Capital", typeof(double));
            tableitem.Columns.Add("Each_Price", typeof(double));
            tableitem.Columns.Add("Disp_Price", typeof(double));
            tableitem.Columns.Add("Pft_PerItem", typeof(double));
            tableitem.Columns.Add("Pft_TotalItem", typeof(double));
            tableitem.Columns.Add("Stock", typeof(int));
            tableitem.Columns.Add("Date_Expired", typeof(string));
            dataGridView1.DataSource = tableitem;
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 8);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9);
            LoadPosDatatable();


            //****************datagridview3***************

            totaltable.Columns.Add("Id", typeof(int));
            totaltable.Columns.Add("Grand_TotalItem", typeof(int));
            totaltable.Columns.Add("Total_Capital", typeof(decimal));
            totaltable.Columns.Add("GrandTotal_ProfitTotalItem", typeof(decimal));
            totaltable.Columns.Add("Total_Stocks", typeof(int));

            dataGridTotal2.DataSource = totaltable;
            dataGridTotal2.DefaultCellStyle.Font = new Font("Arial", 16);
            dataGridTotal2.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            TotalProfit1();
            TotalLoad();

            ADD.Text = "ADD (Alt+A)";
            ADD.Enabled = true;
            UPDATE.Text = "UPDATE (Alt+U)";
            UPDATE.Enabled = true;
            DELETE.Text = "DELETE (Alt+D)";
            DELETE.Enabled = true;
            NEW.Text = "NEW (Alt+N)";
            NEW.Enabled = true;

          
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            index = e.RowIndex;
            accessdata();

        }
        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void eachPrice()
        {
            double Capital = Convert.ToDouble(textBox4.Text);
            double totalitem = Convert.ToDouble(textBox1.Text);
            double eachprice = Capital / totalitem;
            textBox5.Text = eachprice.ToString();
        }
    
        private void ADD_Click(object sender, EventArgs e)
        {
            // add transaction
            {
                DialogResult result = MessageBox.Show("You are going to Add item in the table." + "\n" + "Are you Sure?"
                  , "UPDATE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    textBox6.Focus();
                    return;
                }
            }

            if (textBox7.Text == string.Empty)
            {
                MessageBox.Show("Please Input the Stocks Number!");
                textBox7.Focus();
                return;
            }
            if (textBox3.Text == string.Empty)
            {
                MessageBox.Show("Please Input the ITEM NAME!");
                textBox3.Focus();
                return;
            }
            if (textBox17.Text == string.Empty)
            {
                MessageBox.Show("Please Input the  DESCRIPTION!");
                textBox17.Focus();
                return;
            }
            if (textBox2.Text == string.Empty)
            {
                MessageBox.Show("Please Input the CATEGORY!");
                textBox2.Focus();
                return;
            }
            if (textBox1.Text == string.Empty)
            {
                MessageBox.Show("Please Input the TOTAL ITEM!");
                textBox1.Focus();
                return;
            }
            if (textBox4.Text == string.Empty)
            {
                MessageBox.Show("Please Input the CAPITAL!");
                textBox4.Focus();
                return;
            }

            if (textBox6.Text == string.Empty)
            {
                MessageBox.Show("Please Input the DISPLAYED PRICE!");
                textBox6.Focus();
                return;
            }
            if (textBox8.Text == string.Empty)
            {
                MessageBox.Show("Please Input the DATE EXPIRED!");
                textBox8.Focus();
                return;
            }

            DataRow Rowitem = tableitem.NewRow();
            //*********** for int checking************
            if (!decimal.TryParse(textBox1.Text, out decimal itetotal)) // checking if textBox5 is int or not
            {
                MessageBox.Show("Warning: total item must be a number!!!");
                textBox1.Focus();
                return;
            }
            if (!decimal.TryParse(textBox4.Text, out decimal capita))
            {
                MessageBox.Show("Warning: capital must be a number!!!");
                textBox4.Focus();
                return;
            }
            if (!decimal.TryParse(textBox6.Text, out decimal Dp))
            {
                MessageBox.Show("Warning: Displayed Price must be a number!!!");
                textBox6.Focus();
                return;
            }


            decimal Totalitem = decimal.Parse(textBox1.Text);
            decimal Capital = decimal.Parse(textBox4.Text);
            decimal DP = decimal.Parse(textBox6.Text);
            decimal Eachprice = Capital / Totalitem;
            decimal Profitperitem = DP - Eachprice;
            decimal Profittotalitem = Profitperitem * Totalitem;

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
                    { // adding item in MPL
                      string  sqlQuerry1 = @"
                    INSERT INTO posproject.productstockfinal
                    (Item_Code,Item_Name,Item_Desc,Item_Category,Total_Item, 
                    Capital, Each_Price,Disp_Price,Pft_PerItem,Pft_TotalItem,Stocks, Date_Expired)
                    VALUES
                    (@Item_Code,@Item_Name,@Item_Desc,@Item_Category,@Total_Item, 
                    @Capital, @Each_Price,@Disp_Price,@Pft_PerItem,@Pft_TotalItem,@Stocks, @Date_Expired)";

                    
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry1, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Desc", textBox17.Text);
                            cmd.Parameters.AddWithValue("@Item_Category", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Total_Item", textBox1.Text);
                            cmd.Parameters.AddWithValue("@Capital",textBox4.Text);
                            cmd.Parameters.AddWithValue("@Each_Price", Eachprice);
                            cmd.Parameters.AddWithValue("@Disp_Price", textBox6.Text);
                            cmd.Parameters.AddWithValue("@Pft_PerItem", Profitperitem);
                            cmd.Parameters.AddWithValue("@Pft_TotalItem", Profittotalitem);
                            cmd.Parameters.AddWithValue("@Stocks", textBox7.Text);
                            cmd.Parameters.AddWithValue("@Date_Expired", textBox8.Text);
                            cmd.ExecuteNonQuery();

                        }

                        // update the solditems
                        string sqlQuerry2 = @"
                    INSERT INTO posproject.solditems
                    (Item_Code,Item_Details,Total_Item,Date_Expired)
                    VALUES
                    (@Item_Code,CONCAT(@Item_Name,' ',@Item_Desc,' ',@Item_Category), @Stocks, @Date_Expired)";

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry2, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Desc", textBox17.Text);
                            cmd.Parameters.AddWithValue("@Item_Category", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Stocks", textBox7.Text);
                            cmd.Parameters.AddWithValue("@Date_Expired", textBox8.Text);
                            cmd.ExecuteNonQuery();

                        }

                        // update the profit table
                        string sqlQuerry3 = @"
                        INSERT INTO posproject.profittable
                        (Item_Code,Item_Details,Each_Price,Profit_PerItem,Date_Expired)
                        VALUES
                        (@Item_Code,CONCAT(@Item_Name,' ',@Item_Desc,' ',@Item_Category),@Each_Price,@Pft_PerItem , @Date_Expired)";

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry3, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Desc", textBox17.Text);
                            cmd.Parameters.AddWithValue("@Item_Category", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Each_Price", Eachprice);
                            cmd.Parameters.AddWithValue("@Pft_PerItem", Profitperitem);
                            cmd.Parameters.AddWithValue("@Date_Expired", textBox8.Text);
                            cmd.ExecuteNonQuery();

                        }
                        // update the item details
                        string sqlQuerry4 = @"
                        INSERT INTO posproject.itemdetails
                        (Item_Code,Item_Details,Date_Expired)
                        VALUES
                        (@Item_Code,CONCAT(@Item_Name,' ',@Item_Desc,' ',@Item_Category,' ',@Disp_Price,' Pesos') , @Date_Expired)";

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry4, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Desc", textBox17.Text);
                            cmd.Parameters.AddWithValue("@Item_Category", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Disp_Price", textBox6.Text);
                            cmd.Parameters.AddWithValue("@Date_Expired", textBox8.Text);
                            cmd.ExecuteNonQuery();

                        }
                        trans.Commit();
                  
                        MessageBox.Show("Sales Added successfully!");
                        cleardata();
                        tableitem.Rows.Clear();
                        LoadPosDatatable();
                        TotalProfit1();
                        TotalLoad();
                      //  UpdateotherTable();
                        textBox6.Focus();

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
        private void UPDATE_Click(object sender, EventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("You are going to Update the table." + "\n" +"Are you Sure?" 
                    , "UPDATE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    textBox6.Focus();
                    return;
                }
            }
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("No Selected Row in Table!!");
                return;
            }
            //if (tableitem.Rows.Count <= 0)  // inform the user that table is empty
            //{
            //    MessageBox.Show("Warning: No row in Table!!!");
            //    return;
            //}
            NullTextbox();
            decimal Totalitem = decimal.Parse(textBox1.Text);
            decimal Capital = decimal.Parse(textBox4.Text);
            decimal DP = decimal.Parse(textBox6.Text);
            decimal Eachprice = Capital / Totalitem;
            decimal Profitperitem = DP - Eachprice;
            decimal Profittotalitem = Profitperitem * Totalitem;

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
                    { // update the MPL table
                     string   sqlQuerry = @"UPDATE posproject.productstockfinal
                                    SET
                                    Item_Code = @Item_Code,
                                    Item_Name = @Item_Name,
                                    Item_Desc = @Item_Desc,
                                    Item_Category = @Item_Category,
                                    Total_Item = @Total_Item,
                                    Capital = @Capital,
                                    Each_Price = @Each_Price,
                                    Disp_Price = @Disp_Price,
                                    Pft_PerItem = @Pft_PerItem,
                                    Pft_TotalItem = @Pft_TotalItem,
                                    Pft_TotalItem = @Pft_TotalItem,
                                   Stocks = @Stocks
                                    WHERE Id = @Id";

                      
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Id", textBox9.Text);
                            cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Desc", textBox17.Text);
                            cmd.Parameters.AddWithValue("@Item_Category", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Total_Item", textBox1.Text);
                            cmd.Parameters.AddWithValue("@Capital", textBox4.Text);
                            cmd.Parameters.AddWithValue("@Each_Price", Eachprice);
                            cmd.Parameters.AddWithValue("@Disp_Price", textBox6.Text);
                            cmd.Parameters.AddWithValue("@Pft_PerItem", Profitperitem);
                            cmd.Parameters.AddWithValue("@Pft_TotalItem", Profittotalitem);
                            cmd.Parameters.AddWithValue("@Stocks", textBox7.Text);
                            cmd.Parameters.AddWithValue("@Date_Expired", textBox8.Text);
                            cmd.ExecuteNonQuery();
                        }
                        // Update Item Details
                        string sqltruncate = @"UPDATE posproject.itemdetails 
                                               SET Item_Details = CONCAT(
                                                     @Item_Name, ' ',
                                                     @Item_Desc, ' ',
                                                     @Item_Category, ' ', @Disp_Price, ' Pesos'
                                                ), 
                                                 Date_Expired = @Date_Expired WHERE  Item_Code = @Item_Code";
                                            
                                               
                        using (MySqlCommand cmd = new MySqlCommand(sqltruncate, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Desc", textBox17.Text);
                            cmd.Parameters.AddWithValue("@Item_Category", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Disp_Price", textBox6.Text);
                            cmd.Parameters.AddWithValue("@Date_Expired", textBox8.Text);
                            cmd.ExecuteNonQuery();
                        }
                        // Update table in Sold items
                        string sqlQuerry3 = @"UPDATE posproject.solditems
                                               SET Item_Details = CONCAT(
                                                     @Item_Name, ' ',
                                                     @Item_Desc, ' ',
                                                     @Item_Category, ' '),
                                                Total_Item = @Stocks,
                                                 Date_Expired = @Date_Expired WHERE  Item_Code = @Item_Code";
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry3, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Desc", textBox17.Text);
                            cmd.Parameters.AddWithValue("@Item_Category", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Stocks", textBox7.Text);
                            cmd.Parameters.AddWithValue("@Date_Expired", textBox8.Text);
                            cmd.ExecuteNonQuery();
                        }
                        //update the profit table
                        string sqlQuerry9 = @"UPDATE posproject.profittable 
                                               SET Item_Details = CONCAT(
                                                     @Item_Name, ' ',
                                                     @Item_Desc, ' ',
                                                     @Item_Category, ' '),
                                                Each_Price = @Each_Price,Profit_PerItem = @Pft_PerItem,
                                                 Date_Expired = @Date_Expired WHERE  Item_Code = @Item_Code";
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry9, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                            cmd.Parameters.AddWithValue("@Item_Name", textBox3.Text);
                            cmd.Parameters.AddWithValue("@Item_Desc", textBox17.Text);
                            cmd.Parameters.AddWithValue("@Item_Category", textBox2.Text);
                            cmd.Parameters.AddWithValue("@Each_Price", Eachprice);
                            cmd.Parameters.AddWithValue("@Pft_PerItem", Profitperitem);
                            cmd.Parameters.AddWithValue("@Date_Expired", textBox8.Text);
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();

                        MessageBox.Show("Update Selected Row successfully!");
                        cleardata();
                        tableitem.Rows.Clear();
                        LoadPosDatatable();
                        TotalProfit1();
                        TotalLoad();
                        textBox6.Focus();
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
        private void DELETE_Click(object sender, EventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("You are going to Delete the Selected Row." + "\n" +"Are you Sure?" , 
                    "DELETE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    textBox6.Focus();
                    return;
                }
            }
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Warning: No Data in DataTable!!!");
                return;
            }
            if (dataGridView1.SelectedRows.Count >= 1)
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
                                        DELETE FROM productstockfinal
                                        WHERE Id = @Id";

                            using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Id", textBox9.Text);
                                cmd.ExecuteNonQuery();
                            }
                            // Delete selected row in the table in item details
                            string sqltruncate = "DELETE FROM itemdetails WHERE Item_Code = @Item_Code";     
                            using (MySqlCommand cmd = new MySqlCommand(sqltruncate, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                                cmd.ExecuteNonQuery();
                            }
                            // Delete selected row in the table in solditems
                            string sqltruncate1 = "DELETE FROM solditems WHERE Item_Code = @Item_Code";    
                            using (MySqlCommand cmd = new MySqlCommand(sqltruncate1, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                                cmd.ExecuteNonQuery();
                            }
                            //Delete selected row in the table in profit table
                            string sqltruncate2 = "DELETE FROM profittable WHERE Item_Code = @Item_Code";    
                            using (MySqlCommand cmd = new MySqlCommand(sqltruncate2, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Item_Code", textBox13.Text);
                                cmd.ExecuteNonQuery();
                            }
                           
                            trans.Commit();

                            MessageBox.Show("Deleted Selected Row successfully!");
                            cleardata();
                            tableitem.Rows.Clear();
                            LoadPosDatatable();
                            textBox6.Focus();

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

        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.U) // shortcut key for Update
            {
                UPDATE.PerformClick();
                return;
            }
     
            if (e.KeyCode == Keys.Enter) // shortcut key for ITEM NAME TEXTBOX
            {
                textBox3.Focus();
                return;
            }
            if (e.Alt && e.KeyCode == Keys.D) // shortcut key for DELETE
            {
                DELETE.PerformClick();
                return;
            }
            if (e.Alt && e.KeyCode == Keys.A) // shortcut key for add
            {
                ADD.PerformClick();
                return;
            }
            if (e.Alt && e.KeyCode == Keys.N) // shortcut key for NEW
            {
                NEW.PerformClick();
                textBox13.Focus();
                return;

            }
        }
   
 
        private void textBox17_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)// DESCRIPTION
            {
                textBox2.Focus();
                e.SuppressKeyPress = true;
                return;
            }
          

            if (e.Control && e.KeyCode == Keys.Z)
            {

                if (textBox17.CanUndo)
                {
                    textBox17.Undo();
                    textBox17.ClearUndo();
                    return;
                }
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)// CATEGORY
            {
                textBox1.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Control && e.KeyCode == Keys.Z)
            {

                if (textBox2.CanUndo)
                {
                    textBox2.Undo();
                    textBox2.ClearUndo();
                    return;
                }
            }
        }

        private void textBox4_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // CAPITAL
            {
                   eachPrice();
                textBox6.Focus();
                e.SuppressKeyPress = true;
                return;
            }

            if (e.Control && e.KeyCode == Keys.Z)
            {

                if (textBox4.CanUndo)
                {
                    textBox4.Undo();
                    textBox4.ClearUndo();
                    return;
                }
            }
        }

        private void textBox3_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // ITEM NAME
            {
                textBox17.Focus();
                e.SuppressKeyPress = true;
                return;
            }

            if (e.Control && e.KeyCode == Keys.Z)
            {
                if (textBox3.CanUndo)
                {
                    textBox3.Undo();
                    textBox3.ClearUndo();
                    return;
                }
            }
        }

        private void textBox1_KeyDown_1(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)// TOTAL ITEM
            {
                textBox4.Focus();
                e.SuppressKeyPress = true;
                return;
            }

            if (e.Control && e.KeyCode == Keys.Z)
            {
                if (textBox1.CanUndo)
                {
                    textBox1.Undo();
                    textBox1.ClearUndo();
                    return;
                }
            }
        }

        private void textBox8_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)// DATE EXPIRED
            {
                textBox13.Focus();
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Alt && e.KeyCode == Keys.A)
            {
                ADD.PerformClick();
                return;
            }

            if (e.Control && e.KeyCode == Keys.Z)
            {

                if (textBox8.CanUndo)
                {
                    textBox8.Undo();
                    textBox8.ClearUndo();
                    return;
                }
            }
            if (e.Alt && e.KeyCode == Keys.U)
            {
                UPDATE.PerformClick();
                return;
            }
        }

        private void textBox6_KeyDown_1(object sender, KeyEventArgs e)
        {
          string  Date = dateTimePicker2.Value.ToString(" dd/MM/yyyy");
           string Time = dateTimePicker2.Value.ToString("hh:mm tt");
         //  string TimeToday = Time + Date;
           
            if (e.KeyCode == Keys.Enter)  // DISPLAY PRICE
            {
               // textBox8.Text = TimeToday;
                textBox7.Focus();
                e.SuppressKeyPress = true;
                return;
            }

            if (e.Control && e.KeyCode == Keys.Z)
            {

                if (textBox6.CanUndo)
                {
                    // Undo the last operation.
                    textBox6.Undo();
                    // Clear the undo buffer to prevent last action from being redone.
                    textBox6.ClearUndo();
                    return;
                }
                return;
            }
        }

        private void textBox13_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)// ItemCode
            {
                textBox17.Focus();
                e.SuppressKeyPress = true;
                return;
            }


            if (e.Control && e.KeyCode == Keys.Z)
            {

                if (textBox13.CanUndo)
                {
                    textBox13.Undo();
                    textBox13.ClearUndo();
                    return;
                }
            }
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {
            // Search Item Masterproduct list
            sqlConn.ConnectionString =
              "server=" + server + ";" +
              "user=" + username + ";" +
              "password=" + password + ";" +
              "database=" + database + ";";
            string searchTerm = textBox10.Text.ToLower();

            string query = @"SELECT * FROM productstockfinal
                WHERE LOWER(Item_Code) LIKE @search 
                 OR LOWER(Item_Name) LIKE @search 
                ORDER BY Item_Code";

            using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable tableitem = new DataTable();
                        da.Fill(tableitem);

                        if (tableitem.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = tableitem;
                        }
                        else
                        {
                            MessageBox.Show("No item name or item code found!");
                        }
                    }
                }
            }

        }

        private void AddServer_Click(object sender, EventArgs e)
        {
            cleardata();
        }

        private void REFRESHTABLE_Click(object sender, EventArgs e)
        {
            totaltable.Rows.Clear();
            TotalProfit1();
            TotalLoad();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)  // Stocks
            {
                // textBox8.Text = TimeToday;
                textBox8.Focus();
                e.SuppressKeyPress = true;
                return;
            }

            if (e.Control && e.KeyCode == Keys.Z)
            {

                if (textBox7.CanUndo)
                {
                    // Undo the last operation.
                    textBox7.Undo();
                    // Clear the undo buffer to prevent last action from being redone.
                    textBox7.ClearUndo();
                    return;
                }
                return;
            }
        }

        private void RefreStock_Click(object sender, EventArgs e)
        {
            //// Update the Stock

            //DialogResult result = MessageBox.Show("Warning: You are going to Insert Item_Left content from Sold Items in the Stocks!!!", "Update Stocks", MessageBoxButtons.YesNo);
            //if (result == DialogResult.No)
            //{
            //    RefreStock.Focus();
            //    return;
            //}
            //else if (result == DialogResult.Yes){
            //    sqlConn.ConnectionString =
            //       "server=" + server + ";" +
            //       "user=" + username + ";" +
            //       "password=" + password + ";" +
            //       "database=" + database + ";";

            //    using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            //    {
            //        conn.Open();

            //        using (MySqlTransaction trans = conn.BeginTransaction())
            //        {
            //            try
            //            {
            //                string sqlQuerry = @" UPDATE posproject.productstockfinal sp
            //                            JOIN posproject.solditems si
            //                             ON sp.Item_Code = si.Item_Code
            //                            SET sp.Stocks = si.Items_Left
            //                            WHERE sp.Stocks <> si.Items_Left";
            //                using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
            //                {
            //                    cmd.ExecuteNonQuery();
            //                }
            //                trans.Commit();
            //                MessageBox.Show("Update Stocks Successfully!");
            //                totaltable.Rows.Clear();
            //                LoadPosDatatable();
            //                TotalProfit1();
            //                TotalLoad();

            //            }
            //            catch (Exception ex)
            //            {
            //                trans.Rollback();
            //                MessageBox.Show("Error: " + ex.Message);
            //            }
            //        }
            //    }
          //  }
        }

        private void button2_Click(object sender, EventArgs e)
        { // saved file as CSV

            sqlConn.ConnectionString =
                  "server=" + server + ";" +
                  "user=" + username + ";" +
                  "password=" + password + ";" +
                  "database=" + database + ";";
            try
            {
                DataTable tableitem = new DataTable();

                // 🔹 Load data from MySQL
                using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM productstockfinal";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(tableitem);
                    }
                }

                if (tableitem.Rows.Count == 0)
                {
                    MessageBox.Show("No data found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🔹 Save file dialog
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.Title = "Save CSV File";
                sfd.FileName = "productstockfinal.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    // 🔹 Write column headers
                    for (int i = 0; i < tableitem.Columns.Count; i++)
                    {
                        sb.Append(EscapeCsv(tableitem.Columns[i].ColumnName));
                        if (i < tableitem.Columns.Count - 1) sb.Append(",");
                    }
                    sb.AppendLine();

                    // 🔹 Write rows
                    foreach (DataRow row in tableitem.Rows)
                    {
                        for (int i = 0; i < tableitem.Columns.Count; i++)
                        {
                            object value = row[i];

                            // Convert to string safely for any type
                            string text = value != null ? value.ToString() : string.Empty;

                            sb.Append(EscapeCsv(text));

                            if (i < tableitem.Columns.Count - 1)
                                sb.Append(",");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("CSV Export Successful!\nSaved to:\n" + sfd.FileName,
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔹 Escape CSV values (handle commas, quotes, newlines)
        private string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                value = value.Replace("\"", "\"\""); // escape quotes
                return "\"" + value + "\"";
            }

            return value;
        }
    }
}

    
    // ************************************************************ datagridview3**********************************************


