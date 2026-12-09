namespace Week4_StudentCrud
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtName = new TextBox();
            txtCourse = new TextBox();
            txtYear = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnRemove = new Button();
            lstQueue = new ListBox();
            SuspendLayout();

            // label1
            label1.AutoSize = true;
            label1.Location = new Point(20, 23);
            label1.Name = "label1";
            label1.Text = "Student name:";

            // label2
            label2.AutoSize = true;
            label2.Location = new Point(20, 58);
            label2.Name = "label2";
            label2.Text = "Course:";

            // label3
            label3.AutoSize = true;
            label3.Location = new Point(20, 93);
            label3.Name = "label3";
            label3.Text = "Year level:";

            // txtName
            txtName.Location = new Point(130, 20);
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 27);

            // txtCourse
            txtCourse.Location = new Point(130, 55);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(250, 27);

            // txtYear
            txtYear.Location = new Point(130, 90);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(250, 27);

            // btnAdd
            btnAdd.Location = new Point(20, 135);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 32);
            btnAdd.Text = "Add";

            // btnUpdate
            btnUpdate.Location = new Point(130, 135);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 32);
            btnUpdate.Text = "Update";

            // btnRemove
            btnRemove.Location = new Point(240, 135);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(100, 32);
            btnRemove.Text = "Delete";

            // lstQueue
            lstQueue.FormattingEnabled = true;
            lstQueue.Location = new Point(20, 185);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(520, 224);

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 430);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(txtCourse);
            Controls.Add(txtYear);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnRemove);
            Controls.Add(lstQueue);
            Name = "Form1";
            Text = "Student Records";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtName;
        private TextBox txtCourse;
        private TextBox txtYear;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnRemove;
        private ListBox lstQueue;
    }
}