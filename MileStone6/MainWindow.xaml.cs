using Microsoft.Win32;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;

namespace MileStone6Presenter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, ViewInterface
    {
        private Presenter _presenter;
        private string _databasePath = "";
        private Color[] ColorScheme = { Colors.LightSteelBlue, Colors.IndianRed, Colors.PaleGreen };

        public MainWindow()
        {
            InitializeComponent();
            while (_databasePath == "")
            {
                // First time setup logic
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Title = "Choose or create a database file";
                dialog.Filter = "Database files (*.db)|*.db";
                dialog.FileName = "MyCalendar.db";

                bool? result = dialog.ShowDialog();
                if (result == true)
                {
                    _databasePath = dialog.FileName;

                    MessageBox.Show("File selected: " + _databasePath);
                }
                else
                {
                    MessageBox.Show("You must select a file to continue.");
                }
            }
            _presenter = new Presenter(this, _databasePath);

            PrimaryColor.Fill = new SolidColorBrush(ColorScheme[0]);
            SecondaryColor.Fill = new SolidColorBrush(ColorScheme[1]);
            ComplementaryColor.Fill = new SolidColorBrush(ColorScheme[2]);

            Page.Background = new SolidColorBrush(ColorScheme[0]);
            AddEventButton.Background = new SolidColorBrush(ColorScheme[1]);
            AddCategoryButton.Background = new SolidColorBrush(ColorScheme[1]);
            ViewCalendarButton.Background = new SolidColorBrush(ColorScheme[2]);

        }
        public MainWindow(Color[] colorScheme, string? databasepath = "")
        {
            InitializeComponent();
            _databasePath = databasepath;
            ColorScheme = colorScheme;
            while (_databasePath == "")
            {
                // First time setup logic
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Title = "Choose or create a database file";
                dialog.Filter = "Database files (*.db)|*.db";
                dialog.FileName = "MyCalendar.db";

                bool? result = dialog.ShowDialog();
                if (result == true)
                {
                    _databasePath = dialog.FileName;

                    MessageBox.Show("File selected: " + _databasePath);
                }
                else
                {
                    MessageBox.Show("You must select a file to continue.");
                }
            }
            _presenter = new Presenter(this, _databasePath);

            //fill in color indicators
            Page.Background = new SolidColorBrush(ColorScheme[0]);
            AddEventButton.Background = new SolidColorBrush(ColorScheme[1]);
            AddCategoryButton.Background = new SolidColorBrush(ColorScheme[1]);
            ViewCalendarButton.Background = new SolidColorBrush(ColorScheme[2]);

            PrimaryColor.Fill = new SolidColorBrush(ColorScheme[0]);
            SecondaryColor.Fill = new SolidColorBrush(ColorScheme[1]);
            ComplementaryColor.Fill = new SolidColorBrush(ColorScheme[2]);
        }

        private void ToLeaveButton_Clicked(object sender, RoutedEventArgs e)
        {
            AskToLeave();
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

        // Closing & Navigation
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
            MessageBox.Show("You have unsaved changes.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ToAddCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            // Fixed: Removed duplicate variable declaration from merge
            AddCategory w = new AddCategory(null, _presenter, _databasePath, ColorScheme);
            w.Show();
            this.Close();
        }

        private void ToAddEventButton_Click(object sender, RoutedEventArgs e)
        {
            AddEvent w = new AddEvent(null, _presenter, _databasePath, ColorScheme);
            w.Show();
            this.Close();
        }

        private void ToViewCalendarButton_Click(object sender, RoutedEventArgs e)
        {
            CalendarData w = new CalendarData(_presenter, _databasePath, ColorScheme);
            w.Show();
            this.Close();
        }

        private void PrimaryColorInput_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            try
            {
                ColorScheme[0] = (Color)ColorConverter.ConvertFromString(PrimaryColorInput.Text);
                PrimaryColor.Fill = new SolidColorBrush(ColorScheme[0]);

                Page.Background = new SolidColorBrush(ColorScheme[0]);

                PatternSelector.SelectedIndex = -1; // Reset pattern selector to avoid confusion
            }
            catch
            {
                Debug.WriteLine("Invalid/Incomplete color input for primary color.");
            }
        }

        private void SecondaryColorInput_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            try
            {
                ColorScheme[1] = (Color)ColorConverter.ConvertFromString(SecondaryColorInput.Text);
                SecondaryColor.Fill = new SolidColorBrush(ColorScheme[1]);

                AddEventButton.Background = new SolidColorBrush(ColorScheme[1]);
                AddCategoryButton.Background = new SolidColorBrush(ColorScheme[1]);

                PatternSelector.SelectedIndex = -1; // Reset pattern selector to avoid confusion
            }
            catch
            {
                Debug.WriteLine("Invalid/Incomplete color input for secondary color.");
            }
        }

        private void ComplementaryColorInput_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            try
            {
                ColorScheme[2] = (Color)ColorConverter.ConvertFromString(ComplementaryColorInput.Text);
                ComplementaryColor.Fill = new SolidColorBrush(ColorScheme[2]);

                ViewCalendarButton.Background = new SolidColorBrush(ColorScheme[2]);

                PatternSelector.SelectedIndex = -1; // Reset pattern selector to avoid confusion
            }
            catch
            {
                Debug.WriteLine("Invalid/Incomplete color input for complementary color.");
            }
        }

        private void OptionsButton_Click(object sender, RoutedEventArgs e)
        {
            if (OptionsPanel.Visibility == Visibility.Visible)
            {
                OptionsPanel.Visibility = Visibility.Hidden;
            }
            else
            {
                OptionsPanel.Visibility = Visibility.Visible;
            }
        }

        private void SetTheme()
        {
            PrimaryColor.Fill = new SolidColorBrush(ColorScheme[0]);
            SecondaryColor.Fill = new SolidColorBrush(ColorScheme[1]);
            ComplementaryColor.Fill = new SolidColorBrush(ColorScheme[2]);

            Page.Background = new SolidColorBrush(ColorScheme[0]);
            AddEventButton.Background = new SolidColorBrush(ColorScheme[1]);
            AddCategoryButton.Background = new SolidColorBrush(ColorScheme[1]);
            ViewCalendarButton.Background = new SolidColorBrush(ColorScheme[2]);
        }

        private void PatternSelector_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            switch (PatternSelector.SelectedIndex)
            {
                case 0: // Default
                    ColorScheme = [Colors.LightSteelBlue, Colors.IndianRed, Colors.LightGreen];
                    SetTheme();
                    break;

                case 1: // Light
                    ColorScheme = [Colors.White, Colors.SteelBlue, Colors.IndianRed];
                    SetTheme();
                    break;
                
                case 2: // Dark
                    ColorScheme = [ Colors.Black, Colors.DarkSlateBlue, Colors.Tan ];
                    SetTheme();
                    break;
                
                case 3: // LeBeau
                    ColorScheme = [ Colors.Black, Colors.Violet, Colors.SaddleBrown];
                    SetTheme();
                    break;
                
                default:
                    return; // No change if invalid index
            }
        }
    }
}