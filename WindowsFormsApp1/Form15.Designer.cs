namespace WindowsFormsApp1
{
    partial class PaymentHistory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel2 = new System.Windows.Forms.Panel();
            this.button13 = new System.Windows.Forms.Button();
            this.label16 = new System.Windows.Forms.Label();
            this.textBox13 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.Search = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridPayHistory = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.DELETETABLE = new System.Windows.Forms.Button();
            this.SavedtoHistory = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPayHistory)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(this.button13);
            this.panel2.Controls.Add(this.label16);
            this.panel2.Controls.Add(this.textBox13);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.Search);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.textBox7);
            this.panel2.Controls.Add(this.dateTimePicker2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(1, 1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1353, 94);
            this.panel2.TabIndex = 37;
            // 
            // button13
            // 
            this.button13.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button13.Location = new System.Drawing.Point(945, 7);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(157, 34);
            this.button13.TabIndex = 39;
            this.button13.Text = "Total of GTA =";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.button13_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(593, 63);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(131, 20);
            this.label16.TabIndex = 36;
            this.label16.Text = "0993-511-3355";
            // 
            // textBox13
            // 
            this.textBox13.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox13.Location = new System.Drawing.Point(1108, 9);
            this.textBox13.Name = "textBox13";
            this.textBox13.Size = new System.Drawing.Size(216, 32);
            this.textBox13.TabIndex = 38;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(604, 35);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(235, 20);
            this.label15.TabIndex = 35;
            this.label15.Text = "kennbayaw1997@gmail.com";
            // 
            // Search
            // 
            this.Search.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search.Location = new System.Drawing.Point(945, 52);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(107, 34);
            this.Search.TabIndex = 37;
            this.Search.Text = "SEARCH";
            this.Search.UseVisualStyleBackColor = true;
            this.Search.Click += new System.EventHandler(this.Search_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(526, 63);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(52, 20);
            this.label14.TabIndex = 34;
            this.label14.Text = "CP #:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(526, 35);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(68, 20);
            this.label13.TabIndex = 33;
            this.label13.Text = "EMAIL:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(11, 52);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(287, 25);
            this.label12.TabIndex = 14;
            this.label12.Text = "Software  Developmet Inc.";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(526, 8);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(61, 20);
            this.label9.TabIndex = 31;
            this.label9.Text = "DATE:";
            // 
            // textBox7
            // 
            this.textBox7.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox7.Location = new System.Drawing.Point(1058, 53);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(266, 32);
            this.textBox7.TabIndex = 22;
            this.textBox7.TextChanged += new System.EventHandler(this.textBox7_TextChanged);
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker2.Location = new System.Drawing.Point(593, 6);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(269, 26);
            this.dateTimePicker2.TabIndex = 32;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Black", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(11, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(259, 41);
            this.label1.TabIndex = 10;
            this.label1.Text = "GIF SOLUTION.";
            // 
            // dataGridPayHistory
            // 
            this.dataGridPayHistory.AllowUserToAddRows = false;
            this.dataGridPayHistory.AllowUserToDeleteRows = false;
            this.dataGridPayHistory.AllowUserToResizeColumns = false;
            this.dataGridPayHistory.AllowUserToResizeRows = false;
            this.dataGridPayHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridPayHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridPayHistory.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridPayHistory.Location = new System.Drawing.Point(-1, 98);
            this.dataGridPayHistory.Name = "dataGridPayHistory";
            this.dataGridPayHistory.ReadOnly = true;
            this.dataGridPayHistory.Size = new System.Drawing.Size(1353, 533);
            this.dataGridPayHistory.TabIndex = 38;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DimGray;
            this.panel3.Controls.Add(this.DELETETABLE);
            this.panel3.Controls.Add(this.SavedtoHistory);
            this.panel3.Controls.Add(this.back);
            this.panel3.Location = new System.Drawing.Point(1, 628);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1355, 60);
            this.panel3.TabIndex = 39;
            // 
            // DELETETABLE
            // 
            this.DELETETABLE.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DELETETABLE.Location = new System.Drawing.Point(984, 9);
            this.DELETETABLE.Name = "DELETETABLE";
            this.DELETETABLE.Size = new System.Drawing.Size(199, 40);
            this.DELETETABLE.TabIndex = 25;
            this.DELETETABLE.Text = "DELETE ALL TABLE";
            this.DELETETABLE.UseVisualStyleBackColor = true;
            this.DELETETABLE.Click += new System.EventHandler(this.DELETETABLE_Click);
            // 
            // SavedtoHistory
            // 
            this.SavedtoHistory.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SavedtoHistory.Location = new System.Drawing.Point(1201, 8);
            this.SavedtoHistory.Name = "SavedtoHistory";
            this.SavedtoHistory.Size = new System.Drawing.Size(139, 42);
            this.SavedtoHistory.TabIndex = 44;
            this.SavedtoHistory.Text = "Saved File";
            this.SavedtoHistory.UseVisualStyleBackColor = true;
            this.SavedtoHistory.Click += new System.EventHandler(this.SavedtoHistory_Click);
            // 
            // back
            // 
            this.back.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back.ForeColor = System.Drawing.Color.Black;
            this.back.Location = new System.Drawing.Point(13, 10);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(146, 40);
            this.back.TabIndex = 30;
            this.back.Text = "BACK";
            this.back.UseVisualStyleBackColor = true;
            this.back.Click += new System.EventHandler(this.back_Click);
            // 
            // PaymentHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1350, 691);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.dataGridPayHistory);
            this.Controls.Add(this.panel2);
            this.DoubleBuffered = true;
            this.Name = "PaymentHistory";
            this.Text = "Payment Transaction History";
            this.Load += new System.EventHandler(this.PaymentHistory_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPayHistory)).EndInit();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox textBox13;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button Search;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridPayHistory;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button DELETETABLE;
        private System.Windows.Forms.Button SavedtoHistory;
        private System.Windows.Forms.Button back;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}