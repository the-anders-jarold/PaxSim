namespace PaxSim
{
    partial class ConfigWin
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
            label1 = new Label();
            TerminalIPBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            TerminalPortBox = new TextBox();
            label4 = new Label();
            ECRIPBox = new TextBox();
            label5 = new Label();
            ECRPort = new TextBox();
            CancelBtn = new Button();
            SaveBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(93, 9);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 0;
            label1.Text = "ECR";
            // 
            // TerminalIPBox
            // 
            TerminalIPBox.Location = new Point(12, 46);
            TerminalIPBox.Name = "TerminalIPBox";
            TerminalIPBox.ReadOnly = true;
            TerminalIPBox.Size = new Size(191, 23);
            TerminalIPBox.TabIndex = 0;
            TerminalIPBox.TabStop = false;
            TerminalIPBox.TextChanged += TerminalIPBox_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 28);
            label2.Name = "label2";
            label2.Size = new Size(110, 15);
            label2.TabIndex = 2;
            label2.Text = "Terminal IP Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 75);
            label3.Name = "label3";
            label3.Size = new Size(77, 15);
            label3.TabIndex = 4;
            label3.Text = "Terminal Port";
            // 
            // TerminalPortBox
            // 
            TerminalPortBox.Location = new Point(12, 93);
            TerminalPortBox.Name = "TerminalPortBox";
            TerminalPortBox.Size = new Size(191, 23);
            TerminalPortBox.TabIndex = 3;
            TerminalPortBox.Text = "11001";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 124);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 6;
            label4.Text = "ECR IP Address";
            // 
            // ECRIPBox
            // 
            ECRIPBox.Location = new Point(12, 142);
            ECRIPBox.Name = "ECRIPBox";
            ECRIPBox.Size = new Size(191, 23);
            ECRIPBox.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 171);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 8;
            label5.Text = "ECR Port";
            // 
            // ECRPort
            // 
            ECRPort.Location = new Point(12, 189);
            ECRPort.Name = "ECRPort";
            ECRPort.Size = new Size(191, 23);
            ECRPort.TabIndex = 2;
            ECRPort.Text = "11000";
            // 
            // CancelBtn
            // 
            CancelBtn.DialogResult = DialogResult.Cancel;
            CancelBtn.Location = new Point(12, 222);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(75, 23);
            CancelBtn.TabIndex = 10;
            CancelBtn.Text = "Cancel";
            CancelBtn.UseVisualStyleBackColor = true;
            // 
            // SaveBtn
            // 
            SaveBtn.DialogResult = DialogResult.OK;
            SaveBtn.Location = new Point(128, 222);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(75, 23);
            SaveBtn.TabIndex = 9;
            SaveBtn.Text = "Save";
            SaveBtn.UseVisualStyleBackColor = true;
            // 
            // ConfigWin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(217, 257);
            Controls.Add(SaveBtn);
            Controls.Add(CancelBtn);
            Controls.Add(label5);
            Controls.Add(ECRPort);
            Controls.Add(label4);
            Controls.Add(ECRIPBox);
            Controls.Add(label3);
            Controls.Add(TerminalPortBox);
            Controls.Add(label2);
            Controls.Add(TerminalIPBox);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ConfigWin";
            Text = "Form2";
            Load += ConfigWin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox TerminalIPBox;
        private Label label2;
        private Label label3;
        private TextBox TerminalPortBox;
        private Label label4;
        private TextBox ECRIPBox;
        private Label label5;
        private TextBox ECRPort;
        private Button CancelBtn;
        private Button SaveBtn;
    }
}