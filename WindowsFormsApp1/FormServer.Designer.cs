namespace TcpChat
{
    partial class FormServer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblPort = new System.Windows.Forms.Label();
            this.tbPort = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnSaveLog = new System.Windows.Forms.Button();
            this.chatTextBox = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();

            this.Text = "TCP Сервер";
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormServer_FormClosing);

            this.lblPort.Text = "Порт:";
            this.lblPort.Location = new System.Drawing.Point(10, 14);
            this.lblPort.Size = new System.Drawing.Size(40, 20);

            this.tbPort.Text = "8888";
            this.tbPort.Location = new System.Drawing.Point(55, 11);
            this.tbPort.Size = new System.Drawing.Size(80, 22);

            this.btnStart.Text = "Запустити";
            this.btnStart.Location = new System.Drawing.Point(145, 9);
            this.btnStart.Size = new System.Drawing.Size(90, 26);
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            this.btnStop.Text = "Зупинити";
            this.btnStop.Location = new System.Drawing.Point(245, 9);
            this.btnStop.Size = new System.Drawing.Size(90, 26);
            this.btnStop.Enabled = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            this.btnSaveLog.Text = "Зберегти лог";
            this.btnSaveLog.Location = new System.Drawing.Point(345, 9);
            this.btnSaveLog.Size = new System.Drawing.Size(100, 26);
            this.btnSaveLog.Click += new System.EventHandler(this.btnSaveLog_Click);

            this.chatTextBox.Location = new System.Drawing.Point(10, 45);
            this.chatTextBox.Size = new System.Drawing.Size(475, 340);
            this.chatTextBox.ReadOnly = true;
            this.chatTextBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblPort, this.tbPort,
                this.btnStart, this.btnStop, this.btnSaveLog,
                this.chatTextBox
            });

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox tbPort;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnSaveLog;
        private System.Windows.Forms.RichTextBox chatTextBox;
    }
}
