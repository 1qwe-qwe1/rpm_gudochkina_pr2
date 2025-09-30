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
    /// Логика взаимодействия для Ex4.xaml
    /// </summary>
    public partial class Ex4 : Window
    {
        public Ex4()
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

                int maxNegativeIndex = FindMaxNegativeIndex(array);
                int minPositiveIndex = FindMinPositiveIndex(array);

                string info = "";

                if (maxNegativeIndex == -1 && minPositiveIndex == -1)
                {
                    info = "В массиве нет отрицательных и положительных элементов";
                }
                else if (maxNegativeIndex == -1)
                {
                    info = $"В массиве нет отрицательных элементов. Минимальный положительный: {array[minPositiveIndex]} на позиции {minPositiveIndex + 1}";
                }
                else if (minPositiveIndex == -1)
                {
                    info = $"В массиве нет положительных элементов. Максимальный по модулю отрицательный: {array[maxNegativeIndex]} на позиции {maxNegativeIndex + 1}";
                }
                else
                {
                    info = $"Первый элемент: {array[maxNegativeIndex]} на позиции {maxNegativeIndex + 1}, " +
                           $"Второй элемент: {array[minPositiveIndex]} на позиции {minPositiveIndex + 1}";

                    SwapElements(array, maxNegativeIndex, minPositiveIndex);
                }

                string result = string.Join(" ", array);
                resultTextBox.Text = $"{info}\nРезультат: {result}";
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
        private int FindMaxNegativeIndex(int[] array)
        {
            int maxNegativeIndex = -1;
            int maxNegativeValue = int.MinValue;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < 0) 
                {
                    int absValue = Math.Abs(array[i]);
                    if (maxNegativeIndex == -1 || absValue > Math.Abs(maxNegativeValue))
                    {
                        maxNegativeIndex = i;
                        maxNegativeValue = array[i];
                    }
                }
            }

            return maxNegativeIndex;
        }

        private int FindMinPositiveIndex(int[] array)
        {
            int minPositiveIndex = -1;
            int minPositiveValue = int.MaxValue;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > 0) 
                {
                    if (minPositiveIndex == -1 || array[i] < minPositiveValue)
                    {
                        minPositiveIndex = i;
                        minPositiveValue = array[i];
                    }
                }
            }

            return minPositiveIndex;
        }

        private void SwapElements(int[] array, int index1, int index2)
        {
            int temp = array[index1];
            array[index1] = array[index2];
            array[index2] = temp;
        }

        private void inputTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0) && e.Text != " " && e.Text != "," && e.Text != "-")
            {
                e.Handled = true;
            }
        }
    }
}
