namespace Id
{
    partial class Form1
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
            button1 = new Button();
            txtId = new TextBox();
            richTextBox1 = new RichTextBox();
            txtName = new TextBox();
            button2 = new Button();
            button3 = new Button();
            comboBox2 = new ComboBox();
            label1 = new Label();
            button5 = new Button();
            button4 = new Button();
            dtBirthDate = new DateTimePicker();
            button6 = new Button();
            button7 = new Button();
            Gender = new CheckBox();
            checkBox1 = new CheckBox();
            pictureBox1 = new PictureBox();
            Photo = new Label();
            dgvStudents = new DataGridView();
            txtFind = new Button();
            txt = new TextBox();
            label2 = new Label();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(224, 224, 224);
            button1.Location = new Point(28, 363);
            button1.Name = "button1";
            button1.Size = new Size(94, 56);
            button1.TabIndex = 0;
            button1.Text = "New";
            button1.UseVisualStyleBackColor = false;
            // 
            // txtId
            // 
            txtId.BackColor = Color.FromArgb(255, 224, 192);
            txtId.Location = new Point(136, 17);
            txtId.Name = "txtId";
            txtId.Size = new Size(149, 23);
            txtId.TabIndex = 3;
            txtId.TextChanged += textBox1_TextChanged;
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = Color.FromArgb(255, 192, 255);
            richTextBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            richTextBox1.Location = new Point(28, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(476, 295);
            richTextBox1.TabIndex = 4;
            richTextBox1.Text = "Id\n\n\nName\n\n\nGender\n\n\nBirthday\n\n\nCountry";
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(255, 224, 192);
            txtName.Location = new Point(136, 77);
            txtName.Name = "txtName";
            txtName.Size = new Size(149, 23);
            txtName.TabIndex = 5;
            txtName.TextChanged += textBox2_TextChanged;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 192, 192);
            button2.Location = new Point(136, 363);
            button2.Name = "button2";
            button2.Size = new Size(94, 56);
            button2.TabIndex = 7;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(192, 255, 192);
            button3.Location = new Point(245, 363);
            button3.Name = "button3";
            button3.Size = new Size(94, 56);
            button3.TabIndex = 8;
            button3.Text = "Save";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // comboBox2
            // 
            comboBox2.BackColor = Color.FromArgb(255, 224, 192);
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Russia", "USA", "UK", "Egyped", "France", "Canada", "Grace" });
            comboBox2.Location = new Point(136, 272);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(149, 23);
            comboBox2.TabIndex = 10;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 192, 255);
            label1.Location = new Point(157, 325);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 11;
            label1.Text = "Frame 1/3";
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(255, 192, 128);
            button5.Location = new Point(85, 313);
            button5.Name = "button5";
            button5.Size = new Size(37, 39);
            button5.TabIndex = 13;
            button5.Text = "<";
            button5.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 192, 128);
            button4.Location = new Point(245, 313);
            button4.Name = "button4";
            button4.Size = new Size(37, 39);
            button4.TabIndex = 14;
            button4.Text = ">";
            button4.UseVisualStyleBackColor = false;
            // 
            // dtBirthDate
            // 
            dtBirthDate.CalendarMonthBackground = Color.FromArgb(255, 224, 192);
            dtBirthDate.Location = new Point(136, 206);
            dtBirthDate.Name = "dtBirthDate";
            dtBirthDate.Size = new Size(149, 23);
            dtBirthDate.TabIndex = 15;
            dtBirthDate.Value = new DateTime(2026, 12, 2, 9, 59, 53, 0);
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(255, 192, 128);
            button6.Location = new Point(28, 313);
            button6.Name = "button6";
            button6.Size = new Size(37, 39);
            button6.TabIndex = 16;
            button6.Text = "<<";
            button6.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(255, 192, 128);
            button7.Location = new Point(302, 313);
            button7.Name = "button7";
            button7.Size = new Size(37, 39);
            button7.TabIndex = 17;
            button7.Text = ">>";
            button7.UseVisualStyleBackColor = false;
            // 
            // Gender
            // 
            Gender.AutoSize = true;
            Gender.BackColor = Color.FromArgb(255, 224, 192);
            Gender.Location = new Point(221, 144);
            Gender.Name = "Gender";
            Gender.Size = new Size(64, 19);
            Gender.TabIndex = 18;
            Gender.Text = "Female";
            Gender.UseVisualStyleBackColor = false;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.FromArgb(255, 224, 192);
            checkBox1.Location = new Point(136, 144);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(52, 19);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "Male";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(255, 128, 255);
            pictureBox1.Location = new Point(342, 53);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(142, 142);
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // Photo
            // 
            Photo.AutoSize = true;
            Photo.BackColor = Color.FromArgb(255, 192, 255);
            Photo.Location = new Point(342, 35);
            Photo.Name = "Photo";
            Photo.Size = new Size(39, 15);
            Photo.TabIndex = 20;
            Photo.Text = "Photo";
            // 
            // dgvStudents
            // 
            dgvStudents.BackgroundColor = Color.FromArgb(255, 192, 128);
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(547, 35);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(570, 295);
            dgvStudents.TabIndex = 21;
            // 
            // txtFind
            // 
            txtFind.Location = new Point(718, 7);
            txtFind.Name = "txtFind";
            txtFind.Size = new Size(79, 25);
            txtFind.TabIndex = 22;
            txtFind.Text = "Find";
            txtFind.UseVisualStyleBackColor = true;
            txtFind.Click += txtFind_Click;
            // 
            // txt
            // 
            txt.Location = new Point(616, 9);
            txt.Name = "txt";
            txt.Size = new Size(96, 23);
            txt.TabIndex = 23;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(547, 12);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 24;
            label2.Text = "Find value";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(803, 7);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(68, 25);
            btnRefresh.TabIndex = 25;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += button8_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(1166, 450);
            Controls.Add(btnRefresh);
            Controls.Add(label2);
            Controls.Add(txt);
            Controls.Add(txtFind);
            Controls.Add(dgvStudents);
            Controls.Add(Photo);
            Controls.Add(pictureBox1);
            Controls.Add(Gender);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(dtBirthDate);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(label1);
            Controls.Add(comboBox2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(checkBox1);
            Controls.Add(txtName);
            Controls.Add(txtId);
            Controls.Add(button1);
            Controls.Add(richTextBox1);
            Name = "Form1";
            Text = "Form1";
            Load += frmStudents_DataLoad;
            Click += frmStudents_DataLoad;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox txtId;
        private RichTextBox richTextBox1;
        private TextBox txtName;
        private Button button2;
        private Button button3;
        private ComboBox comboBox2;
        private Label label1;
        private Button button5;
        private Button button4;
        private DateTimePicker dtBirthDate;
        private Button button6;
        private Button button7;
        private CheckBox Gender;
        private CheckBox checkBox1;
        private PictureBox pictureBox1;
        private Label Photo;
        private DataGridView dgvStudents;
        private Button txtFind;
        private TextBox txt;
        private Label label2;
        private Button btnRefresh;
    }
}
