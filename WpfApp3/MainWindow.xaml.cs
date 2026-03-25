using System.Windows;
using WpfApp3;
using WpfApp3;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new ComponentSelectionPage());
        }

        private void BtnSelectComponents_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ComponentSelectionPage());
            StatusText.Text = "Страница выбора компонентов";
        }

        private void BtnSavedAssemblies_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SavedAssembliesPage());
            StatusText.Text = "Страница сохранённых сборок";
        }
    }
}