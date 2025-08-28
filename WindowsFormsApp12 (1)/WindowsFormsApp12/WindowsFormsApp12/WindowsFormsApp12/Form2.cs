using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp12
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            this.Hide();
            f1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            
            if (comboBox1.SelectedIndex == -1 || textBox1.TextLength == 0)
            {
                MessageBox.Show("Please type a name and choose the amount of hours to play");
            }
            else
            {
                listBox1.Items.Add(textBox1.Text + "-" + comboBox1.SelectedItem.ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Nothing is selected");
            }

            else
            {


                DialogResult result = MessageBox.Show("Are you sure you want to remove this? ", "Remove", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    listBox1.Items.Remove(listBox1.SelectedItem);
                    MessageBox.Show("Removed");


                }


            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a game");
            }
            else
            {
                FileStream crr = new FileStream("games.txt", FileMode.Append, FileAccess.Write);
                StreamWriter wrt = new StreamWriter(crr);
                wrt.WriteLine(listBox1.SelectedItem.ToString());
                wrt.Close();
                MessageBox.Show("The game has been added");

            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void userControl11_Load(object sender, EventArgs e)
        {
            userControl11.Text = $"{DateTime.Now.ToShortDateString()}" + "  " + $"{DateTime.Now.ToLongTimeString()}";
        }
    }
}
