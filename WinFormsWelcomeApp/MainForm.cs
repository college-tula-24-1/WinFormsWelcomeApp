namespace WinFormsWelcomeApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            //this.Text = "Мое приложение";
            //this.BackColor = Color.Aqua;
            //this.Width = 300;
            //this.Height = 200;
        }

        private void buttonGoToSecond_Click(object sender, EventArgs e)
        {
            SecondForm secondForm = new SecondForm(this);
            secondForm.ShowDialog();
        }

        private void buttonGoToSecond_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button button)
                button.BackColor = Color.Yellow;
        }

        private void buttonGoToSecond_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button button)
                button.BackColor = SystemColors.ControlDark;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Button button = new Button();
            button.BackColor = SystemColors.ControlDark;
            button.Text = "Hello";
            button.Location = new Point(10, 10);
            this.Controls.Add(button);
        }
    }
}
