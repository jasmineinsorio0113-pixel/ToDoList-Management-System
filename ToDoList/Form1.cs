namespace ToDoList
{
    using System;
    using System.Collections.Generic;
    using System.Windows.Forms;
    public partial class lblTitle : Form
    {
        List<string> tasks = new List<string>();
        public lblTitle()
        {
            InitializeComponent();
        }

        private void txtTask_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a task to update.");
                return;
            }

            if (txtTask.Text == "")
            {
                MessageBox.Show("Please enter a task description.");
                return;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a status.");
                return;
            }

            DataGridViewRow row = dgvTasks.SelectedRows[0];

            row.Cells[0].Value = txtTask.Text;
            row.Cells[1].Value = dtpDueDate.Value.ToShortDateString();
            row.Cells[2].Value = cmbStatus.Text;

            MessageBox.Show("Task updated successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a task to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this task?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                dgvTasks.Rows.RemoveAt(
                    dgvTasks.SelectedRows[0].Index
                );

                MessageBox.Show("Task deleted successfully!");
            }
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string task = txtTask.Text;

            if (task == "")
            {
                MessageBox.Show("Please enter a task.");
                return;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a status.");
                return;
            }

            string dueDate = dtpDueDate.Value.ToShortDateString();
            string status = cmbStatus.Text;

            dgvTasks.Rows.Add(task, dueDate, status);

            txtTask.Clear();
            cmbStatus.SelectedIndex = -1;

            MessageBox.Show("Task added successfully!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTask.Text = "";

            dtpDueDate.Value = DateTime.Today;

            cmbStatus.SelectedIndex = -1;

            dgvTasks.ClearSelection();

            MessageBox.Show("Input fields cleared!");
        }

        private void dgvTasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTasks.Rows[e.RowIndex];

                txtTask.Text = row.Cells[0].Value?.ToString();

                dtpDueDate.Value = Convert.ToDateTime(row.Cells[1].Value);

                cmbStatus.Text = row.Cells[2].Value?.ToString();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvTasks.Rows)
            {
                if (row.IsNewRow) continue;

                string task = row.Cells[0].Value?.ToString().ToLower() ?? "";

                row.Visible = task.Contains(keyword);
            }
        }
    }
}