using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace pr15
{
    class Item
    {
        public List<string> words = new List<string>();
        public List<List<int>> pages = new List<List<int>>();

        //------------------------------------------

        public void Add(string word, List<int> pageList)
        {
            if (pageList.Count == 0 || pageList.Count > 10)
            {
                MessageBox.Show("Должно быть от 1 до 10 страниц");
                return;
            }

            words.Add(word);
            pages.Add(new List<int>());
            foreach (int el in pageList)
            {
                pages[pages.Count - 1].Add(el);
            }
        }

        public void Load(string path)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден");
                return;
            }

            string[] lines = File.ReadAllLines(path);

            foreach(string line in lines)
            {
                string[] parts = line.Split(' ');

                string word = parts[0];
                List<int> pageList = new List<int>();

                for (int i = 1; i < parts.Length; i++)
                {
                    try
                    {
                        int num = int.Parse(parts[i]);
                        pageList.Add(num);
                    }
                    catch { };
                }

                Add(word, pageList);
            }

            MessageBox.Show("Файл загружен");
        }

        public void Print()
        {
            string str = "";
            for (int i = 0; i < words.Count; i++)
            {
                str += $"{words[i]} ";
            }

            MessageBox.Show($"{str}");
        }

        public void Find(string word)
        {
            string str = "Страницы:\n";

            for (int i = 0; i < words.Count; i++)
            {
                if (words[i] == word)
                {
                    for (int j = 0; j < pages[i].Count; j++)
                    {
                        str += pages[i][j] + " ";
                    }
                    MessageBox.Show($"{str}");
                    return;
                }
            }
        }

        public void Delete(string word)
        {
            for (int i = 0; i < words.Count; i++)
            {
                if (words[i] == word)
                {
                    words.RemoveAt(i);
                    pages.RemoveAt(i);

                    MessageBox.Show("Удалено");
                    return;
                }
            }

            MessageBox.Show("Слово не найдено");
        }
    }
}
