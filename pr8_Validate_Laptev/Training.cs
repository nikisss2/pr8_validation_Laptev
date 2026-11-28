using System;
using System.ComponentModel;

namespace pr8_Validate_Laptev
{
    public class Training : INotifyPropertyChanged
    {
        private DateTime dateTraining = DateTime.Today;
        private string typeTraining = "";
        private int timeTraining = 0;
        private string load = "";
        private string description = "";

        public DateTime DateTraining
        {
            get { return dateTraining; }
            set
            {
                dateTraining = value;
                OnPropertyChanged("DateTraining");
            }
        }

        public string TypeTraining
        {
            get { return typeTraining; }
            set
            {
                typeTraining = value;
                OnPropertyChanged("TypeTraining");
            }
        }

        public int TimeTraining
        {
            get { return timeTraining; }
            set
            {
                timeTraining = value;
                OnPropertyChanged("TimeTraining");
                OnPropertyChanged("TimeInHours");
            }
        }

        public string TimeInHours
        {
            get
            {
                double hours = timeTraining / 60.0;
                return Math.Round(hours, 2).ToString() + " ч.";
            }
        }

        public string Load
        {
            get { return load; }
            set
            {
                load = value;
                OnPropertyChanged("Load");
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                OnPropertyChanged("Description");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
            }
        }
    }
}
