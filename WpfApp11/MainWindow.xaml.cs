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

namespace WpfApp11
{
        public partial class MainWindow : Window
        {
            List<Car> cars;

            public MainWindow()
            {
                InitializeComponent();
                LoadCars();
                carGrid.ItemsSource = cars;
            }

            private void LoadCars()
            {
                cars = new List<Car>()
            {
                new Car("Mazda", 2018, "אדום", false, 5, 2, 75000),
                new Car("Ferrari", 2022, "אדום", true, 2, 1, 900000),
                new Car("Toyota", 2021, "לבן", false, 7, 3, 120000),
                new Car("Porsche", 2023, "שחור", true, 2, 1, 850000),
                new Car("Kia", 2019, "כחול", false, 5, 2, 95000),
                new Car("Audi", 2020, "אדום", true, 4, 2, 200000)
            };
            }

            private void BtnA_Click(object sender, RoutedEventArgs e)
            {
                txtResult.Text = $"א. כמות כל הרכבים: {cars.Count}";
            }

            private void BtnB_Click(object sender, RoutedEventArgs e)
            {
                txtResult.Text = $"ב. כמות רכבי ספורט: {cars.Count(c => c.IsSport)}";
            }

            private void BtnC_Click(object sender, RoutedEventArgs e)
            {
                var after2020 = cars.Where(c => c.Year > 2020).ToList();
                txtResult.Text = $"ג. רכבים אחרי 2020: {after2020.Count}";
            }

            private void BtnD_Click(object sender, RoutedEventArgs e)
            {
                bool any = cars.Any(c => c.Seats > 6);
                txtResult.Text = $"ד. האם יש רכב עם יותר מ-6 מושבים? {any}";
            }

            private void BtnE_Click(object sender, RoutedEventArgs e)
            {
                bool any = cars.Any(c => c.Seats > 6 && c.Hand <= 3);
                txtResult.Text = $"ה. האם יש רכב עם יותר מ-6 מושבים ויד 3 ומטה? {any}";
            }

            private void BtnF_Click(object sender, RoutedEventArgs e)
            {
                double avg = cars.Average(c => c.Price);
                txtResult.Text = $"ו. ממוצע מחירי כל הרכבים: {avg}";
            }

            private void BtnG_Click(object sender, RoutedEventArgs e)
            {
                var red = cars.Where(c => c.Color == "אדום");
                double avg = red.Any() ? red.Average(c => c.Price) : 0;
                txtResult.Text = $"ז. ממוצע מחירי הרכבים האדומים: {avg}";
            }

            private void BtnH_Click(object sender, RoutedEventArgs e)
            {
                double max = cars.Max(c => c.Price);
                txtResult.Text = $"ח. המחיר המקסימלי לרכב: {max}";
            }

            private void BtnI_Click(object sender, RoutedEventArgs e)
            {
                double max = cars.Where(c => c.IsSport).Max(c => c.Price);
                txtResult.Text = $"ט. המחיר המקסימלי לרכב ספורט: {max}";
            }

            private void BtnJ_Click(object sender, RoutedEventArgs e)
            {
                double max = cars.Where(c => c.IsSport && c.Hand == 1).Max(c => c.Price);
                txtResult.Text = $"י. המחיר המקסימלי לרכב ספורט יד ראשונה: {max}";
            }

            private void BtnK_Click(object sender, RoutedEventArgs e)
            {
                var byPrice = cars.OrderBy(c => c.Price).ToList();
                var byYear = cars.OrderBy(c => c.Year).ToList();
                txtResult.Text = $"יא. הרשימה מויינת לפי מחיר ותאריך ייצור (רק דוגמה, לא שינינו תצוגה)";
            }
        }

        public class Car
        {
            public string Name { get; set; }
            public int Year { get; set; }
            public string Color { get; set; }
            public bool IsSport { get; set; }
            public int Seats { get; set; }
            public int Hand { get; set; }
            public double Price { get; set; }

            public Car(string name, int year, string color, bool isSport, int seats, int hand, double price)
            {
                Name = name;
                Year = year;
                Color = color;
                IsSport = isSport;
                Seats = seats;
                Hand = hand;
                Price = price;
            }
        }
    }
