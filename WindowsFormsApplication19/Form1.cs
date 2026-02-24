using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication19
{
    public partial class Form1 : Form
    {
        bool isstart = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnstart_MouseClick(object sender, MouseEventArgs e)
        {
            isstart = true;
            lbltime.Text = "0";
            timer1.Enabled = true;
        }

        private void Form1_MouseEnter(object sender, EventArgs e)
        {
            if (isstart == true)
            {
                Console.Beep(1500, 500);
                MessageBox.Show("شما بازنده اید");
                timer1.Enabled = false;
                isstart = false;
            }

        }

        private void btnend_MouseEnter(object sender, EventArgs e)
        {
            if (isstart == true)
            {
                MessageBox.Show("شما برنده اید");
                timer1.Enabled = false;
                this.Close();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbltime.Text = (int.Parse(lbltime.Text) + 1).ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
