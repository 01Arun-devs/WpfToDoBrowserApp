using System.Windows;
using System.Windows.Controls;

namespace WpfToDoBrowserApp
{
    public partial class Page1 : Page
    {
        public Page1()
        {
            InitializeComponent();
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                TaskList.Items.Add(TaskInput.Text);
                TaskInput.Text = "";
            }
        }
    }
}
