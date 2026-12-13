namespace FantasyMapGenerator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            label13 = new Label();
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            seedTextBox = new TextBox();
            comboBox1 = new ComboBox();
            label3 = new Label();
            octavesTextBox = new TextBox();
            label4 = new Label();
            freqTextBox = new TextBox();
            label5 = new Label();
            lacuTextBox = new TextBox();
            label6 = new Label();
            label7 = new Label();
            comboBox2 = new ComboBox();
            heightBox = new TextBox();
            label8 = new Label();
            widthBox = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            button3 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.IndianRed;
            panel1.Controls.Add(label13);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 46);
            panel1.TabIndex = 0;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Arial Narrow", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(12, 9);
            label13.Name = "label13";
            label13.Size = new Size(349, 29);
            label13.TabIndex = 1;
            label13.Text = "Fantasy Map Generator - Palecoat dev";
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(755, 9);
            button1.Name = "button1";
            button1.Size = new Size(33, 31);
            button1.TabIndex = 0;
            button1.Text = "X";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.Location = new Point(63, 112);
            button2.Name = "button2";
            button2.Size = new Size(80, 23);
            button2.TabIndex = 1;
            button2.Text = "Generate";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 144);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 2;
            label1.Text = "seed:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ButtonShadow;
            label2.Location = new Point(22, 176);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 3;
            label2.Text = "Hash: ";
            // 
            // seedTextBox
            // 
            seedTextBox.Location = new Point(63, 141);
            seedTextBox.Name = "seedTextBox";
            seedTextBox.Size = new Size(80, 23);
            seedTextBox.TabIndex = 4;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(22, 229);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(23, 211);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 6;
            label3.Text = "Noisetype:";
            // 
            // octavesTextBox
            // 
            octavesTextBox.Location = new Point(79, 322);
            octavesTextBox.Name = "octavesTextBox";
            octavesTextBox.Size = new Size(64, 23);
            octavesTextBox.TabIndex = 8;
            octavesTextBox.Text = "5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 325);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 7;
            label4.Text = "octaves:";
            // 
            // freqTextBox
            // 
            freqTextBox.Location = new Point(92, 351);
            freqTextBox.Name = "freqTextBox";
            freqTextBox.Size = new Size(51, 23);
            freqTextBox.TabIndex = 10;
            freqTextBox.Text = "0.005";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 354);
            label5.Name = "label5";
            label5.Size = new Size(63, 15);
            label5.TabIndex = 9;
            label5.Text = "frequency:";
            // 
            // lacuTextBox
            // 
            lacuTextBox.Location = new Point(98, 380);
            lacuTextBox.Name = "lacuTextBox";
            lacuTextBox.Size = new Size(45, 23);
            lacuTextBox.TabIndex = 12;
            lacuTextBox.Text = "2";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 383);
            label6.Name = "label6";
            label6.Size = new Size(69, 15);
            label6.TabIndex = 11;
            label6.Text = "lancunarity:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = SystemColors.ControlText;
            label7.Location = new Point(23, 263);
            label7.Name = "label7";
            label7.Size = new Size(68, 15);
            label7.TabIndex = 14;
            label7.Text = "Fractaltype:";
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(22, 281);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 13;
            // 
            // heightBox
            // 
            heightBox.Location = new Point(69, 444);
            heightBox.Name = "heightBox";
            heightBox.Size = new Size(74, 23);
            heightBox.TabIndex = 18;
            heightBox.Text = "256";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(23, 447);
            label8.Name = "label8";
            label8.Size = new Size(44, 15);
            label8.TabIndex = 17;
            label8.Text = "height:";
            // 
            // widthBox
            // 
            widthBox.Location = new Point(63, 415);
            widthBox.Name = "widthBox";
            widthBox.Size = new Size(80, 23);
            widthBox.TabIndex = 16;
            widthBox.Text = "256";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(23, 418);
            label9.Name = "label9";
            label9.Size = new Size(40, 15);
            label9.TabIndex = 15;
            label9.Text = "width:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = SystemColors.ButtonShadow;
            label10.Location = new Point(22, 403);
            label10.Name = "label10";
            label10.Size = new Size(122, 15);
            label10.TabIndex = 19;
            label10.Text = "-----------------------";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = SystemColors.ButtonShadow;
            label11.Location = new Point(23, 304);
            label11.Name = "label11";
            label11.Size = new Size(122, 15);
            label11.TabIndex = 20;
            label11.Text = "-----------------------";
            // 
            // label12
            // 
            label12.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.AppWorkspace;
            label12.Location = new Point(23, 470);
            label12.Name = "label12";
            label12.Size = new Size(122, 45);
            label12.TabIndex = 21;
            label12.Text = "(this may not render fully within this window, in which case, do press render in separate window.)";
            // 
            // button3
            // 
            button3.Location = new Point(23, 523);
            button3.Name = "button3";
            button3.Size = new Size(120, 26);
            button3.TabIndex = 22;
            button3.Text = "export as png";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 590);
            Controls.Add(button3);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(heightBox);
            Controls.Add(label8);
            Controls.Add(widthBox);
            Controls.Add(label9);
            Controls.Add(label7);
            Controls.Add(comboBox2);
            Controls.Add(lacuTextBox);
            Controls.Add(label6);
            Controls.Add(freqTextBox);
            Controls.Add(label5);
            Controls.Add(octavesTextBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(comboBox1);
            Controls.Add(seedTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FantasyMapGenerator";
            Load += Form1_Load;
            Paint += Form1_Paint_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private TextBox seedTextBox;
        private ComboBox comboBox1;
        private Label label3;
        private TextBox octavesTextBox;
        private Label label4;
        private TextBox freqTextBox;
        private Label label5;
        private TextBox lacuTextBox;
        private Label label6;
        private Label label7;
        private ComboBox comboBox2;
        private TextBox heightBox;
        private Label label8;
        private TextBox widthBox;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Button button3;
        private Label label13;
    }
}
