namespace PaxSim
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
            Display = new RichTextBox();
            ICCBtn = new Button();
            NFCBtn = new Button();
            PINBtn = new Button();
            RedBtn = new Button();
            YellowBtn = new Button();
            GreenBtn = new Button();
            TestCases = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // Display
            // 
            Display.BorderStyle = BorderStyle.None;
            Display.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            Display.Location = new Point(12, 12);
            Display.Name = "Display";
            Display.Size = new Size(317, 153);
            Display.TabIndex = 0;
            Display.Text = "";
            // 
            // ICCBtn
            // 
            ICCBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            ICCBtn.Location = new Point(12, 188);
            ICCBtn.Name = "ICCBtn";
            ICCBtn.Size = new Size(100, 53);
            ICCBtn.TabIndex = 1;
            ICCBtn.Text = "Insert Card";
            ICCBtn.UseVisualStyleBackColor = true;
            ICCBtn.Click += ICCBtn_Click;
            // 
            // NFCBtn
            // 
            NFCBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            NFCBtn.Location = new Point(12, 247);
            NFCBtn.Name = "NFCBtn";
            NFCBtn.Size = new Size(100, 53);
            NFCBtn.TabIndex = 2;
            NFCBtn.Text = "Tap Card";
            NFCBtn.UseVisualStyleBackColor = true;
            NFCBtn.Click += NFCBtn_Click;
            // 
            // PINBtn
            // 
            PINBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            PINBtn.Location = new Point(12, 306);
            PINBtn.Name = "PINBtn";
            PINBtn.Size = new Size(100, 53);
            PINBtn.TabIndex = 3;
            PINBtn.Text = "Enter PIN";
            PINBtn.UseVisualStyleBackColor = true;
            PINBtn.Click += PINBtn_Click;
            // 
            // RedBtn
            // 
            RedBtn.BackColor = Color.Red;
            RedBtn.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            RedBtn.Location = new Point(12, 365);
            RedBtn.Name = "RedBtn";
            RedBtn.Size = new Size(100, 53);
            RedBtn.TabIndex = 4;
            RedBtn.Text = "X";
            RedBtn.UseVisualStyleBackColor = false;
            RedBtn.Click += RedBtn_Click;
            // 
            // YellowBtn
            // 
            YellowBtn.BackColor = Color.Yellow;
            YellowBtn.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            YellowBtn.Location = new Point(118, 365);
            YellowBtn.Name = "YellowBtn";
            YellowBtn.Size = new Size(100, 53);
            YellowBtn.TabIndex = 5;
            YellowBtn.Text = "<<";
            YellowBtn.UseVisualStyleBackColor = false;
            YellowBtn.Click += YellowBtn_Click;
            // 
            // GreenBtn
            // 
            GreenBtn.BackColor = Color.FromArgb(0, 192, 0);
            GreenBtn.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            GreenBtn.Location = new Point(224, 365);
            GreenBtn.Name = "GreenBtn";
            GreenBtn.Size = new Size(100, 53);
            GreenBtn.TabIndex = 6;
            GreenBtn.Text = "O";
            GreenBtn.UseVisualStyleBackColor = false;
            GreenBtn.Click += GreenBtn_Click;
            // 
            // TestCases
            // 
            TestCases.FormattingEnabled = true;
            TestCases.Location = new Point(145, 218);
            TestCases.Name = "TestCases";
            TestCases.Size = new Size(179, 23);
            TestCases.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(145, 194);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 8;
            label1.Text = "Specific tests";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 170);
            label2.Name = "label2";
            label2.Size = new Size(16, 15);
            label2.TabIndex = 9;
            label2.Text = "...";
            label2.TextAlign = ContentAlignment.BottomLeft;
            label2.DoubleClick += label2_DoubleClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(341, 427);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(TestCases);
            Controls.Add(GreenBtn);
            Controls.Add(YellowBtn);
            Controls.Add(RedBtn);
            Controls.Add(PINBtn);
            Controls.Add(NFCBtn);
            Controls.Add(ICCBtn);
            Controls.Add(Display);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox Display;
        private Button ICCBtn;
        private Button NFCBtn;
        private Button PINBtn;
        private Button RedBtn;
        private Button YellowBtn;
        private Button GreenBtn;
        private ComboBox TestCases;
        private Label label1;
        private Label label2;
    }
}
