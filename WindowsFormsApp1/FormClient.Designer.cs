namespace TcpChat
{
    partial class FormClient
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.userNameTextBox = new System.Windows.Forms.TextBox();
            this.lblHost = new System.Windows.Forms.Label();
            this.tbHost = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.tbPort = new System.Windows.Forms.TextBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.chatTextBox = new System.Windows.Forms.RichTextBox();
            this.messageTextBox = new System.Windows.Forms.TextBox();
            this.sendButton = new System.Windows.Forms.Button();
            this.btnSaveLog = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.Text = "TCP Клієнт";
            this.ClientSize = new System.Drawing.Size(520, 430);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormClient_FormClosing);

            this.lblName.Text = "Введіть ім'я:";
            this.lblName.Location = new System.Drawing.Point(10, 13);
            this.lblName.Size = new System.Drawing.Size(85, 20);

            this.userNameTextBox.Location = new System.Drawing.Point(100, 10);
            this.userNameTextBox.Size = new System.Drawing.Size(120, 22);

            this.lblHost.Text = "Хост:";
            this.lblHost.Location = new System.Drawing.Point(230, 13);
            this.lblHost.Size = new System.Drawing.Size(38, 20);

            this.tbHost.Text = "127.0.0.1";
            this.tbHost.Location = new System.Drawing.Point(272, 10);
            this.tbHost.Size = new System.Drawing.Size(100, 22);

            this.lblPort.Text = "Порт:";
            this.lblPort.Location = new System.Drawing.Point(380, 13);
            this.lblPort.Size = new System.Drawing.Size(38, 20);

            this.tbPort.Text = "8888";
            this.tbPort.Location = new System.Drawing.Point(420, 10);
            this.tbPort.Size = new System.Drawing.Size(55, 22);

            this.loginButton.Text = "Вхід";
            this.loginButton.Location = new System.Drawing.Point(10, 40);
            this.loginButton.Size = new System.Drawing.Size(80, 26);
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);

            this.logoutButton.Text = "Вихід";
            this.logoutButton.Location = new System.Drawing.Point(100, 40);
            this.logoutButton.Size = new System.Drawing.Size(80, 26);
            this.logoutButton.Enabled = false;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);

            this.btnSaveLog.Text = "Зберегти лог";
            this.btnSaveLog.Location = new System.Drawing.Point(190, 40);
            this.btnSaveLog.Size = new System.Drawing.Size(100, 26);
            this.btnSaveLog.Click += new System.EventHandler(this.btnSaveLog_Click);

            this.chatTextBox.Location = new System.Drawing.Point(10, 75);
            this.chatTextBox.Size = new System.Drawing.Size(495, 300);
            this.chatTextBox.ReadOnly = true;
            this.chatTextBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            this.messageTextBox.Location = new System.Drawing.Point(10, 383);
            this.messageTextBox.Size = new System.Drawing.Size(390, 22);
            this.messageTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.messageTextBox_KeyDown);

            this.sendButton.Text = "Відправити";
            this.sendButton.Location = new System.Drawing.Point(408, 381);
            this.sendButton.Size = new System.Drawing.Size(97, 26);
            this.sendButton.Enabled = false;
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblName, this.userNameTextBox,
                this.lblHost, this.tbHost,
                this.lblPort, this.tbPort,
                this.loginButton, this.logoutButton, this.btnSaveLog,
                this.chatTextBox,
                this.messageTextBox, this.sendButton
            });

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox userNameTextBox;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox tbHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox tbPort;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.RichTextBox chatTextBox;
        private System.Windows.Forms.TextBox messageTextBox;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.Button btnSaveLog;
    }
}
