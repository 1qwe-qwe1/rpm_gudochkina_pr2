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
    /// Логика взаимодействия для Ex1.xaml
    /// </summary>
    public partial class Ex1 : Window
    {
        public Ex1()
        {
            InitializeComponent();
        }

       

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0))
            {
                e.Handled = true;
                return;
            }

            TextBox textBox = sender as TextBox;
            if (textBox != null && textBox.Text.Length >= 6)
            {
                e.Handled = true;
            }
        }


        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string input = TextBox.Text.Trim();


            if (input.Length != 6)
            {
                TextBlock.Text = "Ответ: Число должно содержать ровно 6 цифр!";
                return;
            }


            try
            {
                int[] digits = new int[6];
                for (int i = 0; i < 6; i++)
                {
                    digits[i] = int.Parse(input[i].ToString());
                }

                int sumFirstThree = digits[0] + digits[1] + digits[2];
                int sumLastThree = digits[3] + digits[4] + digits[5];

                if (sumFirstThree == sumLastThree)
                {
                    TextBlock.Text = $"Ответ: Да! Суммы равны ({sumFirstThree})";
                }
                else
                {
                    TextBlock.Text = $"Ответ: Нет. Суммы разные ({sumFirstThree} ≠ {sumLastThree})";
                }
            }
            catch (Exception ex)
            {
                TextBlock.Text = $"Ответ: Ошибка обработки: {ex.Message}";
            }
        }
    }
}
