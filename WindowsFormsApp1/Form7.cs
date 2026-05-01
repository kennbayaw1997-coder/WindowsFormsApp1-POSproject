using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using MySqlX.XDevAPI.Relational;
using Org.BouncyCastle.Utilities.Collections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WindowsFormsApp1
{
    public partial class Form7 : Form
    {
        DataTable Solditem = new DataTable();
        MySqlConnection sqlConn = new MySqlConnection();
        //   MySqlCommand sqlCommand = new MySqlCommand();
        MySqlDataAdapter DA = new MySqlDataAdapter();
        string server = "localhost";
        string username = "root";
        string password = "@Holyholy/08";
        string database = "posproject";
        public Form7()
        {
            InitializeComponent();
        }
        private void SoldItemsLoad()
        {
            sqlConn.ConnectionString = "server=" + server + ";"
             + "username=" + username + ";"
           + "password=" + password + ";"
         + "database=" + database + ";";
            using (MySqlConnection conn1 = new MySqlConnection(sqlConn.ConnectionString))
            {
                conn1.Open();
                string sqlquery = "SELECT * FROM posproject.solditems ORDER BY Item_Details ASC ";
                MySqlDataAdapter da = new MySqlDataAdapter(sqlquery, conn1);
                DataTable Solditem = new DataTable();
                da.Fill(Solditem);
                dataGridSoldItem.DataSource = Solditem;
                conn1.Close();
            }

        }
     
      

        private void UpdateTable_Click(object sender, EventArgs e)
        {

            //Update table

            {
                DialogResult result = MessageBox.Show("WARNING: YOU WILL GOING TO COPY THE COLUMN IN THE TABLE MLP. "+"\n"
                    +"This is INTENDED to REPLACE all your Data in this table", "UPDATE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    textBox13.Focus();
                    return;
                }
            }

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

                        string sqltruncate = "TRUNCATE TABLE posproject.solditems ";     // delete all the row in the table
                        using (MySqlCommand cmd = new MySqlCommand(sqltruncate, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        string sqlQuerry = @"INSERT INTO posproject.solditems
                                            (Item_Code, Item_Details, Total_Item, Date_Expired)
                                             SELECT Item_Code, CONCAT(
                                                     Item_Name, ' ',
                                                     Item_Desc, ' ',
                                                     Item_Category, ' '
                                                ) AS Item_Details
                                            , Stocks, Date_Expired
                                            FROM posproject.productstockfinal
                                            ORDER BY Item_Details ASC";


                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }


                        trans.Commit();

                        MessageBox.Show("Updated Table successfully!");
                        //   Stocktoday.Rows.Clear();
                        SoldItemsLoad();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }

                }

            }
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            Solditem.Columns.Add("Id", typeof(int));
            Solditem.Columns.Add("Item_Code", typeof(string));
            Solditem.Columns.Add("Item_Details", typeof(string));
            Solditem.Columns.Add("Total_Item", typeof(int));
            Solditem.Columns.Add("Sold_Items", typeof(int));
            Solditem.Columns.Add("Item_Left", typeof(int));
            Solditem.Columns.Add("Date_Expired", typeof(string));
            dataGridSoldItem.DataSource = Solditem;
            SoldItemsLoad();
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            DashBoard s = new DashBoard();
            s.Show();
        }
        private void updatestock()
        {
            // Update the Stock
           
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
                            string sqlQuerry = @" UPDATE posproject.productstockfinal sp
                                        JOIN posproject.solditems si
                                         ON sp.Item_Code = si.Item_Code
                                        SET sp.Stocks = si.Items_Left
                                        WHERE sp.Stocks <> si.Items_Left";
                            using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                            {
                                cmd.ExecuteNonQuery();
                            }
                            trans.Commit();

                            MessageBox.Show("Update Stocks Successfully!");
                            //totaltable.Rows.Clear();
                            //LoadPosDatatable();
                            //TotalProfit1();
                            //TotalLoad();

                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            
        }

        private void UPDATE_Click(object sender, EventArgs e)
        {
            // update for sold items

            {
                DialogResult result = MessageBox.Show("WARNING: 1. You are going to Update your stocks in MASTER PRODUCT LIST!" +
                    "\n" + "2. Your Saleshistory  table will be Empty!. Are You Sure???", "SOLD ITEMS UPDATE",MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    UPDATE.Focus();
                    return;
                }
            }
            string query = 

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
                        // total the item quantity in sales history then insert it into item_left in sold items 
                        string sqlQuerry = @" 
                                        UPDATE posproject.solditems s
                                         JOIN(
                                         SELECT
                                         Item_Code, 
                                          SUM(Item_Qty) AS Total_Qty
                                             FROM posproject.saleshistory1
                                             GROUP BY Item_Code
                                            ) sh
                                             ON s.Item_Code = sh.Item_Code
                                             SET s.Sold_Items = sh.Total_Qty ";
                                       
                                          
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        string sqlQuerry1 = @" UPDATE posproject.solditems SET Items_Left = Total_Item - Sold_Items";  // getting the stocks
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry1, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        // update Stock directly in MLP
                        string sqlQuerry4 = @" UPDATE posproject.productstockfinal sp  
                                        JOIN posproject.solditems si
                                         ON sp.Item_Code = si.Item_Code
                                        SET sp.Stocks = si.Items_Left
                                        WHERE sp.Stocks <> si.Items_Left";
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry4, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        string sqlQuerry3 = @"Truncate table posproject.saleshistory1 "; // empty the table in sales History

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry3, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        // update Sold_Items in profit table
                        string sqlQuerry9 = @" UPDATE posproject.profittable sp  
                                        JOIN posproject.solditems si
                                         ON sp.Item_Code = si.Item_Code
                                        SET sp.Sold_Items = si.Sold_Items
                                        WHERE sp.Sold_Items <> si.Sold_Items";
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry9, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();

                        MessageBox.Show("Updated the Item_Left and Stocks in MPL successfully!");
                        Solditem.Rows.Clear();
                        SoldItemsLoad();
                     //   updatestock();
                        textBox7.Focus();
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
            // Search Item
            sqlConn.ConnectionString =
              "server=" + server + ";" +
              "user=" + username + ";" +
              "password=" + password + ";" +
              "database=" + database + ";";
            string searchTerm = textBox7.Text.ToLower(); // get text from search bar

            string query = @"SELECT * FROM solditems
                WHERE LOWER(Item_Details) LIKE @search 
                 OR LOWER(Item_Code) LIKE @search 
                ORDER BY Item_Code";

            using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable Solditem = new DataTable();
                        da.Fill(Solditem);

                        if (Solditem.Rows.Count > 0)
                        {
                            dataGridSoldItem.DataSource = Solditem;
                        }
                        else
                        {
                            MessageBox.Show("No item name or item code found!");
                        }
                    }
                }
            }
        }

        private void Form7_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Visible = false;
            DashBoard n = new DashBoard();
            n.Show();
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

       
    }
}
