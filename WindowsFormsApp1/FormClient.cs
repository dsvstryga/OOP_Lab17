using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace TcpChat
{
    public partial class FormClient : Form
    {
        static string userName;
        static TcpClient client;
        static NetworkStream stream;
        bool connected = false;

        public FormClient()
        {
            InitializeComponent();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            userName = userNameTextBox.Text;
            try
            {
                client = new TcpClient();
                client.Connect(tbHost.Text, int.Parse(tbPort.Text));
                stream = client.GetStream(); // отримуємо поток

                // відправляємо ім'я на сервер
                string message = userName;
                byte[] data = Encoding.Unicode.GetBytes(message);
                stream.Write(data, 0, data.Length);

                connected = true;

                // запускаємо новий поток для отримання даних
                Thread receiveThread = new Thread(new ThreadStart(ReceiveMessage));
                receiveThread.IsBackground = true;
                receiveThread.Start();

                loginButton.Enabled = false;
                logoutButton.Enabled = true;
                sendButton.Enabled = true;
                userNameTextBox.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // отримання повідомлень
        void ReceiveMessage()
        {
            while (connected)
            {
                try
                {
                    byte[] data = new byte[64]; // буфер даних
                    StringBuilder builder = new StringBuilder();
                    int bytes = 0;
                    do
                    {
                        bytes = stream.Read(data, 0, data.Length);
                        builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                    }
                    while (stream.DataAvailable);
                    string message = builder.ToString();

                    // виводимо отримане повідомлення
                    this.Invoke(new MethodInvoker(() =>
                    {
                        string time = DateTime.Now.ToShortTimeString();
                        chatTextBox.Text = time + " " + message + "\r\n" + chatTextBox.Text;
                    }));
                }
                catch
                {
                    if (connected)
                    {
                        MessageBox.Show("Підключення перервано!");
                        Disconnect();
                    }
                    break;
                }
            }
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            try
            {
                string message = messageTextBox.Text;
                byte[] data = Encoding.Unicode.GetBytes(message);
                stream.Write(data, 0, data.Length);

                string time = DateTime.Now.ToShortTimeString();
                chatTextBox.Text = time + " " + userName + ": " + message + "\r\n" + chatTextBox.Text;
                messageTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            Disconnect();
        }

        // збереження логу у текстовий файл
        private void btnSaveLog_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Текстові файли|*.txt";
            sfd.FileName = "chat_log.txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, chatTextBox.Text, Encoding.UTF8);
                MessageBox.Show("Лог збережено");
            }
        }

        private void messageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && sendButton.Enabled)
            {
                sendButton_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        void Disconnect()
        {
            connected = false;
            try { stream.Close(); } catch { }
            try { client.Close(); } catch { }

            if (loginButton.InvokeRequired)
            {
                loginButton.Invoke(new Action(Disconnect));
                return;
            }
            loginButton.Enabled = true;
            logoutButton.Enabled = false;
            sendButton.Enabled = false;
            userNameTextBox.ReadOnly = false;
        }

        private void FormClient_FormClosing(object sender, FormClosingEventArgs e)
        {
            Disconnect();
        }
    }
}
