using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для Ex3.xaml
    /// </summary>
    public partial class Ex3 : Window
    {
        public Ex3()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string inputText = inputTextBox.Text.Trim();

            if (string.IsNullOrEmpty(inputText))
            {
                resultTextBox.Text = "Введите массив чисел";
                return;
            }

            try
            {
                int[] array = ParseArray(inputText);

                if (array.Length == 0)
                {
                    resultTextBox.Text = "Массив пуст";
                    return;
                }

                List<int> seriesLengths = FindSeriesLengths(array);

                string result = string.Join(" ", seriesLengths);
                resultTextBox.Text = result;
            }
            catch (Exception ex)
            {
                resultTextBox.Text = $"Ошибка: {ex.Message}";
            }
        }

        private int[] ParseArray(string input)
        {
            string[] parts = Regex.Split(input.Trim(), @"[\s,]+")
                                  .Where(part => !string.IsNullOrEmpty(part))
                                  .ToArray();

            int[] array = new int[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out array[i]))
                {
                    throw new FormatException($"Некорректное число: '{parts[i]}'");
                }
            }

            return array;
        }

        private List<int> FindSeriesLengths(int[] array)
        {
            List<int> lengths = new List<int>();

            if (array.Length == 0)
                return lengths;

            int currentElement = array[0];
            int currentLength = 1;

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] == currentElement)
                {
                    currentLength++;
                }
                else
                {
                    lengths.Add(currentLength);
                    currentElement = array[i];
                    currentLength = 1;
                }
            }

            lengths.Add(currentLength);

            return lengths;
        }


    }
}
