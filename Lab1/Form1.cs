namespace Lab1
{
    public partial class Form1 : Form
    {
        private Random rand = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            string message = "Fel szeretnel menni?";
            this.Top -= 10;
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            MessageBoxIcon icon = MessageBoxIcon.Question;


            DialogResult result = MessageBox.Show(message, "Kerdes", buttons, icon);


            txtResult.Text = result.ToString();
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            string message = "Le szeretnel menni?";
            this.Top += 10;
            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;
            MessageBoxIcon icon = MessageBoxIcon.Warning;
            DialogResult result = MessageBox.Show(message, "Warning", buttons, icon);
            txtResult.Text = result.ToString();
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            string message = "Balra szeretnel menni?";
            this.Left -= 10;
            MessageBoxButtons buttons = MessageBoxButtons.AbortRetryIgnore;
            MessageBoxIcon icon = MessageBoxIcon.Error;
            DialogResult result = MessageBox.Show(message, "Error", buttons, icon);
            txtResult.Text = result.ToString();
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            string message = "Jobbra szeretnel menni?";
            this.Left += 10;
            MessageBoxButtons buttons = MessageBoxButtons.RetryCancel;
            MessageBoxIcon icon = MessageBoxIcon.Information;
            DialogResult result = MessageBox.Show(message, "Information", buttons, icon);
            txtResult.Text = result.ToString();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timerColorChange.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timerColorChange.Stop();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timerColorChange_Tick(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
        }

        private void txtInterval_TextChanged(object sender, EventArgs e)
        {
            int ujInterval;
            if (int.TryParse(txtInterval.Text, out ujInterval) && ujInterval > 0)
            {
                
                timerColorChange.Interval = ujInterval;
            }
        }
    }
}
