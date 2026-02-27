using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Demo2_Edit
{
    public partial class Page2 : Page
    {
        public Page2()
        {
            InitializeComponent();
            LoadTasks();
        }

        private void LoadTasks()
        {
            using (TaskManagementEntities db = new TaskManagementEntities())
            {
                Pending_DataGrid.ItemsSource =
                    db.Tasks
                    .Where(x => x.Status == "Pending" || x.Status == "InProgress")
                    .ToList();

                Completed_DataGrid.ItemsSource =
                    db.Tasks
                    .Where(x => x.Status == "Completed")
                    .ToList();
            }
        }

        private void Pending_DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTask = Pending_DataGrid.SelectedItem as Demo2_Edit.Task;

            if (selectedTask != null) 
            {
                Task_Input.Text = selectedTask.TaskID.ToString();
                Selected.Text = selectedTask.Status;
            }
        }

        private void Save_Button_Click(object sender, RoutedEventArgs e)
        {
            if (Task_Input.Text == "")
            {
                MessageBox.Show("Enter Task ID");
                return;
            }

            using (TaskManagementEntities db = new TaskManagementEntities())
            {
                int id = Convert.ToInt32(Task_Input.Text);

                var taskToUpdate = db.Tasks.Find(id);

                if (taskToUpdate != null)
                {
                    taskToUpdate.Status = Selected.Text;
                    db.SaveChanges();

                    MessageBox.Show("Status Updated Successfully");
                }
                else
                {
                    MessageBox.Show("Task Not Found");
                }
            }

            LoadTasks();
        }

        private void Selected_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           
        }
    }
}