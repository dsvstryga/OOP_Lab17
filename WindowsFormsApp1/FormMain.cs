using System;
using System.Windows.Forms;

namespace TcpChat
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnServer_Click(object sender, EventArgs e)
        {
            new FormServer().Show();
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            new FormClient().Show();
        }
    }
}
