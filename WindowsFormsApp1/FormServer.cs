using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace TcpChat
{
    public partial class FormServer : Form
    {
        static ServerObject server;
        static Thread listenThread;

        public FormServer()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(tbPort.Text);
                server = new ServerObject(AddMessage);
                listenThread = new Thread(() => server.Listen(port));
                listenThread.IsBackground = true;
                listenThread.Start();
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            server.Disconnect();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }

        // збереження логу у текстовий файл
        private void btnSaveLog_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Текстові файли|*.txt";
            sfd.FileName = "server_log.txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, chatTextBox.Text, Encoding.UTF8);
                MessageBox.Show("Лог збережено");
            }
        }

        private void AddMessage(string message)
        {
            if (chatTextBox.InvokeRequired)
            {
                chatTextBox.Invoke(new Action<string>(AddMessage), message);
                return;
            }
            string time = DateTime.Now.ToShortTimeString();
            chatTextBox.Text = time + " " + message + "\r\n" + chatTextBox.Text;
        }

        private void FormServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (server != null)
                server.Disconnect();
        }
    }
}
