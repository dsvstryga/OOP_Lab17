namespace TcpChat
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnServer = new System.Windows.Forms.Button();
            this.btnClient = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.Text = "TCP Chat";
            this.ClientSize = new System.Drawing.Size(300, 150);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.lblTitle.Text = "Оберіть режим:";
            this.lblTitle.Location = new System.Drawing.Point(10, 20);
            this.lblTitle.Size = new System.Drawing.Size(280, 20);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnServer.Text = "Сервер";
            this.btnServer.Location = new System.Drawing.Point(30, 60);
            this.btnServer.Size = new System.Drawing.Size(100, 40);
            this.btnServer.Click += new System.EventHandler(this.btnServer_Click);

            this.btnClient.Text = "Клієнт";
            this.btnClient.Location = new System.Drawing.Point(170, 60);
            this.btnClient.Size = new System.Drawing.Size(100, 40);
            this.btnClient.Click += new System.EventHandler(this.btnClient_Click);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
                { this.lblTitle, this.btnServer, this.btnClient });

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnServer;
        private System.Windows.Forms.Button btnClient;
    }
}
