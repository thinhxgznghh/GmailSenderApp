namespace GmailSenderApp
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtFrom = new TextBox();
            txtPassword = new TextBox();
            txtTo = new TextBox();
            txtSubject = new TextBox();
            txtBody = new RichTextBox();
            lstAttachments = new ListBox();
            btnAttach = new Button();
            btnClearAttach = new Button();
            btnSend = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 23);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 0;
            label1.Text = "Email gửi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 63);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 1;
            label2.Text = "App Password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 103);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 2;
            label3.Text = "Email nhận:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 143);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 3;
            label4.Text = "Tiêu đề:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 183);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 4;
            label5.Text = "Nội dung:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 393);
            label6.Name = "label6";
            label6.Size = new Size(71, 20);
            label6.TabIndex = 5;
            label6.Text = "Đính kèm:";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(140, 20);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(500, 27);
            txtFrom.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(140, 60);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(500, 27);
            txtPassword.TabIndex = 7;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(140, 100);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(500, 27);
            txtTo.TabIndex = 8;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(140, 140);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(500, 27);
            txtSubject.TabIndex = 9;
            // 
            // txtBody
            // 
            txtBody.Location = new Point(140, 180);
            txtBody.Name = "txtBody";
            txtBody.Size = new Size(500, 195);
            txtBody.TabIndex = 10;
            txtBody.Text = "";
            // 
            // lstAttachments
            // 
            lstAttachments.FormattingEnabled = true;
            lstAttachments.Location = new Point(140, 390);
            lstAttachments.Name = "lstAttachments";
            lstAttachments.Size = new Size(360, 104);
            lstAttachments.TabIndex = 11;
            // 
            // btnAttach
            // 
            btnAttach.Location = new Point(510, 390);
            btnAttach.Name = "btnAttach";
            btnAttach.Size = new Size(130, 35);
            btnAttach.TabIndex = 12;
            btnAttach.Text = "Chọn tệp...";
            btnAttach.UseVisualStyleBackColor = true;
            btnAttach.Click += btnAttach_Click;
            // 
            // btnClearAttach
            // 
            btnClearAttach.Location = new Point(510, 435);
            btnClearAttach.Name = "btnClearAttach";
            btnClearAttach.Size = new Size(130, 35);
            btnClearAttach.TabIndex = 13;
            btnClearAttach.Text = "Xóa tệp";
            btnClearAttach.UseVisualStyleBackColor = true;
            btnClearAttach.Click += btnClearAttach_Click;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(490, 515);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(150, 40);
            btnSend.TabIndex = 14;
            btnSend.Text = "Gửi Email";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 575);
            Controls.Add(btnSend);
            Controls.Add(btnClearAttach);
            Controls.Add(btnAttach);
            Controls.Add(lstAttachments);
            Controls.Add(txtBody);
            Controls.Add(txtSubject);
            Controls.Add(txtTo);
            Controls.Add(txtPassword);
            Controls.Add(txtFrom);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gmail Sender";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtFrom;
        private TextBox txtPassword;
        private TextBox txtTo;
        private TextBox txtSubject;
        private RichTextBox txtBody;
        private ListBox lstAttachments;
        private Button btnAttach;
        private Button btnClearAttach;
        private Button btnSend;
    }
}
