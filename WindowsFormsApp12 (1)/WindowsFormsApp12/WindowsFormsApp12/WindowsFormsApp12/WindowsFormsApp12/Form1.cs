using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace WindowsFormsApp12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           Form2 f2 = new Form2();
            this.Hide();
            f2.Show();

            FileStream crr = new FileStream("games.txt", FileMode.Append, FileAccess.Write);
            StreamWriter wrt = new StreamWriter(crr);
            wrt.WriteLine(textBox1.ToString());
            wrt.WriteLine(dateTimePicker1.ToString());
            wrt.WriteLine(radioButton1.ToString());
            wrt.WriteLine(radioButton2.ToString());
            wrt.WriteLine(textBox2.ToString());
            wrt.Close();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void userControl11_Load(object sender, EventArgs e)
        {
            userControl11.Text = $"{DateTime.Now.ToShortDateString()}" + "  " + $"{DateTime.Now.ToLongTimeString()}";
        }
    }
}
