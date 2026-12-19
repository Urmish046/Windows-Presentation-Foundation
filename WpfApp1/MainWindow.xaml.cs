
using System.Windows;
using System.Windows.Controls;
namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void handle_check_rb1(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
     
            if(rb.Name == "rb1")
            {
                tb1.Text = "You are: "+rb.Content+" "+ txb3.Text;
            }
            else if (rb.Name == "rb2")
            {
                tb1.Text = "You are: "+rb.Content+" "+ txb3.Text;
            }
        }

        private void handle_check_rb3(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if(rb.Name == "rb3")
            {
                tb2.Text = "You are: "+rb.Content+" "+ txb3.Text;
            }
            else if (rb.Name == "rb4")
            {
                tb2.Text = "You are: "+rb.Content+" "+ txb3.Text;
            }
            else if (rb.Name == "rb5")
            {
                tb2.Text = "You are: "+rb.Content+" "+ txb3.Text;
            }
        }

        private void txb3_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(rb1.IsChecked == true)
            {
                tb1.Text = "You are: " + rb1.Content + " " + txb3.Text;
            }
            else if (rb2.IsChecked == true)
            {
                tb1.Text = "You are: " + rb2.Content + " " + txb3.Text;
            }
        }

        //private void handle_check_cb1(object sender, RoutedEventArgs e)
        //{
        //    CheckBox cb = sender as CheckBox;
        //    if(cb.Name == "cb1")
        //    {
        //        tb1.Text = "cb1 is checked";
        //    }

        //}

        //private void handle_uncheck_cb1(object sender, RoutedEventArgs e)
        //{
        //    CheckBox cb = sender as CheckBox;
        //    if (cb.Name == "cb1")
        //    {
        //        tb1.Text = "cb1 is unchecked";
        //    }
        //}

        //private void handle_check_cb2(object sender, RoutedEventArgs e)
        //{
        //    CheckBox cb = sender as CheckBox;
        //    if (cb.Name == "cb2")
        //    {
        //        tb2.Text = "cb2 is checked";
        //    }
        //}

        //private void handle_uncheck_cb2(object sender, RoutedEventArgs e)
        //{
        //    CheckBox cb = sender as CheckBox;
        //    if (cb.Name == "cb2")
        //    {
        //        tb2.Text = "cb2 is unchecked";
        //    }
        //}

        //private void handle_thrid_state(object sender, RoutedEventArgs e)
        //{
        //    CheckBox cb = sender as CheckBox;
        //    if (cb.Name == "cb2")
        //    {
        //        tb2.Text = "cb2 is in third state";
        //    }
        //}
    }
}