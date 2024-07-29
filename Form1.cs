using NLog.LayoutRenderers.Wrappers;
using PaxTrmSimLib;
namespace PaxSim
{
    public partial class Form1 : Form, IUpdateDisplay
    {
        ITerminal? terminal;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            terminal = Terminal.Create();
            terminal.DisplayCallback = this;
            terminal.Start();
        }
        public void UpdateDisplay(string text)
        {
            if (Display.InvokeRequired)
            {
                Action updateDisplay = delegate { UpdateDisplay(text); };
                Display.Invoke(updateDisplay);
            }
            else
            {
                Display.Clear();
                Display.SelectionAlignment = HorizontalAlignment.Center;
                text.Replace(",",Environment.NewLine);
                Display.AppendText(text);
            }
        }

        private async void ICCBtn_Click(object sender, EventArgs e)
        {
            if (ICCBtn.Text == "Insert Card")
            {
                ICCBtn.Text = "Pull Card";
                await terminal?.UserActionInsertCard();
            }
            else
            {
                ICCBtn.Text = "Insert Card";
                await terminal?.UserActionRemoveCard();
            }
        }

        private async void NFCBtn_Click(object sender, EventArgs e)
        {
            await terminal?.UserActionTapCard();
        }

        private async void PINBtn_Click(object sender, EventArgs e)
        {
            await terminal?.UserActionEnterPin();
        }
        private async void GreenBtn_Click(object sender, EventArgs e)
        {
            await terminal?.UserActionGreenButton();
        }
        private async void RedBtn_Click(object sender, EventArgs e)
        {
            terminal?.UserActionRedButton();
        }
    }
}
