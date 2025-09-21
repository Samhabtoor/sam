using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            label1.Text = "سام عبدالله علي صالح لعرم حيدرة حبتور";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            label2.Text = " IT المستوى الثاني - التخصص";

        }

        private void label3_Click(object sender, EventArgs e)
        {
            label3.Text = " العام الدراسي 2025/2026م";
        }
    }
}
