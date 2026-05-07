namespace HOMEWORK3
{
    partial class MainForm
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
            txtBoxForMessage = new TextBox();
            lblMessage = new Label();
            cmbBox = new ComboBox();
            label1 = new Label();
            btnOfSendMessage = new Button();
            richtxtBoxForLogs = new RichTextBox();
            lblLogs = new Label();
            SuspendLayout();
            // 
            // txtBoxForMessage
            // 
            txtBoxForMessage.Location = new Point(392, 27);
            txtBoxForMessage.Multiline = true;
            txtBoxForMessage.Name = "txtBoxForMessage";
            txtBoxForMessage.Size = new Size(365, 61);
            txtBoxForMessage.TabIndex = 0;
            txtBoxForMessage.TextChanged += IsTextChanged;
            txtBoxForMessage.KeyPress += txtBoxForMessage_KeyPress;
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 18F);
            lblMessage.Location = new Point(71, 38);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(225, 40);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "Сообщение";
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.UseMnemonic = false;
            // 
            // cmbBox
            // 
            cmbBox.FormattingEnabled = true;
            cmbBox.Location = new Point(392, 125);
            cmbBox.Name = "cmbBox";
            cmbBox.Size = new Size(365, 28);
            cmbBox.TabIndex = 2;
            cmbBox.SelectedIndexChanged += IsTextChanged;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(71, 113);
            label1.Name = "label1";
            label1.Size = new Size(249, 40);
            label1.TabIndex = 3;
            label1.Text = "Куда отправить";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.UseMnemonic = false;
            // 
            // btnOfSendMessage
            // 
            btnOfSendMessage.Enabled = false;
            btnOfSendMessage.Font = new Font("Segoe UI", 14F);
            btnOfSendMessage.Location = new Point(278, 282);
            btnOfSendMessage.Name = "btnOfSendMessage";
            btnOfSendMessage.Size = new Size(201, 103);
            btnOfSendMessage.TabIndex = 4;
            btnOfSendMessage.Text = "Отправить";
            btnOfSendMessage.UseVisualStyleBackColor = true;
            btnOfSendMessage.Click += btnOfSendMessage_Click;
            // 
            // richtxtBoxForLogs
            // 
            richtxtBoxForLogs.Location = new Point(392, 173);
            richtxtBoxForLogs.Name = "richtxtBoxForLogs";
            richtxtBoxForLogs.Size = new Size(365, 80);
            richtxtBoxForLogs.TabIndex = 5;
            richtxtBoxForLogs.Text = "";
            // 
            // lblLogs
            // 
            lblLogs.Font = new Font("Segoe UI", 18F);
            lblLogs.Location = new Point(128, 194);
            lblLogs.Name = "lblLogs";
            lblLogs.Size = new Size(104, 40);
            lblLogs.TabIndex = 6;
            lblLogs.Text = "Логи";
            lblLogs.TextAlign = ContentAlignment.MiddleCenter;
            lblLogs.UseMnemonic = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblLogs);
            Controls.Add(richtxtBoxForLogs);
            Controls.Add(btnOfSendMessage);
            Controls.Add(label1);
            Controls.Add(cmbBox);
            Controls.Add(lblMessage);
            Controls.Add(txtBoxForMessage);
            Name = "MainForm";
            Text = "ОТПРАВКА СООБЩЕНИЙ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBoxForMessage;
        private Label lblMessage;
        private ComboBox cmbBox;
        private Label label1;
        private Button btnOfSendMessage;
        private RichTextBox richtxtBoxForLogs;
        private Label lblLogs;
    }
}
