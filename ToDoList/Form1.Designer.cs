namespace ToDoList
{
    partial class lblTitle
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
            lblTask = new Label();
            txtTask = new TextBox();
            lblDate = new Label();
            dtpDueDate = new DateTimePicker();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvTasks = new DataGridView();
            colTask = new DataGridViewTextBoxColumn();
            colDueDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblTitleName = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            SuspendLayout();
            // 
            // lblTask
            // 
            lblTask.AutoSize = true;
            lblTask.Location = new Point(30, 51);
            lblTask.Name = "lblTask";
            lblTask.Size = new Size(93, 15);
            lblTask.TabIndex = 0;
            lblTask.Text = "Task Description";
            // 
            // txtTask
            // 
            txtTask.Location = new Point(30, 69);
            txtTask.Name = "txtTask";
            txtTask.Size = new Size(200, 23);
            txtTask.TabIndex = 1;
            txtTask.TextChanged += txtTask_TextChanged;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(30, 110);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(55, 15);
            lblDate.TabIndex = 2;
            lblDate.Text = "Due Date";
            // 
            // dtpDueDate
            // 
            dtpDueDate.Location = new Point(30, 128);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(200, 23);
            dtpDueDate.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 169);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status";
            lblStatus.Click += lblStatus_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" });
            cmbStatus.Location = new Point(30, 187);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(200, 23);
            cmbStatus.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(30, 227);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(111, 227);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(192, 227);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(273, 227);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 9;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvTasks
            // 
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.Columns.AddRange(new DataGridViewColumn[] { colTask, colDueDate, colStatus });
            dgvTasks.Location = new Point(30, 256);
            dgvTasks.MultiSelect = false;
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(743, 290);
            dgvTasks.TabIndex = 10;
            dgvTasks.CellContentClick += dgvTasks_CellContentClick;
            // 
            // colTask
            // 
            colTask.HeaderText = "Task Description";
            colTask.Name = "colTask";
            colTask.ReadOnly = true;
            // 
            // colDueDate
            // 
            colDueDate.HeaderText = "Due Date";
            colDueDate.Name = "colDueDate";
            colDueDate.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // lblTitleName
            // 
            lblTitleName.AutoSize = true;
            lblTitleName.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleName.Location = new Point(182, 0);
            lblTitleName.Name = "lblTitleName";
            lblTitleName.Size = new Size(372, 30);
            lblTitleName.TabIndex = 11;
            lblTitleName.Text = "TO-DO LIST MANAGEMENT SYSTEM";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(606, 227);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(167, 23);
            txtSearch.TabIndex = 12;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(525, 227);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 13;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblTitle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(808, 581);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblTitleName);
            Controls.Add(dgvTasks);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(dtpDueDate);
            Controls.Add(lblDate);
            Controls.Add(txtTask);
            Controls.Add(lblTask);
            Name = "lblTitle";
            Text = "To Do List";
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTask;
        private TextBox txtTask;
        private Label lblDate;
        private DateTimePicker dtpDueDate;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvTasks;
        private Label lblTitleName;
        private DataGridViewTextBoxColumn colTask;
        private DataGridViewTextBoxColumn colDueDate;
        private DataGridViewTextBoxColumn colStatus;
        private TextBox txtSearch;
        private Button btnSearch;
    }
}
