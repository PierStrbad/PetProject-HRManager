using MimeKit;
using MailKit.Net.Smtp;
using System.Data;
using Npgsql;
using HRManagerAPIwPostgerSQL.Entities.EmailSender.Model;
using HRManagerAPIwPostgerSQL.Entities.EmailSender.Interface;

namespace HRManagerAPIwPostgerSQL.Entities.EmailSender.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("HRManagerAppCon");
        }

        public bool SendEmail(Message message)
        {
            List<string> emailInfo = GetEmailInformationFromDB();
            if (emailInfo == null) return false;
            var mailMessage = CreateEmailMessage(message, emailInfo);
            Send(mailMessage, emailInfo);
            return true;
        }

        private List<string> GetEmailInformationFromDB()
        {
            string query = @"
                SELECT *
                FROM infoemails;
            ";
            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();
                    using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();
                    }

                    if (table.Rows.Count < 1) return null!;
                    List<string> emailInfo = new List<string>();
                    DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                    foreach (DataRow row in currentRows)
                    {
                        foreach (DataColumn column in table.Columns)
                        {
                            emailInfo.Add(row[column].ToString()!);
                        }
                    }

                    /*
                     * emailInfo[0] -> id
                     * emailinfo[1] -> masteraccount_id
                     * emailInfo[2] -> username
                     * emailInfo[3] -> password
                     * emailInfo[4] -> sender
                     * emailInfo[5] -> smtpserver
                     * emailInfo[6] -> port
                     */

                    return emailInfo;
                }
            }
            catch 
            {
                return null!;
            }
        }
        private MimeMessage CreateEmailMessage(Message message, List<string> emailInfo)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("", emailInfo[2]));
            emailMessage.To.AddRange(message.To);

            if (message.Subject == "Your account details") { }
            switch (message.Subject) 
            {
                case "Your account details":
                    emailMessage.Subject = message.Subject;
                    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
                    {
                        Text = string.Format(@"
                        <span>
                            An account has been created for you for HR Manager. <br/>
                            For the Username input field use your work email address. <br/>
                            Your password: <b>{0}</b> <br/>
                            <b>IMPORTANT:</b> After you logged in change your personal information and password.
                        </span>
                        ",
                        message.Content)
                    };
                    break;
                default:
                    emailMessage.Subject = message.Subject;
                    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
                    {
                        Text = string.Format(@"
                    <div style=
                            width: 100%;
                            height: 100%;
                            text-align: center;
                            align-content: center;
                            margin: auto;
                    >
                        <h1> Your code: </h1>
                            <h2> {0} </h2>
                    </div>",
                        message.Content)
                    };
                    break;
            }

            return emailMessage;
        }
        private bool Send(MimeMessage mimeMessage, List<string> emailInfo)
        {
            using (var client = new SmtpClient())
            {
                try
                {
                    client.Connect(emailInfo[5], Convert.ToInt32(emailInfo[6]), true);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");
                    client.Authenticate(emailInfo[2], emailInfo[3]);

                    client.Send(mimeMessage);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    client.Disconnect(true);
                    client.Dispose();
                }

                return true;
            }
        }
    }
}
