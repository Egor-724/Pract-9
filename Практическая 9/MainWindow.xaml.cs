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

namespace Практическая_9
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        List<int> mas = new List<int>();
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnFull_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(tbCol.Text, out int col) && col > 0)
            {
                mas.Clear();
                Random rnd = new Random();

                for (int i = 0; i < col; i++)
                {
                    mas.Add(rnd.Next(-30, 100)); 
                }

                lbList.ItemsSource = null;
                lbList.ItemsSource = mas;
            }
            else
            {
                MessageBox.Show("Введите корректное количество элементов!");
            }
        }

        private void btnSwap_Click(object sender, RoutedEventArgs e)
        {
            if (mas.Count == 0)
            {
                MessageBox.Show("Сначала заполните массив!");
                return;
            }

            int minIndex = mas.IndexOf(mas.Min());
            int maxIndex = mas.IndexOf(mas.Max());

            // Меняем местами элементы
            int temp = mas[minIndex];
            mas[minIndex] = mas[maxIndex];
            mas[maxIndex] = temp;

            lbList.ItemsSource = null;
            lbList.ItemsSource = mas;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            mas.Clear();
            lbList.ItemsSource = null;
            tbCol.Clear();
        }

        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Анисимов Егор\nПрактическая работа №9 -\n" +
                            "Задание: Создать массив в диапазоне [-30;100], найти минимальный и максимальный элементы,обменять их местами.");
        }
    }
}
