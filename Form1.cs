using System.Net.Mail;

namespace MailSenderOne
{
    public partial class Form1 : Form
    {
        private string selectedFile = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            var fromAddress = new MailAddress(txtFrom.Text);
            var toAddress = new MailAddress(txtTo.Text);

            var password = txtPassword.Text.Replace(" ", "");
            var subject = txtSub.Text;
            var msg = txtMsg.Text;

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new System.Net.NetworkCredential(fromAddress.Address, password),
                EnableSsl = true
            };

            var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = msg
            };


            if (!string.IsNullOrEmpty(selectedFile))
            {
                Attachment data = new Attachment(selectedFile);
                message.Attachments.Add(data);
            }


            smtp.Send(message);
            MessageBox.Show("Email sent successfully!");
        }

        private void btnFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedFile = ofd.FileName;
                    MessageBox.Show("Файл прикреплен: " + ofd.SafeFileName);
                }
            }
        }
    }
}
