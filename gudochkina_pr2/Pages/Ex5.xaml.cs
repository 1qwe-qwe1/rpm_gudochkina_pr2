using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace gudochkina_pr2.Pages
{
    /// <summary>
    /// Логика взаимодействия для Ex5.xaml
    /// </summary>
    public partial class Ex5 : Window
    {
        private int[,] originalArray;
        private int rows = 0;
        private int cols = 0;
        public Ex5()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(rowsTextBox.Text, out rows) || rows <= 0)
                {
                    MessageBox.Show("Введите корректное количество строк (положительное число)");
                    return;
                }

                if (!int.TryParse(colsTextBox.Text, out cols) || cols <= 0)
                {
                    MessageBox.Show("Введите корректное количество столбцов (положительное число)");
                    return;
                }

                originalArray = GenerateRandomArray(rows, cols, -10, 10);

                DisplayArray(originalArray, originalListBox);

                ascendingListBox.Items.Clear();
                descendingListBox.Items.Clear();
                minTextBox.Text = "";
                maxTextBox.Text = "";

                if (originalArray == null)
                {
                    MessageBox.Show("Сначала сгенерируйте массив");
                    return;
                }

                int[] flatArray = FlattenArray(originalArray);

                int[] ascendingSorted = flatArray.OrderBy(x => x).ToArray();
                DisplaySortedArray(ascendingSorted, ascendingListBox, "По возрастанию:");

                int[] descendingSorted = flatArray.OrderByDescending(x => x).ToArray();
                DisplaySortedArray(descendingSorted, descendingListBox, "По убыванию:");

                int min = flatArray.Min();
                int max = flatArray.Max();

                minTextBox.Text = min.ToString();
                maxTextBox.Text = max.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

            
        }

        private int[,] GenerateRandomArray(int rows, int cols, int minValue, int maxValue)
        {
            Random random = new Random();
            int[,] array = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    array[i, j] = random.Next(minValue, maxValue + 1);
                }
            }

            return array;
        }

        private void DisplayArray(int[,] array, ListBox listBox)
        {
            listBox.Items.Clear();

            for (int i = 0; i < array.GetLength(0); i++)
            {
                string row = "";
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    row += $"{array[i, j],4}"; 
                }
                listBox.Items.Add(row);
            }
        }

        private void DisplaySortedArray(int[] array, ListBox listBox, string title)
        {
            listBox.Items.Clear();
            listBox.Items.Add(title);
            listBox.Items.Add(new string('-', 40));

            const int elementsPerLine = 10;
            for (int i = 0; i < array.Length; i += elementsPerLine)
            {
                string line = "";
                int elementsToShow = Math.Min(elementsPerLine, array.Length - i);

                for (int j = 0; j < elementsToShow; j++)
                {
                    line += $"{array[i + j],4}";
                }
                listBox.Items.Add(line);
            }
        }

        private int[] FlattenArray(int[,] array)
        {
            int totalElements = array.GetLength(0) * array.GetLength(1);
            int[] result = new int[totalElements];
            int index = 0;

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    result[index++] = array[i, j];
                }
            }

            return result;
        }

    }
}
