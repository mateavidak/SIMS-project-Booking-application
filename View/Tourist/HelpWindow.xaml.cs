using System.Windows;

// IMPORTANT: Adjust this namespace if you placed the file elsewhere
namespace BookingApp.View.Tourist.Help
{
    public partial class HelpWindow : Window
    {
        public HelpWindow(string viewName, string helpText)
        {
            InitializeComponent();

            // Set the dynamic title and content
            TitleTextBlock.Text = $"{FormatViewName(viewName)}";
            HelpContentTextBlock.Text = helpText;
        }

        private string FormatViewName(string viewName)
        {
            // Remove "View" and format for better readability (e.g., TourSearchView -> Tour Search)
            string formattedName = viewName.Replace("View", "").Replace("ViewModel", "");
            // Add spacing between camel-cased words (e.g., TourRequest -> Tour Request)
            return System.Text.RegularExpressions.Regex.Replace(formattedName, "([A-Z])", " $1").Trim();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}