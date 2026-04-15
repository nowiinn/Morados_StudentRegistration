namespace Studentregistration
{
    partial class StudentRegistration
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
            txtFirstName = new Label();
            txtLastName = new Label();
            txtMiddle = new Label();
            cmbBirthdate = new Label();
            cmbGender = new Label();
            txtAddress = new Label();
            cmbCourse = new Label();
            cmbYear = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            textBox5 = new TextBox();
            btnSave = new Button();
            dateTimePicker1 = new DateTimePicker();
            txtStudentID = new Label();
            FirstName = new Label();
            LastName = new Label();
            middle = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label2 = new Label();
            btnBrowse = new Button();
            label1 = new Label();
            label3 = new Label();
            picStudentImage = new PictureBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)picStudentImage).BeginInit();
            SuspendLayout();
            // 
            // txtFirstName
            // 
            txtFirstName.AutoSize = true;
            txtFirstName.BackColor = Color.Transparent;
            txtFirstName.Font = new Font("Segoe UI", 9.75F);
            txtFirstName.Location = new Point(44, 75);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(0, 17);
            txtFirstName.TabIndex = 1;
            txtFirstName.Click += txtFirstName_Click;
            // 
            // txtLastName
            // 
            txtLastName.AutoSize = true;
            txtLastName.BackColor = Color.Transparent;
            txtLastName.Font = new Font("Segoe UI", 9.75F);
            txtLastName.Location = new Point(59, 109);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(0, 17);
            txtLastName.TabIndex = 2;
            txtLastName.Click += label3_Click;
            // 
            // txtMiddle
            // 
            txtMiddle.AutoSize = true;
            txtMiddle.BackColor = Color.Transparent;
            txtMiddle.Font = new Font("Segoe UI", 9.75F);
            txtMiddle.Location = new Point(71, 146);
            txtMiddle.Name = "txtMiddle";
            txtMiddle.Size = new Size(0, 17);
            txtMiddle.TabIndex = 3;
            // 
            // cmbBirthdate
            // 
            cmbBirthdate.AutoSize = true;
            cmbBirthdate.Font = new Font("Segoe UI", 9.75F);
            cmbBirthdate.Location = new Point(456, 293);
            cmbBirthdate.Name = "cmbBirthdate";
            cmbBirthdate.Size = new Size(0, 17);
            cmbBirthdate.TabIndex = 4;
            // 
            // cmbGender
            // 
            cmbGender.AutoSize = true;
            cmbGender.Font = new Font("Segoe UI", 9.75F);
            cmbGender.Location = new Point(359, 296);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(0, 17);
            cmbGender.TabIndex = 5;
            // 
            // txtAddress
            // 
            txtAddress.AutoSize = true;
            txtAddress.BackColor = Color.Transparent;
            txtAddress.Font = new Font("Segoe UI", 9.75F);
            txtAddress.Location = new Point(90, 262);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(0, 17);
            txtAddress.TabIndex = 6;
            txtAddress.Click += label7_Click;
            // 
            // cmbCourse
            // 
            cmbCourse.AutoSize = true;
            cmbCourse.BackColor = Color.Transparent;
            cmbCourse.Font = new Font("Segoe UI", 9.75F);
            cmbCourse.Location = new Point(91, 321);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(0, 17);
            cmbCourse.TabIndex = 7;
            // 
            // cmbYear
            // 
            cmbYear.AutoSize = true;
            cmbYear.Font = new Font("Segoe UI", 9.75F);
            cmbYear.Location = new Point(111, 356);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(0, 17);
            cmbYear.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 9.75F);
            textBox1.Location = new Point(149, 61);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(187, 25);
            textBox1.TabIndex = 10;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 9.75F);
            textBox2.Location = new Point(149, 95);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(187, 25);
            textBox2.TabIndex = 11;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 9.75F);
            textBox3.Location = new Point(149, 130);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(40, 25);
            textBox3.TabIndex = 12;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 9.75F);
            textBox4.Location = new Point(149, 230);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(264, 25);
            textBox4.TabIndex = 14;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Font = new Font("Segoe UI", 9.75F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "F", "M" });
            comboBox2.Location = new Point(149, 198);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(48, 25);
            comboBox2.TabIndex = 15;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBox3
            // 
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.Font = new Font("Segoe UI", 9.75F);
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "BSIT", "BSME", "BTVTED" });
            comboBox3.Location = new Point(149, 264);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(121, 25);
            comboBox3.TabIndex = 16;
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI", 9.75F);
            textBox5.Location = new Point(149, 298);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(68, 25);
            textBox5.TabIndex = 17;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(679, 400);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 29);
            btnSave.TabIndex = 18;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += button1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(149, 165);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 19;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // txtStudentID
            // 
            txtStudentID.AutoSize = true;
            txtStudentID.Font = new Font("Segoe UI", 9.75F);
            txtStudentID.Location = new Point(448, 346);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(0, 17);
            txtStudentID.TabIndex = 20;
            txtStudentID.Click += label2_Click;
            // 
            // FirstName
            // 
            FirstName.AutoSize = true;
            FirstName.BackColor = Color.Transparent;
            FirstName.Location = new Point(70, 75);
            FirstName.Name = "FirstName";
            FirstName.Size = new Size(0, 15);
            FirstName.TabIndex = 22;
            // 
            // LastName
            // 
            LastName.AutoSize = true;
            LastName.BackColor = Color.Transparent;
            LastName.Location = new Point(61, 98);
            LastName.Name = "LastName";
            LastName.Size = new Size(66, 15);
            LastName.TabIndex = 23;
            LastName.Text = "Last Name:";
            // 
            // middle
            // 
            middle.AutoSize = true;
            middle.BackColor = Color.Transparent;
            middle.Location = new Point(58, 134);
            middle.Name = "middle";
            middle.Size = new Size(79, 15);
            middle.TabIndex = 24;
            middle.Text = "Middle Initial:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Location = new Point(62, 236);
            label5.Name = "label5";
            label5.Size = new Size(52, 15);
            label5.TabIndex = 25;
            label5.Text = "Address:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Location = new Point(62, 200);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 26;
            label6.Text = "Gender:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Location = new Point(63, 168);
            label7.Name = "label7";
            label7.Size = new Size(58, 15);
            label7.TabIndex = 27;
            label7.Text = "Birthdate:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Location = new Point(64, 269);
            label8.Name = "label8";
            label8.Size = new Size(47, 15);
            label8.TabIndex = 28;
            label8.Text = "Course:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Location = new Point(64, 304);
            label9.Name = "label9";
            label9.Size = new Size(32, 15);
            label9.TabIndex = 29;
            label9.Text = "Year:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(62, 66);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 31;
            label2.Text = "First Name:";
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(271, 337);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(78, 23);
            btnBrowse.TabIndex = 33;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(64, 333);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 34;
            label1.Text = "Image:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Times New Roman", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(234, 18);
            label3.Name = "label3";
            label3.Size = new Size(371, 32);
            label3.TabIndex = 35;
            label3.Text = "STUDENT REGISTRATION";
            label3.Click += label3_Click_1;
            // 
            // picStudentImage
            // 
            picStudentImage.BackColor = Color.Transparent;
            picStudentImage.BorderStyle = BorderStyle.FixedSingle;
            picStudentImage.Location = new Point(149, 329);
            picStudentImage.Name = "picStudentImage";
            picStudentImage.Size = new Size(116, 109);
            picStudentImage.SizeMode = PictureBoxSizeMode.Zoom;
            picStudentImage.TabIndex = 36;
            picStudentImage.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(27, 401);
            button1.Name = "button1";
            button1.Size = new Size(96, 29);
            button1.TabIndex = 37;
            button1.Text = "BACK";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // StudentRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._7a635789786cc047ada019f01f13e89c;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(picStudentImage);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(btnBrowse);
            Controls.Add(label2);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(middle);
            Controls.Add(LastName);
            Controls.Add(FirstName);
            Controls.Add(txtStudentID);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnSave);
            Controls.Add(textBox5);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(cmbYear);
            Controls.Add(cmbCourse);
            Controls.Add(txtAddress);
            Controls.Add(cmbGender);
            Controls.Add(cmbBirthdate);
            Controls.Add(txtMiddle);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Name = "StudentRegistration";
            Text = "Student Registration";
            Load += StudentRegistration_Load;
            ((System.ComponentModel.ISupportInitialize)picStudentImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label txtFirstName;
        private Label txtLastName;
        private Label txtMiddle;
        private Label cmbBirthdate;
        private Label cmbGender;
        private Label txtAddress;
        private Label cmbCourse;
        private Label cmbYear;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private TextBox textBox5;
        private Button btnSave;
        private DateTimePicker dateTimePicker1;
        private Label txtStudentID;
        private Label FirstName;
        private Label LastName;
        private Label middle;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label2;
        private Button btnBrowse;
        private Label label1;
        private Label label3;
        private PictureBox picStudentImage;
        private Button button1;
    }
}