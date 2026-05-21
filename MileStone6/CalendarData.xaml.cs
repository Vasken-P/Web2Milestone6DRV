using Calendar;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace MileStone6Presenter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class CalendarData : Window, ViewInterface
    {
        private Presenter p;
        private string _databasePath;
        Color[] _colorScheme = new Color[3];

        public CalendarData(Presenter presenter, string databasePath, Color[] colorScheme)
        {           
            InitializeComponent();

            _databasePath = databasePath;
            _colorScheme = colorScheme;
            p = presenter;

            CategorySelector.ItemsSource = p.GetCategoryNames();
            CategorySelector.DisplayMemberPath = "Description";
            CategorySelector.SelectedIndex = -1;

            SetUpDataGrid();
            DisplayGrid.Background = new SolidColorBrush(colorScheme[0]);
            DataPanel.Background = new SolidColorBrush(colorScheme[1]);
            FilterPanel.Background = new SolidColorBrush(colorScheme[1]);
            DataPanel.Background = new SolidColorBrush(colorScheme[1]);
            SummaryPanel.Background = new SolidColorBrush(colorScheme[1]);
            NewEventButton.Background = new SolidColorBrush(colorScheme[2]);
        }

        private void ToAddEventButton_Click(object sender, RoutedEventArgs e)
        {
            AddEvent w = new AddEvent(this, p, _databasePath, _colorScheme);
            w.Show();
            this.Close();
        }

        private void ToLeaveButton_Clicked(object sender, RoutedEventArgs e)
        {
            p.Leaving();
        }
        // Closing & Navigation
        public void AskToLeave()
        {
            MessageBoxResult result = MessageBox.Show("Would you like to leave?", "Exit", MessageBoxButton.OKCancel);
            if (result == MessageBoxResult.OK)
            {
                this.Close();
                return;
            }
        }

        // General
        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        new public void Close() // 'new' to clarify we are implementing the interface method
        {
            base.Close();
        }

        // File/Startup
        public void DisplayCurrentFile(string fileName)
        {
            this.Title = "Current file: " + fileName;
        }

        public void GetFileName()
        {
            if (!string.IsNullOrEmpty(_databasePath))
                System.IO.Path.GetFileName(_databasePath);
        }

        public void GetFolderName()
        {
            if (!string.IsNullOrEmpty(_databasePath))
                System.IO.Path.GetDirectoryName(_databasePath);
        }

        public void OpenFileExplorer()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Database files (*.db)|*.db";

            if (dialog.ShowDialog() == true)
            {
                _databasePath = dialog.FileName;
            }
        }

        public void LoadLastUsedFile()
        {
            // Placeholder for persistence logic
        }

        // Add Event Specifics
        public int GetRepeatDays()
        {
            return 0; // Not applicable for MainWindow
        }

        public void ResetFields()
        {
            // No fields to reset on MainWindow
        }

        public void ConfirmUnsavedChanges()
        {
            MessageBox.Show("You have unsaved changes.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public void ConveniantAddEventButton_Click(object sender, RoutedEventArgs e)
        {
            DisplayGrid.IsHitTestVisible = false;
            AddEvent w = new AddEvent(this, p, _databasePath, _colorScheme);
            w.Show();
        }

        private void CancelButton_CLicked(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow(_colorScheme, _databasePath);
            mw.Show();
            this.Close();
        }
        public void ReturnToDisplayWindow(Presenter presfromCat)
        {
            this.p = presfromCat;
            DisplayGrid.IsHitTestVisible = true;
            SetUpDataGrid();
        }

        public void SetUpDataGrid()
        {
            List<Event> list = p.GetEventsList(MinDate.SelectedDate, MaxDate.SelectedDate, CategorySelector.SelectedIndex + 1);
            if (list.Count == 0)
                ShowMessage("No events remaining");

            EventDataGrid.Columns.Clear();
            EventDataGrid.ItemsSource = list;

            var CategoryCol = new DataGridTextColumn();                             // Create a text column object 
            CategoryCol.Header = "Category";
            CategoryCol.Binding = new Binding("Category");                          // Bind to an object propery         
            CategoryCol.Width = new DataGridLength(1, DataGridLengthUnitType.Star); // Set column width to fill available space
            EventDataGrid.Columns.Add(CategoryCol);                                 // Add the defined column to the DataGrid

            var startDateCol = new DataGridTextColumn();                            // Create a text column object 
            startDateCol.Header = "Start Date";
            startDateCol.Binding = new Binding("StartDateTime");                    // Bind to an object propery         
            startDateCol.Binding.StringFormat = "MM/dd/yyyy";
            startDateCol.Width = new DataGridLength(1, DataGridLengthUnitType.Star);// Set column width to fill available space
            EventDataGrid.Columns.Add(startDateCol);                                // Add the defined column to the DataGrid

            var startTimeCol = new DataGridTextColumn();                            // Create a text column object 
            startTimeCol.Header = "Start Time";
            startTimeCol.Binding = new Binding("StartDateTime");                    // Bind to an object propery         
            startTimeCol.Binding.StringFormat = "0:H:mm:ss";
            startTimeCol.Width = new DataGridLength(1, DataGridLengthUnitType.Star);// Set column width to fill available space
            EventDataGrid.Columns.Add(startTimeCol);                                // Add the defined column to the DataGrid

            var DurationInMinsCol = new DataGridTextColumn();                       // Create a text column object 
            DurationInMinsCol.Header = "Duration";
            DurationInMinsCol.Binding = new Binding("DurationInMinutes");           // Bind to an object propery         
            DurationInMinsCol.Width = new DataGridLength(1, DataGridLengthUnitType.Star); // Set column width to fill available space
            EventDataGrid.Columns.Add(DurationInMinsCol);                           // Add the defined column to the DataGrid

            var BusyTimeCol = new DataGridTextColumn();                             // Create a text column object 
            BusyTimeCol.Header = "Busy Time";
            BusyTimeCol.Binding = new Binding("DurationInMinutes");                 // Bind to an object propery         
            BusyTimeCol.Width = new DataGridLength(1, DataGridLengthUnitType.Star); // Set column width to fill available space
            EventDataGrid.Columns.Add(BusyTimeCol);                                 // Add the defined column to the DataGrid

            var DetailsCol = new DataGridTextColumn();                              // Create a text column object 
            DetailsCol.Header = "Details";
            DetailsCol.Binding = new Binding("Details");                            // Bind to an object propery         
            DetailsCol.Width = new DataGridLength(1, DataGridLengthUnitType.Star);  // Set column width to fill available space
            EventDataGrid.Columns.Add(DetailsCol);                                  // Add the defined column to the DataGrid

            Style rightAligned = new Style();
            rightAligned.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right));

            CategoryCol.CellStyle = rightAligned;
            startDateCol.CellStyle = rightAligned;
            startTimeCol.CellStyle = rightAligned;
            DurationInMinsCol.CellStyle = rightAligned;
            BusyTimeCol.CellStyle = rightAligned;
            DetailsCol.CellStyle = rightAligned;
        }

        private void CategoryFilteerToggle_Checked(object sender, RoutedEventArgs e)
        {
            CategorySelector.IsEnabled = true;
        }
        private void CategoryFilteerToggle_Unchecked(object sender, RoutedEventArgs e)
        {
            CategorySelector.IsEnabled = false;
            CategorySelector.SelectedIndex = -1;
            SetUpDataGrid();
        }
        private void CategorySelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SetUpDataGrid();
        }
        private void MinDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            SetUpDataGrid();
        }
        private void MaxDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            SetUpDataGrid();
        }
    }
}