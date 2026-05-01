using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WindowsFormsApp1
{
    public partial class ITEMDETAILS : Form
    {
        DataTable Todaystock1 = new DataTable();
        MySqlConnection sqlConn = new MySqlConnection();
        //   MySqlCommand sqlCommand = new MySqlCommand();
        MySqlDataAdapter DA = new MySqlDataAdapter();
        string server = "localhost";
        string username = "root";
        string password = "@Holyholy/08";
        string database = "posproject";
        public ITEMDETAILS()
        {
            InitializeComponent();
        }
       private void TodaystockLoad()
        {
            sqlConn.ConnectionString = "server=" + server + ";"
             + "username=" + username + ";"
           + "password=" + password + ";"
         + "database=" + database + ";";
            using (MySqlConnection conn1 = new MySqlConnection(sqlConn.ConnectionString))
            {
                conn1.Open();
                string sqlquery = "SELECT * FROM posproject.itemdetails Order by Item_Details ASC";
                MySqlDataAdapter da = new MySqlDataAdapter(sqlquery, conn1);
             //   DataTable Todaystock1 = new DataTable();
                da.Fill(Todaystock1);
                dataGridTodayStack.DataSource = Todaystock1;
                conn1.Close();
            }
       
        }

        private void TodayStock_Load(object sender, EventArgs e)
        {
            Todaystock1.Columns.Add("Id", typeof(int));
            Todaystock1.Columns.Add("Item_Code", typeof(string));
            Todaystock1.Columns.Add("Item_Details", typeof(string));
            Todaystock1.Columns.Add("Date_Expired", typeof(string));
            dataGridTodayStack.DataSource = Todaystock1;
            TodaystockLoad();
        }

        private void UPDATE_Click(object sender, EventArgs e)
        {
            // Update the table
            {
                DialogResult result = MessageBox.Show("WARNING: YOU WILL GOING TO COPY THE COLUMN IN THE TABLE  MLP. "+"\n"
                    +"This is INTENDED to REPLACE all your Data in this table", "UPDATE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    textBox13.Focus();
                    return;
                }
            }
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

                        string sqlQuerry = @" Truncate table posproject.itemdetails ";


                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        string sqlQuerry2 = @"Insert INTO posproject.itemdetails (Item_Code,Item_Details,Date_Expired)
                            SELECT Item_Code, CONCAT(Item_Name, ' ',Item_Desc, ' ',Item_Category, ' ',Disp_Price,' ') AS Item_Details,Date_Expired 
                            FROM  posproject.productstockfinal ";
                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry2, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }


                        trans.Commit();
                        MessageBox.Show("Update Table Successfully!");
                        Todaystock1.Rows.Clear();
                        TodaystockLoad();

                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                  
                }

            }
        }
        private void PFTUPDATE_Click(object sender, EventArgs e)
        {
            //sqlConn.ConnectionString =
            //"server=" + server + ";" +
            //"user=" + username + ";" +
            //"password=" + password + ";" +
            //"database=" + database + ";";

            //using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            //{
            //    conn.Open();

            //    using (MySqlTransaction trans = conn.BeginTransaction())
            //    {
            //        try
            //        {

            //            //string sqltruncate = "TRUNCATE TABLE posproject.todayStock3 ";
            //            //using (MySqlCommand cmd = new MySqlCommand(sqltruncate, conn, trans))
            //            //{
            //            //    cmd.ExecuteNonQuery();
            //            //}
            //            // Product Quantity − Sold Quantity = Today Stock Quantity (Inventory Deduction with Daily Stock Synchronization)
            //            string sqlQuerry = @"INSERT INTO posproject.todayStock3(Item_Name, Quantity)
            //                                SELECT
            //                                p.Item_Name,
            //                                p.Quantity - IFNULL(SUM(s.Quantity), 0) AS RemainingQuantity
            //                                FROM posproject.productinstock1 p
            //                                LEFT JOIN posproject.saleshistory s
            //                                ON p.Item_Name = s.Item_Name
            //                                GROUP BY
            //                                p.Item_Name,
            //                                p.Quantity
            //                                ON DUPLICATE KEY UPDATE
            //                                Quantity = VALUES(Quantity)";


            //            using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
            //            {
            //                cmd.ExecuteNonQuery();
            //            }
            //            trans.Commit();

            //            MessageBox.Show("PFTUpdated successfully!");
            //            //  cleardata();
            //            Todaystock1.Rows.Clear();
            //            TodaystockLoad();
            //            //      textBox2.Focus();

            //        }
            //        catch (Exception ex)
            //        {
            //            trans.Rollback();
            //            MessageBox.Show("Error: " + ex.Message);
            //        }

            //    }
            //}
        }
        private void back_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            DashBoard s = new DashBoard();
            s.Show();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            // Search Item Masterproduct list
            sqlConn.ConnectionString =
              "server=" + server + ";" +
              "user=" + username + ";" +
              "password=" + password + ";" +
              "database=" + database + ";";
            string searchTerm = textBox7.Text.ToLower();

            string query = @"SELECT * FROM itemdetails
                WHERE LOWER(Item_Code) LIKE @search 
                 OR LOWER(Item_Details) LIKE @search 
                ORDER BY Item_Code";

            using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable Todaystock1 = new DataTable();
                        da.Fill(Todaystock1);

                        if (Todaystock1.Rows.Count > 0)
                        {
                            dataGridTodayStack.DataSource = Todaystock1;
                        }
                        else
                        {
                            MessageBox.Show("No item name or item code found!");
                        }
                    }
                }
            }
        }

        private void SavedtoHistory_Click(object sender, EventArgs e)
        {
            // save as csv
            sqlConn.ConnectionString =
                 "server=" + server + ";" +
                 "user=" + username + ";" +
                 "password=" + password + ";" +
                 "database=" + database + ";";
            try
            {
             //   DataTable tableitem = new DataTable();

                // 🔹 Load data from MySQL
                using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM posproject.itemdetails ";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(Todaystock1);
                    }
                }

                if (Todaystock1.Rows.Count == 0)
                {
                    MessageBox.Show("No data found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🔹 Save file dialog
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.Title = "Save CSV File";
                sfd.FileName = "itemdetails.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    // 🔹 Write column headers
                    for (int i = 0; i < Todaystock1.Columns.Count; i++)
                    {
                        sb.Append(EscapeCsv(Todaystock1.Columns[i].ColumnName));
                        if (i < Todaystock1.Columns.Count - 1) sb.Append(",");
                    }
                    sb.AppendLine();

                    // 🔹 Write rows
                    foreach (DataRow row in Todaystock1.Rows)
                    {
                        for (int i = 0; i < Todaystock1.Columns.Count; i++)
                        {
                            object value = row[i];

                            // Convert to string safely for any type
                            string text = value != null ? value.ToString() : string.Empty;

                            sb.Append(EscapeCsv(text));

                            if (i < Todaystock1.Columns.Count - 1)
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
