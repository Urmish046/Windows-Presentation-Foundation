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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp3
{
    public class Person
    {
        public string Name { get; set; } = string.Empty;
        public int ID { get; set; } = 0;
        public int Age { get; set; }
    }


    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MenList.Items.Add(new Person() { Name = "John", ID = 1, Age = 25 });
            MenList.Items.Add(new Person() { Name = "Alice", ID = 2, Age = 30 });
            MenList.Items.Add(new Person() { Name = "Bob", ID = 3, Age = 22 });
        }
    }
}
