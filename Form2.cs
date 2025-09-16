using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment4._2
{
    public partial class Form2 : Form
    {
        SortedList<string, Student> studentList;
        public Form2()
        {
            InitializeComponent();
            studentList = GetStudentList();
            dataGridView1.DataSource = studentList.Values.ToList();
        }
        public static SortedList<string, Student> GetStudentList()
        {
            SortedList<string, Student> stuList = new SortedList<string, Student>
            {
                { "Doe", new Student(1, 3.7, "John", "Doe") },
                { "Smith", new Student(2, 3.89,"Jane", "Smith") },
                { "Johnson", new Student(3, 2.99, "Alice", "Johnson") },
                { "Brown", new Student(4, 3.28, "Bob", "Brown") }
            };

            return stuList;
        }

        private void addStudentButton_Click(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(studentIdTextBox.Text) ||
                string.IsNullOrWhiteSpace(gpaTextBox.Text) ||
                string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            // Check if student ID and GPA text box's are valid
            else if (!int.TryParse(studentIdTextBox.Text, out _) ||
                     !double.TryParse(gpaTextBox.Text, out _) ||
                     Convert.ToDouble(gpaTextBox.Text) < 0 ||
                     Convert.ToDouble(gpaTextBox.Text) > 4.0)
            {
                MessageBox.Show("Student ID or GPA is invalid!");
                return;
            }

            string keyString = $"{lastNameTextBox.Text}";
            int studentId = Convert.ToInt32(studentIdTextBox.Text);
            double gpa = Convert.ToDouble(gpaTextBox.Text);
            string firstName = firstNameTextBox.Text;
            string lastName = lastNameTextBox.Text;
            studentList.Add(keyString, new Student(studentId, gpa, firstName, lastName));
            MessageBox.Show("New student added successfully!");
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = studentList.Values.ToList();
        }

        private void deleteStudentButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected item from the underlying list
                var selectedEntry = (Student)dataGridView1.SelectedRows[0].DataBoundItem;
                string selectedEntryKey = $"{selectedEntry.StudentLastName}";
                // Remove the item from the List
                // Assuming your List is named 'studentList'
                studentList.Remove(selectedEntryKey);
                MessageBox.Show("Student deleted successfully!");
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = studentList.Values.ToList();
            }
            else
            {
                // Display error message to select a row
                MessageBox.Show("Please select a row to delete.");
                return;
            }
        }
    }
}
