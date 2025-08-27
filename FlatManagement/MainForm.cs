using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlatManagement
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        UserControl1 f1= new UserControl1();
        dashboard  f2= new dashboard();
        private void button1_Click(object sender, EventArgs e)
        {
            f1.Visible = true;
            f2.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            f1.Visible = false;
            f2.Visible = true;
        }
    }
}
