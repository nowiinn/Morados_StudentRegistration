namespace Studentregistration
{
    partial class StudentInformation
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
            lblFullName = new Label();
            lblCourse = new Label();
            lblYear = new Label();
            lblGender = new Label();
            lblAddress = new Label();
            lblAge = new Label();
            picStudentImage = new PictureBox();
            label1 = new Label();
            btnBack = new Button();
            btnEdit = new Button();
            ((System.ComponentModel.ISupportInitialize)picStudentImage).BeginInit();
            SuspendLayout();
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.BackColor = Color.Transparent;
            lblFullName.Font = new Font("Segoe UI", 14.25F);
            lblFullName.Location = new Point(235, 153);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(66, 25);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Name:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.BackColor = Color.Transparent;
            lblCourse.Font = new Font("Segoe UI", 14.25F);
            lblCourse.Location = new Point(584, 152);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(75, 25);
            lblCourse.TabIndex = 1;
            lblCourse.Text = "Course:";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.BackColor = Color.Transparent;
            lblYear.Font = new Font("Segoe UI", 14.25F);
            lblYear.Location = new Point(607, 195);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(52, 25);
            lblYear.TabIndex = 2;
            lblYear.Text = "Year:";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.BackColor = Color.Transparent;
            lblGender.Font = new Font("Segoe UI", 14.25F);
            lblGender.Location = new Point(232, 237);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(78, 25);
            lblGender.TabIndex = 3;
            lblGender.Text = "Gender:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Segoe UI", 14.25F);
            lblAddress.Location = new Point(65, 294);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(83, 25);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.BackColor = Color.Transparent;
            lblAge.Font = new Font("Segoe UI", 14.25F);
            lblAge.Location = new Point(235, 194);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(49, 25);
            lblAge.TabIndex = 5;
            lblAge.Text = "Age:";
            // 
            // picStudentImage
            // 
            picStudentImage.BackColor = Color.Transparent;
            picStudentImage.BorderStyle = BorderStyle.FixedSingle;
            picStudentImage.Location = new Point(65, 136);
            picStudentImage.Name = "picStudentImage";
            picStudentImage.Size = new Size(157, 144);
            picStudentImage.TabIndex = 6;
            picStudentImage.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(226, 21);
            label1.Name = "label1";
            label1.Size = new Size(365, 32);
            label1.TabIndex = 7;
            label1.Text = "STUDENT INFORMATION";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(55, 393);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 14;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(694, 395);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 23);
            btnEdit.TabIndex = 15;
            btnEdit.Text = "EDIT";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // StudentInformation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.cdc0d97a55c802bd6118a4a2581957f8;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEdit);
            Controls.Add(btnBack);
            Controls.Add(label1);
            Controls.Add(picStudentImage);
            Controls.Add(lblAge);
            Controls.Add(lblAddress);
            Controls.Add(lblGender);
            Controls.Add(lblYear);
            Controls.Add(lblCourse);
            Controls.Add(lblFullName);
            Name = "StudentInformation";
            Text = "Student Information";
            Load += StudentInformation_Load;
            ((System.ComponentModel.ISupportInitialize)picStudentImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFullName;
        private Label lblCourse;
        private Label lblYear;
        private Label lblGender;
        private Label lblAddress;
        private Label lblAge;
        private PictureBox picStudentImage;
        private Label label1;
        private Button btnBack;
        private Button btnEdit;
    }
}