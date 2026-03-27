using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr15
{
    public partial class Form1 : Form
    {
        Item item = new Item();

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string word = textBox1.Text;
            int page = (int)numericUpDown1.Value;

            for (int i = 0; i < item.words.Count; i++)
            {
                if (item.words[i] == word)
                {
                    if (item.pages[i].Count >= 10)
                    {
                        MessageBox.Show("Максимуми 10 страницы");
                        return;
                    }

                    item.pages[i].Add(page);
                    MessageBox.Show("Страница добавлена");
                    return;
                }
            }

            List<int> newPages = new List<int>();
            newPages.Add(page);

            item.Add(word, newPages);
            MessageBox.Show("Слово добавлено");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            item.Load(textBox2.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            item.Print();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            item.Find(textBox1.Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            item.Delete(textBox1.Text);
        }
    }
}
