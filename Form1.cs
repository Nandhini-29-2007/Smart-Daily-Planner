using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace SmartPlannerApp
{
    public class Form1 : Form
    {
        TextBox txtTask;
        ComboBox cmbPriority;
        DateTimePicker dtPicker;
        Button btnAdd, btnComplete, btnDelete;
        ListBox lstTasks;
        Label lblClock;

        Timer clockTimer;

        List<TaskItem> tasks = new List<TaskItem>();

        public Form1()
        {
            InitializeUI();
            StartClock();
        }

        private void InitializeUI()
        {
            this.Text = "Smart Daily Planner";
            this.Size = new Size(500, 500);
            this.BackColor = Color.FromArgb(30, 30, 30);

            // Title
            Label title = new Label();
            title.Text = "SMART PLANNER";
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            title.Location = new Point(130, 10);
            this.Controls.Add(title);

            // Clock
            lblClock = new Label();
            lblClock.ForeColor = Color.LightGreen;
            lblClock.Location = new Point(180, 40);
            this.Controls.Add(lblClock);

            // Task input
            txtTask = new TextBox();
            txtTask.Location = new Point(50, 80);
            txtTask.Width = 350;
            txtTask.BackColor = Color.Black;
            txtTask.ForeColor = Color.White;
            this.Controls.Add(txtTask);

            // Priority
            cmbPriority = new ComboBox();
            cmbPriority.Items.AddRange(new string[] { "High", "Medium", "Low" });
            cmbPriority.SelectedIndex = 0;
            cmbPriority.Location = new Point(50, 120);
            this.Controls.Add(cmbPriority);

            // DateTime
            dtPicker = new DateTimePicker();
            dtPicker.Location = new Point(200, 120);
            this.Controls.Add(dtPicker);

            // Add Button
            btnAdd = new Button();
            btnAdd.Text = "Add Task";
            btnAdd.BackColor = Color.DarkGreen;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(50, 160);
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            // Complete Button
            btnComplete = new Button();
            btnComplete.Text = "Mark Done";
            btnComplete.BackColor = Color.DarkBlue;
            btnComplete.ForeColor = Color.White;
            btnComplete.Location = new Point(150, 160);
            btnComplete.Click += BtnComplete_Click;
            this.Controls.Add(btnComplete);

            // Delete Button
            btnDelete = new Button();
            btnDelete.Text = "Delete";
            btnDelete.BackColor = Color.DarkRed;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(270, 160);
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            // ListBox
            lstTasks = new ListBox();
            lstTasks.Location = new Point(50, 200);
            lstTasks.Size = new Size(380, 200);
            lstTasks.BackColor = Color.Black;
            lstTasks.ForeColor = Color.White;
            this.Controls.Add(lstTasks);
        }

        private void StartClock()
        {
            clockTimer = new Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
            };
            clockTimer.Start();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTask.Text))
            {
                MessageBox.Show("Enter task!");
                return;
            }

            TaskItem t = new TaskItem()
            {
                Title = txtTask.Text,
                Priority = cmbPriority.SelectedItem.ToString(),
                Time = dtPicker.Value
            };

            tasks.Add(t);
            lstTasks.Items.Add(t);

            txtTask.Clear();
        }

        private void BtnComplete_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedIndex >= 0)
            {
                TaskItem t = tasks[lstTasks.SelectedIndex];
                t.IsCompleted = true;

                lstTasks.Items[lstTasks.SelectedIndex] = t + " ✔";
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedIndex >= 0)
            {
                tasks.RemoveAt(lstTasks.SelectedIndex);
                lstTasks.Items.RemoveAt(lstTasks.SelectedIndex);
            }
        }
    }
}