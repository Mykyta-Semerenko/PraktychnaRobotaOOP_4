namespace WinFormsApp1
{
    partial class frmClasses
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
            ResultBox = new TextBox();
            NameBox = new TextBox();
            AgeBox = new TextBox();
            ProfessionBox = new TextBox();
            StartButton = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            GroupBox1 = new GroupBox();
            GroupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // ResultBox
            // 
            ResultBox.Location = new Point(406, 17);
            ResultBox.Margin = new Padding(4, 4, 4, 4);
            ResultBox.Multiline = true;
            ResultBox.Name = "ResultBox";
            ResultBox.Size = new Size(469, 420);
            ResultBox.TabIndex = 0;
            // 
            // NameBox
            // 
            NameBox.Location = new Point(127, 26);
            NameBox.Margin = new Padding(4, 4, 4, 4);
            NameBox.Name = "NameBox";
            NameBox.Size = new Size(208, 29);
            NameBox.TabIndex = 1;
            // 
            // AgeBox
            // 
            AgeBox.Location = new Point(127, 85);
            AgeBox.Margin = new Padding(4, 4, 4, 4);
            AgeBox.Name = "AgeBox";
            AgeBox.Size = new Size(208, 29);
            AgeBox.TabIndex = 2;
            // 
            // ProfessionBox
            // 
            ProfessionBox.Location = new Point(127, 156);
            ProfessionBox.Margin = new Padding(4, 4, 4, 4);
            ProfessionBox.Name = "ProfessionBox";
            ProfessionBox.Size = new Size(208, 29);
            ProfessionBox.TabIndex = 3;
            // 
            // StartButton
            // 
            StartButton.Location = new Point(144, 267);
            StartButton.Margin = new Padding(4, 4, 4, 4);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(210, 32);
            StartButton.TabIndex = 4;
            StartButton.Text = "Додати";
            StartButton.UseVisualStyleBackColor = true;
            StartButton.Click += StartButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 38);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(37, 21);
            label1.TabIndex = 5;
            label1.Text = "Ім'я";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 89);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(31, 21);
            label2.TabIndex = 6;
            label2.Text = "Вік";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 160);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(77, 21);
            label3.TabIndex = 7;
            label3.Text = "Професія";
            label3.Click += label3_Click;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(label3);
            GroupBox1.Controls.Add(label2);
            GroupBox1.Controls.Add(label1);
            GroupBox1.Controls.Add(ProfessionBox);
            GroupBox1.Controls.Add(AgeBox);
            GroupBox1.Controls.Add(NameBox);
            GroupBox1.Location = new Point(17, 37);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(356, 201);
            GroupBox1.TabIndex = 8;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Інформація";
            // 
            // frmClasses
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(892, 455);
            Controls.Add(GroupBox1);
            Controls.Add(StartButton);
            Controls.Add(ResultBox);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4, 4, 4, 4);
            Name = "frmClasses";
            Text = "Перелік";
            Load += Form1_Load;
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ResultBox;
        private TextBox NameBox;
        private TextBox AgeBox;
        private TextBox ProfessionBox;
        private Button StartButton;
        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox GroupBox1;
    }
}
