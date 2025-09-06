namespace Login_Page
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
            panel1 = new Panel();
            panel2 = new Panel();
            minimizeBtn = new PictureBox();
            closeBtn = new PictureBox();
            button2 = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            button1 = new Button();
            groupBox2 = new GroupBox();
            textBox2 = new TextBox();
            groupBox1 = new GroupBox();
            textBox1 = new TextBox();
            label1 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)minimizeBtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)closeBtn).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(127, 23, 52);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(325, 453);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(minimizeBtn);
            panel2.Controls.Add(closeBtn);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(groupBox2);
            panel2.Controls.Add(groupBox1);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(325, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(346, 441);
            panel2.TabIndex = 1;
            // 
            // minimizeBtn
            // 
            minimizeBtn.Image = Properties.Resources._1;
            minimizeBtn.Location = new Point(290, 12);
            minimizeBtn.Name = "minimizeBtn";
            minimizeBtn.Size = new Size(17, 17);
            minimizeBtn.SizeMode = PictureBoxSizeMode.Zoom;
            minimizeBtn.TabIndex = 11;
            minimizeBtn.TabStop = false;
            minimizeBtn.Click += minimizeBtn_Click;
            // 
            // closeBtn
            // 
            closeBtn.Image = Properties.Resources.x;
            closeBtn.Location = new Point(317, 12);
            closeBtn.Name = "closeBtn";
            closeBtn.Size = new Size(17, 17);
            closeBtn.SizeMode = PictureBoxSizeMode.Zoom;
            closeBtn.TabIndex = 10;
            closeBtn.TabStop = false;
            closeBtn.Click += closeBtn_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.FlatAppearance.BorderColor = Color.FromArgb(127, 23, 52);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Poppins", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.FromArgb(127, 23, 52);
            button2.Location = new Point(109, 358);
            button2.Name = "button2";
            button2.Size = new Size(122, 33);
            button2.TabIndex = 9;
            button2.Text = "Login";
            button2.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.BackColor = Color.Black;
            label4.Location = new Point(80, 344);
            label4.Name = "label4";
            label4.Size = new Size(75, 1);
            label4.TabIndex = 8;
            label4.Text = "OR";
            // 
            // label3
            // 
            label3.BackColor = Color.Black;
            label3.Location = new Point(189, 345);
            label3.Name = "label3";
            label3.Size = new Size(75, 1);
            label3.TabIndex = 7;
            label3.Text = "OR";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(160, 338);
            label2.Name = "label2";
            label2.Size = new Size(23, 15);
            label2.TabIndex = 5;
            label2.Text = "OR";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(127, 23, 52);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Poppins", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Transparent;
            button1.Location = new Point(109, 299);
            button1.Name = "button1";
            button1.Size = new Size(122, 33);
            button1.TabIndex = 3;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox2);
            groupBox2.Font = new Font("Poppins", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(43, 218);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(261, 57);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Password";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(17, 22);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(233, 25);
            textBox2.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Font = new Font("Poppins", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.ControlText;
            groupBox1.Location = new Point(43, 144);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(261, 57);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Username";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(17, 22);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(233, 25);
            textBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Poppins", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(127, 23, 52);
            label1.Location = new Point(118, 93);
            label1.Name = "label1";
            label1.Size = new Size(103, 48);
            label1.TabIndex = 0;
            label1.Text = "LOGIN";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 453);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "      ";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)minimizeBtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)closeBtn).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private GroupBox groupBox1;
        private TextBox textBox1;
        private Button button1;
        private GroupBox groupBox2;
        private TextBox textBox2;
        private Label label2;
        private Label label3;
        private Label label4;
        public Button button2;
        private PictureBox closeBtn;
        private PictureBox minimizeBtn;
    }
}
