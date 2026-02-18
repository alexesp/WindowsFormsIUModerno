using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsIUModerno
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Made protected virtual so tests can invoke/override behavior.
        protected virtual void button1_Click(object sender, EventArgs e)
        {
            ShowMessage("hola alex");
        }

        protected virtual void button4_Click(object sender, EventArgs e)
        {
            ShowMessage("hola alex");
        }

        // Extracted message display to a protected virtual method to make it testable.
        protected virtual void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }
    }
}
