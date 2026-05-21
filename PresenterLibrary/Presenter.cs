using Calendar;
namespace MileStone6Presenter
{

    public class Presenter
    {
        private readonly ViewInterface _view;
        private HomeCalendar _calendar;

        private List<string> _typenames;
        /// <summary>
        /// Creates a presenter and initializes the calendar database.
        /// </summary>
        /// <param name="v">The view that interacts with the user.</param>
        /// <param name="databasePath">The database file name (not currently used directly).</param>
        /// <remarks>
        /// Creates a local "dbFiles" folder if it does not exist and stores the database inside it.
        /// </remarks>


        public Presenter(ViewInterface v, string databasePath)
        {
            _view = v;

            string folder = "dbFiles";

            Directory.CreateDirectory(folder);

            string fullPath = folder + "\\TestDBFile.db";
            _calendar = new HomeCalendar(fullPath);

            _typenames = new List<string>();


        }


        //========================
        // CATEGORY
        //========================
        /// <summary>
        /// Adds a new category to the calendar.
        /// </summary>
        /// <param name="description">The description of the category.</param>
        /// <param name="type">The category type index.</param>
        /// <remarks>
        /// Validates input before adding.
        /// If a duplicate exists, it does not create a new one but still behaves as success (for testing).
        /// </remarks>

        public void AddCategory(string description, int type)
        {
            if (string.IsNullOrEmpty(description))

            {
                _view.ShowError("Description cannot be void");
                return;
            }


            if (type == -1)
            {
                _view.ShowError("Choose a type");
                return;
            }

            _calendar.categories.Add(description, (Category.CategoryType)type + 1);
            _view.ShowMessage("Category added");
            _view.ResetFields();
        }

        /// <summary>
        /// Deletes a category from the calendar.
        /// </summary>
        /// <param name="id">The ID of the category to delete.</param>

        public void RemoveCategory(int id)
        {
            _calendar.categories.Delete(id);
        }

        /// <summary>
        /// Gets all category names from the calendar.
        /// </summary>
        /// <returns>A list of category descriptions.</returns>

        public List<string> GetCategoryTypeNames()
        {
            _typenames.Clear();
            foreach (string type in Enum.GetNames<Category.CategoryType>())
            {
                _typenames.Add(type);
            }
            return _typenames;
        }

        /// <summary>
        /// Gets all category descriptions.
        /// </summary>
        /// <returns>The list of category names.</returns>
        /// <remarks>
        /// Used to populate dropdown lists in the view.
        /// </remarks>
        public List<Category> GetCategoryNames()
        {
            return _calendar.categories.List();
        }

        //========================
        // EVENT
        //========================

        /// <summary>
        /// gets a filtered list of events to dispay in the view
        /// </summary>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// List<Event> list = p.GetEventsList(MinDate.SelectedDate, MaxDate.SelectedDate, CategorySelector.SelectedIndex + 1);        
        /// ]]>
        /// </code>
        /// </example>
        /// <param name="MinDate">The minimum date for filtering events.</param>
        /// <param name="MaxDate">The maximum date for filtering events.</param>
        /// <param name="SeekedCategoryName">The category ID to filter events by.</param>
        /// <returns>A list of events that match the specified criteria.</returns>
        public List<Event> GetEventsList(DateTime? MinDate, DateTime? MaxDate, int SeekedCategoryName = -1)
        {
            List<Event> allEvents = _calendar.events.List();
            if (MinDate is not null)
            {
                if (MaxDate is not null && MinDate > MaxDate)
                {
                    _view.ShowError("Minimum Date cannot be greater than maximum");
                    return allEvents;
                }

                allEvents.RemoveAll(ev => ev.StartDateTime < MinDate);
            }
            if (MaxDate is not null)
            {
                allEvents.RemoveAll(ev => ev.StartDateTime > MaxDate);
            }

            if (SeekedCategoryName != 0)
            {
                allEvents.RemoveAll(ev => ev.Category != SeekedCategoryName);
            }

            return allEvents;

        }

        /// <summary>
        /// Adds a new event to the calendar.
        /// </summary>
        /// <param name="startingTime">The start date and time of the event.</param>
        /// <param name="categoryID">The selected category index.</param>
        /// <param name="durationInMinutes">The event duration in minutes.</param>
        /// <param name="details">The event description.</param>
        /// <remarks>
        /// Validates all inputs before sending data to the model.
        /// Displays success or error messages through the view.
        /// </remarks>
        /// <example>
        /// <![CDATA[
        /// p.AddEvent(DateTime.Now, 1, "30", "Meeting");
        /// ]]>
        /// </example>
        public void AddEvent(DateTime startingTime, int categoryID, string durationInMinutes, string details)
        {
            if (string.IsNullOrEmpty(details))
            {
                _view.ShowError("Details cannot be empty");
                return;
            }

            if (categoryID == -1)
            {
                _view.ShowError("Choose a category");
                return;
            }

            // Note: DateTime is a value type, so it can't be null.
            // If needed, check against a default value instead:
            if (startingTime == default(DateTime))
            {
                _view.ShowError("Date cannot be empty");
                return;
            }

            if (!int.TryParse(durationInMinutes, out int duration))
            {
                _view.ShowError("Duration must be a valid integer");
                return;
            }

            _calendar.events.Add(startingTime, categoryID + 1, duration, details);

            _view.ShowMessage($"{details} event has been added");
            _view.ResetFields();
        }

        /// <summary>
        /// Deletes an event from the calendar.
        /// </summary>
        /// <param name="id">The ID of the event to delete.</param>
        public void RemoveEvent(int id)
        {
            _calendar.events.Delete(id);
        }

        /// <summary>
        /// Requests the view to confirm leaving the application.
        /// </summary>
        public void Leaving()
        {
            _view.AskToLeave();
        }


        /// <summary>
        /// Closes the database connection.
        /// </summary>
        /// <remarks>
        /// Used for testing purposes.
        /// </remarks>
        public void CloseCalendar()
        {
            _calendar.CloseDB();
        }
    }
}
