namespace MailSenderOne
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
            qwer = new Label();
            ewrr = new Label();
            label3 = new Label();
            label4 = new Label();
            txtFrom = new TextBox();
            txtTo = new TextBox();
            txtPassword = new TextBox();
            txtSub = new TextBox();
            label5 = new Label();
            txtMsg = new TextBox();
            btnSend = new Button();
            btnFile = new Button();
            SuspendLayout();
            // 
            // qwer
            // 
            qwer.AutoSize = true;
            qwer.Location = new Point(17, 14);
            qwer.Name = "qwer";
            qwer.Size = new Size(46, 20);
            qwer.TabIndex = 0;
            qwer.Text = "From:";
            // 
            // ewrr
            // 
            ewrr.AutoSize = true;
            ewrr.Location = new Point(17, 94);
            ewrr.Name = "ewrr";
            ewrr.Size = new Size(28, 20);
            ewrr.TabIndex = 1;
            ewrr.Text = "To:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 173);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 244);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 3;
            label4.Text = "Subject";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(17, 48);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(356, 27);
            txtFrom.TabIndex = 4;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(17, 126);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(356, 27);
            txtTo.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(17, 205);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(356, 27);
            txtPassword.TabIndex = 6;
            // 
            // txtSub
            // 
            txtSub.Location = new Point(17, 279);
            txtSub.Name = "txtSub";
            txtSub.Size = new Size(356, 27);
            txtSub.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(401, 17);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 8;
            label5.Text = "Message";
            // 
            // txtMsg
            // 
            txtMsg.Location = new Point(401, 48);
            txtMsg.Multiline = true;
            txtMsg.Name = "txtMsg";
            txtMsg.Size = new Size(356, 258);
            txtMsg.TabIndex = 9;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(675, 325);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(113, 43);
            btnSend.TabIndex = 10;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnFile
            // 
            btnFile.Location = new Point(654, 263);
            btnFile.Name = "btnFile";
            btnFile.Size = new Size(103, 43);
            btnFile.TabIndex = 11;
            btnFile.Text = "File";
            btnFile.UseVisualStyleBackColor = true;
            btnFile.Click += btnFile_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 380);
            Controls.Add(btnFile);
            Controls.Add(btnSend);
            Controls.Add(txtMsg);
            Controls.Add(label5);
            Controls.Add(txtSub);
            Controls.Add(txtPassword);
            Controls.Add(txtTo);
            Controls.Add(txtFrom);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(ewrr);
            Controls.Add(qwer);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label qwer;
        private Label ewrr;
        private Label label3;
        private Label label4;
        private TextBox txtFrom;
        private TextBox txtTo;
        private TextBox txtPassword;
        private TextBox txtSub;
        private Label label5;
        private TextBox txtMsg;
        private Button btnSend;
        private Button btnFile;
    }
}
