using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace WindowsFormsApp1
{
    public partial class Form9 : Form
    {
        DataTable Profittable = new DataTable();
        MySqlConnection sqlConn = new MySqlConnection();
        //   MySqlCommand sqlCommand = new MySqlCommand();
        MySqlDataAdapter DA = new MySqlDataAdapter();
        string server = "localhost";
        string username = "root";
        string password = "@Holyholy/08";
        string database = "posproject";

        DataTable totalprofit = new DataTable();
        decimal UpdateTotalprofit;
        decimal UpdToSolditem;
        public Form9()
        {
            InitializeComponent();
        }
        private void ProfittableLoad()
        {
            sqlConn.ConnectionString = "server=" + server + ";"
             + "username=" + username + ";"
           + "password=" + password + ";"
         + "database=" + database + ";";
            using (MySqlConnection conn1 = new MySqlConnection(sqlConn.ConnectionString))
            {
                conn1.Open();
                string sqlquery = "SELECT * FROM posproject.profittable ORDER BY Item_Details ASC ";
                MySqlDataAdapter da = new MySqlDataAdapter(sqlquery, conn1);
                //   DataTable Profittable = new DataTable();
                da.Fill(Profittable);
                dataGridProfittable.DataSource = Profittable;
                conn1.Close();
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
                string sqlquery = "SELECT * FROM posproject.totalprofittable1 ORDER BY Id Limit 1";
                MySqlDataAdapter da = new MySqlDataAdapter(sqlquery, conn2);
                //   DataTable Profittable = new DataTable();
                da.Fill(totalprofit);
                dataGridtotal1.DataSource = totalprofit;
                 conn2.Close();
            }

        }

        private void TotalProfit()
        {
            string date = dateTimePicker2.Value.ToString("MM/dd/yy ");
            string time = dateTimePicker2.Value.ToString("hh:mm tt");
            string Datetoday = date + time;

            decimal grandTotalProfit = Profittable.AsEnumerable()
            .Where(r => !r.IsNull("Profit_TotalItem"))
            .Sum(r => r.Field<decimal>("Profit_TotalItem"));

            decimal grandTotalSoldItems = Profittable.AsEnumerable()
                .Where(r => !r.IsNull("Sold_Items"))
                .Sum(r => r.Field<decimal>("Sold_Items"));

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

                        string sqlQuerry = @"Truncate table posproject.totalprofittable1";
                 
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                  
                        string sqlQuerry2 = @"INSERT INTO posproject.totalprofittable1
                                            (
                                                Grand_TotalProfit,
                                                GrandTotal_ItemsSold,
                                                Date_Today,
                                                Total_GTA
                                            )
                                            SELECT
                                                @Grand_TotalProfit,
                                                @GrandTotal_ItemsSold,
                                                @Date_Today,
                                                IFNULL(SUM(GrossTotal_Amount), 0)
                                            FROM posproject.paymenthistory";

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry2, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Grand_TotalProfit", grandTotalProfit);
                            cmd.Parameters.AddWithValue("@GrandTotal_ItemsSold", grandTotalSoldItems);
                            cmd.Parameters.AddWithValue("@Date_Today", Datetoday);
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
                conn.Close();
                }

        }

        private void SOLDITEM_Click(object sender, EventArgs e)
        {
            // Sold items Update
        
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
                    { // getting profit_TotalItem
                        string sqlQuerry9 = 
                        @" UPDATE posproject.profittable SET Profit_TotalItem = Sold_Items * Profit_PerItem";
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry9, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        // updating profit table history
                        string sqlQuerry2 = @"INSERT INTO posproject.Profittablehistory1 (Total_GTA,  Grand_TotalProfit, GrandTotal_ItemsSold,Date_Saved)
                                            SELECT Total_GTA,  Grand_TotalProfit, GrandTotal_ItemsSold,Date_Today
                                            FROM posproject.totalprofittable1";

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry2, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();

                        MessageBox.Show("Updated successfully!");
                        Profittable.Rows.Clear();
                        ProfittableLoad();
                        TotalProfit();
                        TotalLoad();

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
        private void Form9_Load(object sender, EventArgs e)
        {
            Profittable.Columns.Add("Id", typeof(int));
            Profittable.Columns.Add("Item_Code", typeof(string));
            Profittable.Columns.Add("Item_Details", typeof(string));
            Profittable.Columns.Add("Each_Price", typeof(decimal));
            Profittable.Columns.Add("Profit_PerItem", typeof(decimal));
            Profittable.Columns.Add("Sold_Items", typeof(decimal));
            Profittable.Columns.Add("Profit_TotalItem", typeof(decimal));
            Profittable.Columns.Add("Date_Expired", typeof(string));
            dataGridProfittable.DataSource = Profittable;
            ProfittableLoad();

            //**** datagridtotal
            totalprofit.Columns.Add("Id", typeof(int));
            totalprofit.Columns.Add("Total_GTA", typeof(decimal));
            totalprofit.Columns.Add("Grand_TotalProfit", typeof(decimal));
            totalprofit.Columns.Add("GrandTotal_ItemsSold", typeof(decimal));
            totalprofit.Columns.Add("Date_Today", typeof(string));
            dataGridtotal1.DefaultCellStyle.Font = new Font("Arial", 16);
            dataGridtotal1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridtotal1.DataSource = totalprofit;
            TotalProfit();
            TotalLoad();
    
        }

        private void UPDATE_Click(object sender, EventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("WARNING: YOU WILL GOING TO COPY THE COLUMN IN THE TABLE MLP. " + "\n"
                    + "This is INTENDED to REPLACE all your Data in this table", "UPDATE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    textBox13.Focus();
                    return;
                }
            }
            // update table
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
                        string sqlQuerry = @" Truncate table posproject.profittable ";
                                               

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        string sqlQuerry2 = @"Insert INTO posproject.profittable (Item_Code,Item_Details,Each_Price,Profit_PerItem,Date_Expired)
                            SELECT Item_Code, CONCAT(Item_Name, ' ',Item_Desc, ' ',Item_Category) AS Item_Details, Each_Price, Pft_PerItem, Date_Expired 
                            FROM  posproject.productstockfinal ";
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry2, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();

                        MessageBox.Show("Updated table successfully!");
                        Profittable.Rows.Clear();
                        ProfittableLoad();
                        TotalProfit();
                        TotalLoad();
                     
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }

                }

            }

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        { 

        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            DashBoard s = new DashBoard();
            s.Show();
        }
        private void TotalTable_Click(object sender, EventArgs e)
        {
            totalprofit.Rows.Clear();
            TotalLoad();
            TotalProfit();
        }
        private void SavedtoHistory_Click(object sender, EventArgs e)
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
                        string sqlQuerry2 = @"INSERT INTO posproject.Profittablehistory1 (Total_GTA,  Grand_TotalProfit, GrandTotal_ItemsSold,Date_Saved)
                                            SELECT Total_GTA,  Grand_TotalProfit, GrandTotal_ItemsSold,Date_Today
                                            FROM posproject.totalprofittable1";

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry2, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();
                        MessageBox.Show("Updated Table Successfully!");                   
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }

            }
        }

        private void Search_Click(object sender, EventArgs e)
        {
            // Search Item
            sqlConn.ConnectionString =
              "server=" + server + ";" +
              "user=" + username + ";" +
              "password=" + password + ";" +
              "database=" + database + ";";
            string searchTerm = textBox7.Text.ToLower();

            string query = @"SELECT * FROM profittable
                WHERE LOWER(Item_Code) LIKE @search 
                 OR LOWER(Item_Details) LIKE @search 
                ORDER BY Item_Details";

            using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable Profittable = new DataTable();
                        da.Fill(Profittable);

                        if (Profittable.Rows.Count > 0)
                        {
                            dataGridProfittable.DataSource = Profittable;
                        }
                        else
                        {
                            MessageBox.Show("No item name or item code found!");
                        }
                    }
                }
            }
        }
    }
}
