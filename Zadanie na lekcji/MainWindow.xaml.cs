using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;

namespace Sprawdzian
{
    public class TodoItem
    {
        public string Title { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public partial class MainWindow : Window
    {
        public ObservableCollection<TodoItem> Tasks { get; set; } = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void DostosujButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text)) return;

            Tasks.Add(new TodoItem
            {
                Title = TitleTextBox.Text,
                DueDate = DueDateDatePicker.SelectedDate
            });

            TitleTextBox.Clear();
            DueDateDatePicker.SelectedDate = null;
        }
    }
}