using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class ProfitHistory : Form
    {
        DataTable Stocktoday = new DataTable();
        MySqlConnection sqlConn = new MySqlConnection();
        //   MySqlCommand sqlCommand = new MySqlCommand();
        MySqlDataAdapter DA = new MySqlDataAdapter();
        string server = "localhost";
        string username = "root";
        string password = "@Holyholy/08";
        string database = "posproject";

        int Index;
        public ProfitHistory()
        {
            InitializeComponent();
        }
        private void ProfittableHistoryLoad()
        {
            sqlConn.ConnectionString = "server=" + server + ";"
             + "username=" + username + ";"
           + "password=" + password + ";"
         + "database=" + database + ";";
            using (MySqlConnection conn1 = new MySqlConnection(sqlConn.ConnectionString))
            {
                conn1.Open();
                string sqlquery = "SELECT * FROM posproject.Profittablehistory1 ";
                MySqlDataAdapter da = new MySqlDataAdapter(sqlquery, conn1);
                da.Fill(Stocktoday);
                dataGridStocktoday.DataSource = Stocktoday;
            }
           
        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void Form8_Load(object sender, EventArgs e)
        {
            Stocktoday.Columns.Add("Id", typeof(int));
            Stocktoday.Columns.Add("Total_GTA", typeof(decimal));
            Stocktoday.Columns.Add("Grand_TotalProfit", typeof(decimal));
            Stocktoday.Columns.Add("GrandTotal_ItemsSold", typeof(decimal));
            Stocktoday.Columns.Add("Date_Saved", typeof(string));
            dataGridStocktoday.DataSource = Stocktoday;
            ProfittableHistoryLoad();
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            DashBoard s = new DashBoard();
            s.Show();
        }


        private void UPDATE_Click(object sender, EventArgs e)
        {
          
            //if (dataGridStocktoday.Rows.Count == 0)
            //{
            //    MessageBox.Show("Data table is Empty!!");
            //    return;
            //}

            ////  NullTextbox();

            ////******** adding into database*****

            //sqlConn.ConnectionString =
            //  "server=" + server + ";" +
            //  "user=" + username + ";" +
            //  "password=" + password + ";" +
            //  "database=" + database + ";";

            //using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            //{
            //    conn.Open();

            //    using (MySqlTransaction trans = conn.BeginTransaction())
            //    {
            //        try
            //        {
            //            string sqlQuerry = @"UPDATE posproject.stockproduct3 sp
            //                                JOIN posproject.solditems si
            //                                 ON sp.Item_Code = si.Item_Code
            //                                SET sp.Quantity = si.Items_Left";

            //            using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
            //            {
            //                cmd.ExecuteNonQuery();

            //            }

            //            trans.Commit();

            //            MessageBox.Show("Updated Stock successfully!");
            //            Stocktoday.Rows.Clear();
            //              StocktodayLoad();
                      

            //        }
            //        catch (Exception ex)
            //        {
            //            trans.Rollback();
            //            MessageBox.Show("Error: " + ex.Message);
            //        }
                   
            //    }

            //}
        }

        private void PFTUPDATE_Click(object sender, EventArgs e)
        {

        }

        private void Updatetable_Click(object sender, EventArgs e)
        {
            //{
            //    DialogResult result = MessageBox.Show("YOU ARE GOING TO UPDATE THE TABLE?", "UPDATE Button Clicked", MessageBoxButtons.YesNo);
            //    if (result == DialogResult.No)
            //    {
            //        Search.Focus();
            //        return;
            //    }
            //}
            //if (dataGridStocktoday.Rows.Count == 0)
            //{
            //    MessageBox.Show("Data table is Empty!!");
            //    return;
            //}

            ////******** adding into database*****

            //sqlConn.ConnectionString =
            //  "server=" + server + ";" +
            //  "user=" + username + ";" +
            //  "password=" + password + ";" +
            //  "database=" + database + ";";

            //using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            //{
            //    conn.Open();

            //    using (MySqlTransaction trans = conn.BeginTransaction())
            //    {
            //        try
            //        {

            //            string sqlQuerry2 = @"INSERT INTO posproject.Profittablehistory1 (Total_GTA,  Grand_TotalProfit, GrandTotal_ItemsSold,Date_Saved)
            //                                SELECT Total_GTA,  Grand_TotalProfit, GrandTotal_ItemsSold,Date_Today
            //                                FROM posproject.totalprofittable1";

            //            using (MySqlCommand cmd = new MySqlCommand(sqlQuerry2, conn, trans))
            //            {
            //                cmd.ExecuteNonQuery();
            //            }
            //            trans.Commit();

            //            MessageBox.Show("Updated Table Successfully!");
            //            Stocktoday.Rows.Clear();
            //            ProfittableHistoryLoad();
            //        }
            //        catch (Exception ex)
            //        {
            //            trans.Rollback();
            //            MessageBox.Show("Error: " + ex.Message);
            //        }
            //    }

            //}
        }

        private void Search_TextChanged(object sender, EventArgs e)
        {           //search code
                sqlConn.ConnectionString =
                  "server=" + server + ";" +
                  "user=" + username + ";" +
                  "password=" + password + ";" +
                  "database=" + database + ";";
                string searchTerm = Search.Text.ToLower(); // get text from search bar

                string query = @"SELECT * FROM Profittablehistory1 
                WHERE LOWER(Date_Saved) LIKE @search 
                ORDER BY Date_Saved";

                using (MySqlConnection conn = new MySqlConnection(
                        sqlConn.ConnectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable Stocktoday = new DataTable();
                    da.Fill(Stocktoday);

                    dataGridStocktoday.DataSource = Stocktoday; // show results in DataGridView
                }
            }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void CONVERTTOEXCEL_Click(object sender, EventArgs e)
        { // save as csv
            sqlConn.ConnectionString =
                 "server=" + server + ";" +
                 "user=" + username + ";" +
                 "password=" + password + ";" +
                 "database=" + database + ";";
            try
            {
                DataTable Stocktoday = new DataTable();

                // 🔹 Load data from MySQL
                using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM posproject.Profittablehistory1 ";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(Stocktoday);
                    }
                }

                if (Stocktoday.Rows.Count == 0)
                {
                    MessageBox.Show("No data found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🔹 Save file dialog
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.Title = "Save CSV File";
                sfd.FileName = "profithistory.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    // 🔹 Write column headers
                    for (int i = 0; i < Stocktoday.Columns.Count; i++)
                    {
                        sb.Append(EscapeCsv(Stocktoday.Columns[i].ColumnName));
                        if (i < Stocktoday.Columns.Count - 1) sb.Append(",");
                    }
                    sb.AppendLine();

                    // 🔹 Write rows
                    foreach (DataRow row in Stocktoday.Rows)
                    {
                        for (int i = 0; i < Stocktoday.Columns.Count; i++)
                        {
                            object value = row[i];

                            // Convert to string safely for any type
                            string text = value != null ? value.ToString() : string.Empty;

                            sb.Append(EscapeCsv(text));

                            if (i < Stocktoday.Columns.Count - 1)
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

        private void button1_Click(object sender, EventArgs e)
        {
            decimal grandTotalProfit = Stocktoday.AsEnumerable()
            .Where(r => !r.IsNull("Grand_TotalProfit"))
            .Sum(r => r.Field<decimal>("Grand_TotalProfit"));
            textBox1.Text = grandTotalProfit.ToString() + "Pesos";
        }

        private void DELETETABLE_Click(object sender, EventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("YOU ARE GOING TO EMPTY THIS TABLE?", "UPDATE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    DELETETABLE.Focus();
                    return;
                }
            }
            if (dataGridStocktoday.Rows.Count == 0)
            {
                MessageBox.Show("Data table is Empty!!");
                return;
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

                        string sqlQuerry2 = @"Truncate table posproject.profittablehistory1";

                        using (MySqlCommand cmd = new MySqlCommand(sqlQuerry2, conn, trans))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();

                        MessageBox.Show("Empty Table Successfully!");
                        Stocktoday.Rows.Clear();
                        ProfittableHistoryLoad();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }

            }
        }
    }
}
