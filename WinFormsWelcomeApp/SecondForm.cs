using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsWelcomeApp
{
    public partial class SecondForm : Form
    {
        Form? mainForm = null;
        public SecondForm()
        {
            InitializeComponent();
        }

        public SecondForm(Form mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        private void buttonRedColor_Click(object sender, EventArgs e)
        {
            //this.BackColor = Color.Red;
            mainForm!.BackColor = Color.Red;
        }

        private void buttonBlueColor_Click(object sender, EventArgs e)
        {
            //this.BackColor= Color.Blue;
            mainForm!.BackColor= Color.Blue;
        }
    }
}
