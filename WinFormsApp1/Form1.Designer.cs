namespace WinFormsApp1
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
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            checkBox1 = new CheckBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(400, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1005, 737);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkBox1);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button3);
            groupBox2.Location = new Point(61, 39);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(262, 391);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(141, 76);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(102, 29);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "заливка";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(17, 76);
            button1.Name = "button1";
            button1.Size = new Size(105, 49);
            button1.TabIndex = 0;
            button1.Text = "начать";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(17, 142);
            button2.Name = "button2";
            button2.Size = new Size(105, 42);
            button2.TabIndex = 1;
            button2.Text = "контур";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(17, 190);
            button3.Name = "button3";
            button3.Size = new Size(105, 44);
            button3.TabIndex = 2;
            button3.Text = "стереть";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(61, 473);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(79, 31);
            textBox1.TabIndex = 2;
            textBox1.Text = "150";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(171, 473);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(86, 31);
            textBox2.TabIndex = 3;
            textBox2.Text = "150";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(61, 543);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(77, 31);
            textBox3.TabIndex = 4;
            textBox3.Text = "70";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(187, 543);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(70, 31);
            textBox4.TabIndex = 5;
            textBox4.Text = "90";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(12, 631);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(153, 31);
            textBox5.TabIndex = 6;
            textBox5.Text = "многоугольник";
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(139, 668);
            textBox6.Multiline = true;
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(184, 31);
            textBox6.TabIndex = 7;
            textBox6.Text = "50,50 150,50 100,150";
            textBox6.TextChanged += textBox6_TextChanged;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(12, 668);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(117, 31);
            textBox7.TabIndex = 8;
            textBox7.Text = "точки";
            textBox7.TextChanged += textBox7_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1528, 835);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button button1;
        private Button button2;
        private Button button3;
        private CheckBox checkBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
    }
}
