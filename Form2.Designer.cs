namespace Assignment4._2
{
    partial class Form2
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
            dataGridView1 = new DataGridView();
            studentIdTextBox = new TextBox();
            gpaTextBox = new TextBox();
            firstNameTextBox = new TextBox();
            addStudentButton = new Button();
            deleteStudentButton = new Button();
            studentIdTextLabel = new Label();
            gpaTextLabel = new Label();
            firstNameTextLabel = new Label();
            lastNameTextBox = new TextBox();
            lastNameTextLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(31, 54);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(746, 988);
            dataGridView1.TabIndex = 0;
            // 
            // studentIdTextBox
            // 
            studentIdTextBox.Location = new Point(783, 133);
            studentIdTextBox.Name = "studentIdTextBox";
            studentIdTextBox.Size = new Size(504, 39);
            studentIdTextBox.TabIndex = 1;
            // 
            // gpaTextBox
            // 
            gpaTextBox.Location = new Point(783, 292);
            gpaTextBox.Name = "gpaTextBox";
            gpaTextBox.Size = new Size(504, 39);
            gpaTextBox.TabIndex = 2;
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(783, 470);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(504, 39);
            firstNameTextBox.TabIndex = 3;
            // 
            // addStudentButton
            // 
            addStudentButton.Location = new Point(837, 716);
            addStudentButton.Name = "addStudentButton";
            addStudentButton.Size = new Size(150, 46);
            addStudentButton.TabIndex = 4;
            addStudentButton.Text = "Add";
            addStudentButton.UseVisualStyleBackColor = true;
            addStudentButton.Click += addStudentButton_Click;
            // 
            // deleteStudentButton
            // 
            deleteStudentButton.Location = new Point(1085, 716);
            deleteStudentButton.Name = "deleteStudentButton";
            deleteStudentButton.Size = new Size(150, 46);
            deleteStudentButton.TabIndex = 5;
            deleteStudentButton.Text = "Delete";
            deleteStudentButton.UseVisualStyleBackColor = true;
            deleteStudentButton.Click += deleteStudentButton_Click;
            // 
            // studentIdTextLabel
            // 
            studentIdTextLabel.AutoSize = true;
            studentIdTextLabel.Location = new Point(986, 98);
            studentIdTextLabel.Name = "studentIdTextLabel";
            studentIdTextLabel.Size = new Size(127, 32);
            studentIdTextLabel.TabIndex = 6;
            studentIdTextLabel.Text = "Student ID";
            // 
            // gpaTextLabel
            // 
            gpaTextLabel.AutoSize = true;
            gpaTextLabel.Location = new Point(1017, 257);
            gpaTextLabel.Name = "gpaTextLabel";
            gpaTextLabel.Size = new Size(56, 32);
            gpaTextLabel.TabIndex = 7;
            gpaTextLabel.Text = "GPA";
            // 
            // firstNameTextLabel
            // 
            firstNameTextLabel.AutoSize = true;
            firstNameTextLabel.Location = new Point(986, 435);
            firstNameTextLabel.Name = "firstNameTextLabel";
            firstNameTextLabel.Size = new Size(129, 32);
            firstNameTextLabel.TabIndex = 8;
            firstNameTextLabel.Text = "First Name";
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(783, 641);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(504, 39);
            lastNameTextBox.TabIndex = 9;
            // 
            // lastNameTextLabel
            // 
            lastNameTextLabel.AutoSize = true;
            lastNameTextLabel.Location = new Point(989, 606);
            lastNameTextLabel.Name = "lastNameTextLabel";
            lastNameTextLabel.Size = new Size(126, 32);
            lastNameTextLabel.TabIndex = 10;
            lastNameTextLabel.Text = "Last Name";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1313, 1231);
            Controls.Add(lastNameTextLabel);
            Controls.Add(lastNameTextBox);
            Controls.Add(firstNameTextLabel);
            Controls.Add(gpaTextLabel);
            Controls.Add(studentIdTextLabel);
            Controls.Add(deleteStudentButton);
            Controls.Add(addStudentButton);
            Controls.Add(firstNameTextBox);
            Controls.Add(gpaTextBox);
            Controls.Add(studentIdTextBox);
            Controls.Add(dataGridView1);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox studentIdTextBox;
        private TextBox gpaTextBox;
        private TextBox firstNameTextBox;
        private Button addStudentButton;
        private Button deleteStudentButton;
        private Label studentIdTextLabel;
        private Label gpaTextLabel;
        private Label firstNameTextLabel;
        private TextBox lastNameTextBox;
        private Label lastNameTextLabel;
    }
}