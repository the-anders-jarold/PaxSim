using PaxTrmSimLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PaxSim
{
    public partial class ConfigWin : Form
    {
        public ConfigWin()
        {
            InitializeComponent();
        }
        private TrmConfiguration simConfiguration = new TrmConfiguration();

        private void ConfigWin_Load(object sender, EventArgs e)
        {

        }

        private void TerminalIPBox_TextChanged(object sender, EventArgs e)
        {

        }

        public TrmConfiguration TrmConfiguration
        {
            get
            {
                simConfiguration.EcrIpAddress = ECRIPBox.Text;
                simConfiguration.EcrPort = int.Parse(ECRPort.Text);
                simConfiguration.TerminalIpAddress = ECRIPBox.Text == "127.0.0.1" ? ECRIPBox.Text :
                                                                                TerminalIPBox.Text;
                simConfiguration.TerminalPort = int.Parse(TerminalPortBox.Text);
                return simConfiguration;
            }
            set
            {
                simConfiguration = value;
                ECRIPBox.Text = simConfiguration.EcrIpAddress;
                ECRPort.Text = simConfiguration.EcrPort.ToString();

                TerminalIPBox.Text = ECRIPBox.Text == "127.0.0.1" ? simConfiguration.EcrIpAddress : simConfiguration.TerminalIpAddress;
                TerminalPortBox.Text = simConfiguration.TerminalPort.ToString();

            }
        }
    }
}
