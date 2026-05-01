using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace WindowsFormsApp1
{
    public partial class PaymentHistory : Form
    {
        DataTable PaymentLoad = new DataTable();
        MySqlConnection sqlConn = new MySqlConnection();
        //   MySqlCommand sqlCommand = new MySqlCommand();
        MySqlDataAdapter DA = new MySqlDataAdapter();
        string server = "localhost";
        string username = "root";
        string password = "@Holyholy/08";
        string database = "posproject";
        public PaymentHistory()
        {
            InitializeComponent();
        }
        private void PaymentHisLoad()
        {

            sqlConn.ConnectionString = "server=" + server + ";"
             + "username=" + username + ";"
           + "password=" + password + ";"
         + "database=" + database + ";";
            using (MySqlConnection conn1 = new MySqlConnection(sqlConn.ConnectionString))
            {
                conn1.Open();
                string sqlquery = "SELECT * FROM posproject.paymenthistory";
                MySqlDataAdapter da = new MySqlDataAdapter(sqlquery, conn1);
              //  DataTable Solditem = new DataTable();
                da.Fill(PaymentLoad);
                dataGridPayHistory.DataSource = PaymentLoad;
            }
        }
        private void button13_Click(object sender, EventArgs e)
        { // totalGTA
            decimal TotalGTA = PaymentLoad.AsEnumerable()
      .Where(r => !r.IsNull("GrossTotal_Amount"))
      .Sum(r => r.Field<decimal>("GrossTotal_Amount"));
            textBox13.Text = TotalGTA.ToString() + " Pesos";

        }
        private void PaymentHistory_Load(object sender, EventArgs e)
        {
            PaymentLoad.Columns.Add("Id", typeof(int));
            PaymentLoad.Columns.Add("Reference_Number", typeof(string));
            PaymentLoad.Columns.Add("GrossTotal_Amount", typeof(decimal));
            PaymentLoad.Columns.Add("Costumer_Money", typeof(decimal));
            PaymentLoad.Columns.Add("Costumer_Exchange", typeof(decimal));
            PaymentLoad.Columns.Add("Payment_Method", typeof(string));
            PaymentLoad.Columns.Add("Gcash_Ref", typeof(string));
            PaymentLoad.Columns.Add("Cashier_Name", typeof(string));
            dataGridPayHistory.DataSource = PaymentLoad;
            PaymentHisLoad();
        }

        private void back_Click(object sender, EventArgs e)
        {
           
            this.Visible = false;
            DashBoard s = new DashBoard();
            s.Show();
        }

        private void DELETETABLE_Click(object sender, EventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("Warning: You are going to Empty this Table?" + "\n"+
                    "Are you Sure", "DELETE Button Clicked", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    DELETETABLE.Focus();
                    return;
                }
            }
            if (dataGridPayHistory.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Warning: No Data in DataTable!!!");
                return;
            }
            if (dataGridPayHistory.SelectedRows.Count >= 1)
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
                          string  sqlQuerry = @"TRUNCATE TABLE posproject.paymenthistory";

                            using (MySqlCommand cmd = new MySqlCommand(sqlQuerry, conn, trans))
                            {
                                cmd.ExecuteNonQuery();
                            }

                            trans.Commit();

                            MessageBox.Show("Empty Table Successfully!");
                            PaymentLoad.Rows.Clear();
                            PaymentHisLoad();
                            DELETETABLE.Focus();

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

        private void Search_Click(object sender, EventArgs e)
        {
            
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

            string query = @"SELECT * FROM paymenthistory
                WHERE LOWER(Reference_Number) LIKE @search 
                ORDER BY Reference_Number";

            using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable PaymentLoad = new DataTable();
                        da.Fill(PaymentLoad);

                        if (PaymentLoad.Rows.Count > 0)
                        {
                            dataGridPayHistory.DataSource = PaymentLoad;
                        }
                        else
                        {
                            MessageBox.Show("No Reference_Number found!");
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
                DataTable PaymentLoad = new DataTable();

                // 🔹 Load data from MySQL
                using (MySqlConnection conn = new MySqlConnection(sqlConn.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM paymenthistory";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(PaymentLoad);
                    }
                }

                if (PaymentLoad.Rows.Count == 0)
                {
                    MessageBox.Show("No data found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🔹 Save file dialog
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.Title = "Save CSV File";
                sfd.FileName = "paymenthistory.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    // 🔹 Write column headers
                    for (int i = 0; i < PaymentLoad.Columns.Count; i++)
                    {
                        sb.Append(EscapeCsv(PaymentLoad.Columns[i].ColumnName));
                        if (i < PaymentLoad.Columns.Count - 1) sb.Append(",");
                    }
                    sb.AppendLine();

                    // 🔹 Write rows
                    foreach (DataRow row in PaymentLoad.Rows)
                    {
                        for (int i = 0; i < PaymentLoad.Columns.Count; i++)
                        {
                            object value = row[i];

                            // Convert to string safely for any type
                            string text = value != null ? value.ToString() : string.Empty;

                            sb.Append(EscapeCsv(text));

                            if (i < PaymentLoad.Columns.Count - 1)
                                sb.Append(",");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("CSV Export Successful!\nSaved to:\n" + sfd.FileName,
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PaymentLoad.Rows.Clear();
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

        private void UPDATE_Click(object sender, EventArgs e)
        {

        }
    }
    
}
