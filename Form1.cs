using NLog.LayoutRenderers.Wrappers;
using PaxTrmSimLib;
using PaxTrmSimLib.Nexo;
using PaxTrmSimLib.Nexo.NexoTypes;
namespace PaxSim
{
    public partial class Form1 : Form, ITerminalCallbacks
    {
        ITerminal? terminal;
        UICurrentInputRequest? CurrentInputRequest;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var DialogResult = MessageBox.Show(this, " This Terminal Simulator is meant to simulate a PAX terminal " +
                "from Swedbank Pay, and its implementation of nexo Retailer v3.1 protocol. " +
                "The aim is to make it easier to do some of the neccessary tests but also to make it possible " +
                "to start integration development without the the real terminal. " +
                "It is however, not an exact copy but the basics are there and the simulator may be" +
                "improved along the way.",
                "Pax Terminal Simulator", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            terminal = Terminal.Create();
            Text = $"Version: {terminal.Version}";
            terminal.POIID = new POIID("SIMPOIID");
            foreach (string s in terminal.GetAvailableTestCases())
            {
                TestCases.Items.Add(s);
            }
            TestCases.SelectedIndex = TestCases.Items.IndexOf(terminal.CurrentTestCase.ToString());
            TestCases.SelectedIndexChanged += (s, e) =>
            {
                terminal.CurrentTestCase = (TestResponse)Enum.Parse(typeof(TestResponse), TestCases.Text);
            };
            terminal.TerminalCallbacks = this;

            if (terminal.Start())
            {
                FormClosing += (s, e) => { terminal.Stop(); };
            }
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

                Display.AppendText(text.Replace("|", Environment.NewLine));
                TestCases.SelectedIndex = TestCases.Items.IndexOf(terminal.CurrentTestCase.ToString());
            }
        }
        public void RequestInput(InputDataType inputDataType, IInputResponseCallback InputResponseCallback)
        {
            CurrentInputRequest = CurrentInputRequest ?? new UICurrentInputRequest()
            {
                InputDataType = inputDataType,
                Callback = InputResponseCallback,
            };
            if (CurrentInputRequest.InputDataType.InputCommand == InputCommands.DigitString.ToString())
            {
                FocusDisplay();
            }
        }
        private void FocusDisplay()
        {
            if (Display.InvokeRequired)
            {
                Action focusDisplay = delegate { FocusDisplay(); };
                Display.Invoke(focusDisplay);
            }
            else
            {
                Application.OpenForms[this.Name].Focus();
                Display.Focus();
            }
        }
        public void UpdateTestCase()
        {
            if (TestCases.InvokeRequired)
            {
                Action testCaseUpdate = delegate { UpdateTestCase(); };
                TestCases.Invoke(testCaseUpdate);
            }
            else
            {
                TestCases.SelectedIndex = TestCases.Items.IndexOf(terminal.CurrentTestCase.ToString());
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
            if (CurrentInputRequest != null)
            {
                CurrentInputRequest.GreenButton(Display.Lines);
                CurrentInputRequest = null;
            }
            else
            {
                await terminal?.UserActionGreenButton();
            }
        }
        private async void RedBtn_Click(object sender, EventArgs e)
        {
            if (CurrentInputRequest != null)
            {
                CurrentInputRequest.RedButton();
                CurrentInputRequest = null;
            }
            else
            {
                terminal?.UserActionRedButton();
            }
        }

        private void YellowBtn_Click(object sender, EventArgs e)
        {
            if (CurrentInputRequest == null)
            {
                terminal?.UserActionYellowButton();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_DoubleClick(object sender, EventArgs e)
        {
            var configWin = new ConfigWin()
            {
                TrmConfiguration = terminal.Configuration
            };
            configWin.StartPosition = FormStartPosition.CenterParent;
            if (configWin.ShowDialog() == DialogResult.OK)
            {
                terminal.Configuration = configWin.TrmConfiguration;

            }
            configWin.Close();
            configWin.Dispose();
        }
    }
}
