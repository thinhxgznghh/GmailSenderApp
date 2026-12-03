using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace GmailSenderApp
{
    public partial class Form1 : Form
    {
        private readonly List<string> attachmentPaths = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn tệp đính kèm";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (string filePath in ofd.FileNames)
                    {
                        if (!attachmentPaths.Contains(filePath))
                        {
                            attachmentPaths.Add(filePath);
                            lstAttachments.Items.Add(Path.GetFileName(filePath));
                        }
                    }
                }
            }
        }

        private void btnClearAttach_Click(object sender, EventArgs e)
        {
            attachmentPaths.Clear();
            lstAttachments.Items.Clear();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string fromEmail = txtFrom.Text.Trim();
            string appPassword = txtPassword.Text.Trim().Replace(" ", "");
            string toEmail = txtTo.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = txtBody.Text;

            if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(appPassword) || string.IsNullOrEmpty(toEmail))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email gửi, App Password và Email nhận!",
                                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSend.Enabled = false;
            btnSend.Text = "Đang gửi...";

            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromEmail);
                    mail.To.Add(toEmail);
                    mail.Subject = subject;
                    mail.Body = body;

                    mail.SubjectEncoding = Encoding.UTF8;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.HeadersEncoding = Encoding.UTF8;
                    mail.IsBodyHtml = false;

                    foreach (string filePath in attachmentPaths)
                    {
                        if (File.Exists(filePath))
                        {
                            Attachment attachment = new Attachment(filePath);
                            attachment.Name = Path.GetFileName(filePath);
                            attachment.NameEncoding = Encoding.UTF8;
                            mail.Attachments.Add(attachment);
                        }
                    }

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.EnableSsl = true;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(fromEmail, appPassword);

                        await smtp.SendMailAsync(mail);
                    }
                }

                MessageBox.Show("Gửi email thành công!", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SmtpException ex)
            {
                MessageBox.Show("Lỗi SMTP khi gửi email:\n" + ex.Message +
                                "\n\nKiểm tra lại Email và App Password 16 ký tự.",
                                "Lỗi SMTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi:\n" + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                btnSend.Text = "Gửi Email";
            }
        }
    }
}
