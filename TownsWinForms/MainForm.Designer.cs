namespace TownsWinForms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            townBindingSource = new BindingSource(components);
            buttonStartAddTown = new Button();
            buttonStartEditTown = new Button();
            buttonStartDeleteTown = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)townBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, nameDataGridViewTextBoxColumn });
            dataGridView1.DataSource = townBindingSource;
            dataGridView1.Location = new Point(0, -2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(344, 450);
            dataGridView1.TabIndex = 0;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.ReadOnly = true;
            idDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.False;
            idDataGridViewTextBoxColumn.Width = 50;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            nameDataGridViewTextBoxColumn.HeaderText = "Име";
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            nameDataGridViewTextBoxColumn.Width = 250;
            // 
            // townBindingSource
            // 
            townBindingSource.DataSource = typeof(Data.Models.Town);
            // 
            // buttonStartAddTown
            // 
            buttonStartAddTown.Location = new Point(350, 332);
            buttonStartAddTown.Name = "buttonStartAddTown";
            buttonStartAddTown.Size = new Size(212, 31);
            buttonStartAddTown.TabIndex = 1;
            buttonStartAddTown.Text = "Добавяне на град";
            buttonStartAddTown.UseVisualStyleBackColor = true;
            buttonStartAddTown.Click += buttonStartAddTown_Click;
            // 
            // buttonStartEditTown
            // 
            buttonStartEditTown.Location = new Point(350, 369);
            buttonStartEditTown.Name = "buttonStartEditTown";
            buttonStartEditTown.Size = new Size(212, 31);
            buttonStartEditTown.TabIndex = 2;
            buttonStartEditTown.Text = "Редактиране на град";
            buttonStartEditTown.UseVisualStyleBackColor = true;
            buttonStartEditTown.Click += buttonStartEditTown_Click;
            // 
            // buttonStartDeleteTown
            // 
            buttonStartDeleteTown.Location = new Point(350, 406);
            buttonStartDeleteTown.Name = "buttonStartDeleteTown";
            buttonStartDeleteTown.Size = new Size(212, 31);
            buttonStartDeleteTown.TabIndex = 3;
            buttonStartDeleteTown.Text = "Изтриване на град";
            buttonStartDeleteTown.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(568, 450);
            Controls.Add(buttonStartDeleteTown);
            Controls.Add(buttonStartEditTown);
            Controls.Add(buttonStartAddTown);
            Controls.Add(dataGridView1);
            Name = "MainForm";
            Text = "Градове";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)townBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource townBindingSource;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private Button buttonStartAddTown;
        private Button buttonStartEditTown;
        private Button buttonStartDeleteTown;
    }
}
