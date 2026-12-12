using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MileStone6Presenter
{
    /// <summary>
    /// Interaction logic for AddEvent.xaml
    /// </summary>
    public partial class AddEvent : Window, ViewInterface
    {
        private string defaultDate = DateTime.Today.ToString("dd-MM-yyyy");
        private string _databasePath;
        private Presenter p;
        public CalendarData sourceDisplayWindow = null;
        Color[] _colorScheme = new Color[3];


        public AddEvent(CalendarData sourceEventWindow, Presenter presFromEvents, string databasePath, Color[] colorScheme)
        {
            InitializeComponent();
            _databasePath = databasePath;
            _colorScheme = colorScheme;
            p = presFromEvents;

            if (sourceEventWindow != null)
            {
                this.sourceDisplayWindow = sourceEventWindow;
                // Safely disable button if it exists in XAML
                if (sourceDisplayWindow != null) CloseButton.IsEnabled = false;
            }

            eventCategory.ItemsSource = p.GetCategoryNames();
            eventCategory.DisplayMemberPath = "Description";

            // Set default date picker value
            eventDate.SelectedDate = DateTime.ParseExact(defaultDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

            EventGrid.Background = new SolidColorBrush(colorScheme[0]);
            Panel.Background = new SolidColorBrush(colorScheme[1]);
            Submit.Background = new SolidColorBrush(colorScheme[2]);
        }

        public void ShowMessage(string message)
        {
            ErrorBox.Text = message;
        }

        public void ShowError(string message)
        {
            ErrorBox.Text = message;
            // Optional: ErrorBox.Foreground = System.Windows.Media.Brushes.Red;
        }

        // Close() is already provided by the Window base class

        public void DisplayCurrentFile(string fileName)
        {
            this.Title = "Current file: " + fileName;
        }

        public void GetFileName()
        {
            // Implementation logic if needed
        }

        public void GetFolderName()
        {
            // Implementation logic if needed
        }

        public void OpenFileExplorer()
        {
            Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Database files (*.db)|*.db";

            if (dialog.ShowDialog() == true)
            {
                // Logic to handle the file path would go here
            }
        }

        public void LoadLastUsedFile()
        {
            // Implementation logic if needed
        }

        public int GetRepeatDays()
        {
            // Defaulting to 1 day as per previous logic; 
            // you might want to link this to a UI TextBox later
            return 1;
        }

        public void ResetFields()
        {
            eventDetails.Text = string.Empty;
            eventDuration.Text = string.Empty;
            eventCategory.SelectedIndex = -1;
            eventDate.SelectedDate = DateTime.ParseExact(defaultDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
        }

        public void AskToLeave()
        {
            MessageBoxResult result = MessageBox.Show("Would you like to leave?", "Exit", MessageBoxButton.OKCancel);
            if (result == MessageBoxResult.OK)
            {
                this.Close();
            }
        }

        public void ConfirmUnsavedChanges()
        {
            MessageBoxResult result = MessageBox.Show("You have unsaved changes. Proceed anyway?", "Unsaved Changes", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }

        private void CancelButton_CLicked(object sender, RoutedEventArgs e)
        {
            if (sourceDisplayWindow == null)
            {
                MainWindow mw = new MainWindow(_colorScheme, _databasePath);
                mw.Show();
                this.Close();
            }
            else
            {
                sourceDisplayWindow.Show();
                sourceDisplayWindow.ReturnToDisplayWindow(p);
                this.Close();
            }

        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (eventDate.SelectedDate.HasValue && eventCategory.SelectedIndex >= 0 && !string.IsNullOrEmpty(eventDuration.Text) && !string.IsNullOrEmpty(eventDetails.Text))
            {
                string FullDate = $"{eventDate.Text.Trim()} {TimeBox.Text.Trim()}";
                if (FullDate[0] != '1') FullDate = "0" + FullDate;
                if (!DateTime.TryParseExact(FullDate, "MM/dd/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime submittedDate))
                {
                    ShowError("Please provide proper date and time format.");
                    return;
                }
                else
                {
                    p.AddEvent(submittedDate, eventCategory.SelectedIndex, eventDuration.Text, eventDetails.Text);
                }
            }
            else
            {
                ShowError("Please fill out all fields.");
            }
        }

        private void ToLeaveButton_Clicked(object sender, RoutedEventArgs e)
        {
            p.Leaving();
        }

        private void ConveniantAddCatButton_Click(object sender, RoutedEventArgs e)
        {
            EventGrid.IsHitTestVisible = false;
            AddCategory w = new AddCategory(this, p, _databasePath, _colorScheme);
            w.Show();
        }

        public void ReturnToEventsWindow(Presenter presfromCat)
        {
            this.p = presfromCat;
            EventGrid.IsHitTestVisible = true;
            eventCategory.ItemsSource = p.GetCategoryNames();
        }

        private void TextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (TimeBox.Text.Length == 0)
            {
                TimePlaceholder.Visibility = Visibility.Visible;
            }
            else if (TimeBox.Text.Length == 1)
            {
                TimePlaceholder.Visibility = Visibility.Hidden;
            }
        }
    }
}