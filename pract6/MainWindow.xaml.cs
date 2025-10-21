using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using pract6;

namespace pract6
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private bool ReadTriadsFromTextBoxes(out Time time1, out Time time2)
        {
            if ((Int32.TryParse(tbHourFirst.Text, out int hour1) && ((Int32.TryParse(tbMinuteFirst.Text, out int minute1) &&
                (Int32.TryParse(tbSecondFirst.Text, out int second1) && (Int32.TryParse(tbHourSecond.Text, out int hour2) && ((Int32.TryParse(tbMinuteSecond.Text, out int minute2) &&
                (Int32.TryParse(tbSecondSecond.Text, out int second2))))))))))
            {
                // Проверка диапазонов для первого времени
                if (hour1 < 0 || hour1 > 23)
                {
                    MessageBox.Show("Часы должны быть от 0 до 23", "Ошибка");
                    time1 = null;
                    time2 = null;
                    return false;
                }
                if (minute1 < 0 || minute1 > 59)
                {
                    MessageBox.Show("Минуты должны быть от 0 до 59", "Ошибка");
                    time1 = null;
                    time2 = null;
                    return false;
                }
                if (second1 < 0 || second1 > 59)
                {
                    MessageBox.Show("Секунды должны быть от 0 до 59", "Ошибка");
                    time1 = null;
                    time2 = null;
                    return false;
                }

                // Проверка диапазонов для второго времени
                if (hour2 < 0 || hour2 > 23)
                {
                    MessageBox.Show("Часы должны быть от 0 до 23", "Ошибка");
                    time1 = null;
                    time2 = null;
                    return false;
                }
                if (minute2 < 0 || minute2 > 59)
                {
                    MessageBox.Show("Минуты должны быть от 0 до 59", "Ошибка");
                    time1 = null;
                    time2 = null;
                    return false;
                }
                if (second2 < 0 || second2 > 59)
                {
                    MessageBox.Show("Секунды должны быть от 0 до 59", "Ошибка");
                    time1 = null;
                    time2 = null;
                    return false;
                }

                time1 = new Time(hour1, minute1, second1);
                time2 = new Time(hour2, minute2, second2);
                return true;
            }
            else
            {
                time1 = null;
                time2 = null;
                MessageBox.Show("Проверьте значения");
                return false;
            }
        }

        private void btnCompareTriads_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ReadTriadsFromTextBoxes(out Time time1, out Time time2))
                {
                    string result = "";

                    if (time1 == time2)
                        result = "Времена РАВНЫ";
                    else if (time1 < time2)
                        result = "Время 1 МЕНЬШЕ Времени 2";
                    else
                        result = "Время 1 БОЛЬШЕ Времени 2";

                    MessageBox.Show(result, "Результат сравнения");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения", "Ошибка");
            }
        }
        

        private void miInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №6. \r\nИспользовать класс Triad (тройка нечетных чисел). Определить производный класс Time с полями: час, минута и секунда. Определить полный набор методов сравнения моментов времени. \r\nРаботу выполнила");
        }

        private void miExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnCheckFirst_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                if (ReadTriadsFromTextBoxes(out Time time1, out Time time2)) 
                { 
                    if (time1)
                        MessageBox.Show("Все числа нечетные", "Первая тройка");
                    else
                        MessageBox.Show("Есть четные числа", "Первая тройка");
                }
                    
                
                else
                {
                    MessageBox.Show("Проверьте значения");
                }
            }
            catch
            {
                MessageBox.Show("Ошибка");
            }
        }

        private void btnCheckSecond_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (ReadTriadsFromTextBoxes(out Time time1, out Time time2))
                {
                    if (time2)
                        MessageBox.Show("Все числа нечетные", "Первая тройка");
                    else
                        MessageBox.Show("Есть четные числа", "Первая тройка");
                }


                else
                {
                    MessageBox.Show("Проверьте значения");
                }
            }
            catch
            {
                MessageBox.Show("Ошибка");
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            tbHourFirst.Clear();
            tbHourSecond.Clear();
            tbMinuteFirst.Clear();
            tbMinuteSecond.Clear();
            tbSecondFirst.Clear();
            tbSecondSecond.Clear();
        }

        private void miActions_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}





   