using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace todolibrary
{
    public partial class Form1 : Form
    {
        private taskmanager manager;
        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
            manager = new taskmanager();
            dateTimePicker1.Value = DateTime.Now;

            // ✅ Setup ComboBox
            comboBox1.Items.Clear();
            comboBox1.Items.Add("All Tasks");
            comboBox1.Items.Add("Pending");
            comboBox1.Items.Add("Completed");
            comboBox1.SelectedIndex = 0;

            RefreshList();
        }

        // ✅ Clear input fields
        private void ClearFields()
        {
            txt1.Clear();
            txt2.Clear();
            dateTimePicker1.Value = DateTime.Now;
            listBox1.ClearSelected();
            selectedId = -1;
        }

        // ✅ Refresh ListBox based on ComboBox filter
        private void RefreshList()
        {
            listBox1.Items.Clear();
            List<taskitems> allTasks = manager.getalltasks();
            string filter = comboBox1.SelectedItem?.ToString() ?? "All Tasks";

            for (int i = 0; i < allTasks.Count; i++)
            {
                bool add = false;

                if (filter == "All Tasks")
                    add = true;
                else if (filter == "Pending" && !allTasks[i].IsCompleted)
                    add = true;
                else if (filter == "Completed" && allTasks[i].IsCompleted)
                    add = true;

                if (add)
                    listBox1.Items.Add(allTasks[i].Id);
            }
        }

        // ✅ ADD TASK
        private void btnadd_Click(object sender, EventArgs e)
        {
            string title = txt1.Text.Trim();
            string desc = txt2.Text.Trim();
            DateTime dueDate = dateTimePicker1.Value;

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a title!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            manager.addtask(title, desc, dueDate);
            MessageBox.Show("Task added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            RefreshList();
        }

        // ✅ UPDATE TASK
        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Please select a task to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = txt1.Text.Trim();
            string desc = txt2.Text.Trim();
            DateTime dueDate = dateTimePicker1.Value;

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a title.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            manager.update(selectedId, title, desc, dueDate);
            MessageBox.Show("Task updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            RefreshList();
        }

        // ✅ DELETE TASK
        private void btndelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Please select a task to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this task?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                manager.delete(selectedId);
                MessageBox.Show("Task deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                RefreshList();
            }
        }

        // ✅ MARK AS COMPLETED
        private void btnmarkcomplete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Please select a task to mark as completed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            manager.markascompleted(selectedId);
            MessageBox.Show("Task marked as completed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            RefreshList();
        }

        // ✅ When selecting a task from ListBox
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;

            selectedId = Convert.ToInt32(listBox1.SelectedItem);
            List<taskitems> allTasks = manager.getalltasks();

            for (int i = 0; i < allTasks.Count; i++)
            {
                if (allTasks[i].Id == selectedId)
                {
                    txt1.Text = allTasks[i].Title;
                    txt2.Text = allTasks[i].Description;
                    dateTimePicker1.Value = allTasks[i].DueDate;
                    break;
                }
            }
        }

        // ✅ When ComboBox filter changes
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        // ✅ Show all tasks button
        private void btngetall_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0; // reset to All Tasks
            RefreshList();
        }
    }
}
