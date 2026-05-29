namespace population_data_base
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.populationDBDataSet = new population_data_base.PopulationDBDataSet();
            this.cityBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cityTableAdapter = new population_data_base.PopulationDBDataSetTableAdapters.CityTableAdapter();
            this.cityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.populationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Byname = new System.Windows.Forms.Button();
            this.Lowest = new System.Windows.Forms.Button();
            this.Highest = new System.Windows.Forms.Button();
            this.Highestpop = new System.Windows.Forms.Button();
            this.AvgPop = new System.Windows.Forms.Button();
            this.Totalpop = new System.Windows.Forms.Button();
            this.Lowestpop = new System.Windows.Forms.Button();
            this.reset = new System.Windows.Forms.Button();
            this.close = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.populationDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cityBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cityDataGridViewTextBoxColumn,
            this.populationDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.cityBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(336, 269);
            this.dataGridView1.TabIndex = 0;
            // 
            // populationDBDataSet
            // 
            this.populationDBDataSet.DataSetName = "PopulationDBDataSet";
            this.populationDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cityBindingSource
            // 
            this.cityBindingSource.DataMember = "City";
            this.cityBindingSource.DataSource = this.populationDBDataSet;
            // 
            // cityTableAdapter
            // 
            this.cityTableAdapter.ClearBeforeFill = true;
            // 
            // cityDataGridViewTextBoxColumn
            // 
            this.cityDataGridViewTextBoxColumn.DataPropertyName = "City";
            this.cityDataGridViewTextBoxColumn.HeaderText = "City";
            this.cityDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.cityDataGridViewTextBoxColumn.Name = "cityDataGridViewTextBoxColumn";
            this.cityDataGridViewTextBoxColumn.Width = 125;
            // 
            // populationDataGridViewTextBoxColumn
            // 
            this.populationDataGridViewTextBoxColumn.DataPropertyName = "Population";
            this.populationDataGridViewTextBoxColumn.HeaderText = "Population";
            this.populationDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.populationDataGridViewTextBoxColumn.Name = "populationDataGridViewTextBoxColumn";
            this.populationDataGridViewTextBoxColumn.Width = 125;
            // 
            // Byname
            // 
            this.Byname.Location = new System.Drawing.Point(23, 313);
            this.Byname.Name = "Byname";
            this.Byname.Size = new System.Drawing.Size(101, 46);
            this.Byname.TabIndex = 1;
            this.Byname.Text = "By NAMe";
            this.Byname.UseVisualStyleBackColor = true;
            this.Byname.Click += new System.EventHandler(this.Byname_Click);
            // 
            // Lowest
            // 
            this.Lowest.Location = new System.Drawing.Point(130, 313);
            this.Lowest.Name = "Lowest";
            this.Lowest.Size = new System.Drawing.Size(109, 46);
            this.Lowest.TabIndex = 2;
            this.Lowest.Text = "Lowest-Highest";
            this.Lowest.UseVisualStyleBackColor = true;
            this.Lowest.Click += new System.EventHandler(this.Lowest_Click);
            // 
            // Highest
            // 
            this.Highest.Location = new System.Drawing.Point(245, 313);
            this.Highest.Name = "Highest";
            this.Highest.Size = new System.Drawing.Size(110, 46);
            this.Highest.TabIndex = 3;
            this.Highest.Text = "HIghest-Lowest";
            this.Highest.UseVisualStyleBackColor = true;
            this.Highest.Click += new System.EventHandler(this.Highest_Click);
            // 
            // Highestpop
            // 
            this.Highestpop.Location = new System.Drawing.Point(245, 399);
            this.Highestpop.Name = "Highestpop";
            this.Highestpop.Size = new System.Drawing.Size(110, 46);
            this.Highestpop.TabIndex = 6;
            this.Highestpop.Text = "Highest Population";
            this.Highestpop.UseVisualStyleBackColor = true;
            this.Highestpop.Click += new System.EventHandler(this.Highestpop_Click);
            // 
            // AvgPop
            // 
            this.AvgPop.Location = new System.Drawing.Point(130, 399);
            this.AvgPop.Name = "AvgPop";
            this.AvgPop.Size = new System.Drawing.Size(109, 46);
            this.AvgPop.TabIndex = 5;
            this.AvgPop.Text = "Average population";
            this.AvgPop.UseVisualStyleBackColor = true;
            this.AvgPop.Click += new System.EventHandler(this.AvgPop_Click);
            // 
            // Totalpop
            // 
            this.Totalpop.Location = new System.Drawing.Point(23, 399);
            this.Totalpop.Name = "Totalpop";
            this.Totalpop.Size = new System.Drawing.Size(101, 46);
            this.Totalpop.TabIndex = 4;
            this.Totalpop.Text = "Total Population";
            this.Totalpop.UseVisualStyleBackColor = true;
            this.Totalpop.Click += new System.EventHandler(this.Totalpop_Click);
            // 
            // Lowestpop
            // 
            this.Lowestpop.Location = new System.Drawing.Point(129, 468);
            this.Lowestpop.Name = "Lowestpop";
            this.Lowestpop.Size = new System.Drawing.Size(110, 46);
            this.Lowestpop.TabIndex = 7;
            this.Lowestpop.Text = "Lowest Population";
            this.Lowestpop.UseVisualStyleBackColor = true;
            this.Lowestpop.Click += new System.EventHandler(this.Lowestpop_Click);
            // 
            // reset
            // 
            this.reset.Location = new System.Drawing.Point(227, 549);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(80, 33);
            this.reset.TabIndex = 8;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // close
            // 
            this.close.Location = new System.Drawing.Point(95, 549);
            this.close.Name = "close";
            this.close.Size = new System.Drawing.Size(79, 32);
            this.close.TabIndex = 9;
            this.close.Text = "Exit";
            this.close.UseVisualStyleBackColor = true;
            this.close.Click += new System.EventHandler(this.close_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(426, 594);
            this.Controls.Add(this.close);
            this.Controls.Add(this.reset);
            this.Controls.Add(this.Lowestpop);
            this.Controls.Add(this.Highestpop);
            this.Controls.Add(this.AvgPop);
            this.Controls.Add(this.Totalpop);
            this.Controls.Add(this.Highest);
            this.Controls.Add(this.Lowest);
            this.Controls.Add(this.Byname);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.populationDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cityBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private PopulationDBDataSet populationDBDataSet;
        private System.Windows.Forms.BindingSource cityBindingSource;
        private PopulationDBDataSetTableAdapters.CityTableAdapter cityTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn cityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn populationDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button Byname;
        private System.Windows.Forms.Button Lowest;
        private System.Windows.Forms.Button Highest;
        private System.Windows.Forms.Button Highestpop;
        private System.Windows.Forms.Button AvgPop;
        private System.Windows.Forms.Button Totalpop;
        private System.Windows.Forms.Button Lowestpop;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Button close;
    }
}

