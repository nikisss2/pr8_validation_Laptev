using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace pr8_Validate_Laptev
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private ObservableCollection<Training> trainings = new ObservableCollection<Training>();
        private Training selectedTraining;

        public ObservableCollection<Training> Trainings
        {
            get { return trainings; }
            set
            {
                trainings = value;
                OnPropertyChanged("Trainings");
            }
        }

        public Training SelectedTraining
        {
            get { return selectedTraining; }
            set
            {
                selectedTraining = value;
                OnPropertyChanged("SelectedTraining");
            }
        }

        public int CountTraining
        {
            get { return trainings.Count; }
        }

        public string TotalHoursText
        {
            get
            {
                int totalMinutes = 0;
                foreach (Training item in trainings)
                {
                    totalMinutes = totalMinutes + item.TimeTraining;
                }
                double hours = totalMinutes / 60.0;
                return Math.Round(hours, 2).ToString() + " ч.";
            }
        }

        public MainWindow()
        {
            LoadFromFile();

            InitializeComponent();
            DataContext = this;
        }

        private void addBtn_Click(object sender, RoutedEventArgs e)
        {
            FormAdd form = new FormAdd(Trainings);
            form.ShowDialog();
            SaveToFile();
            OnPropertyChanged("CountTraining");
            OnPropertyChanged("TotalHoursText");
        }

        private void changeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTraining == null)
            {
                MessageBox.Show("Выберите тренировку для изменения");
                return;
            }

            EditSelectedTraining();
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedTraining == null)
            {
                return;
            }

            EditSelectedTraining();
        }

        private void EditSelectedTraining()
        {
            FormAdd form = new FormAdd(Trainings, SelectedTraining);
            form.ShowDialog();
            SaveToFile();
            OnPropertyChanged("CountTraining");
            OnPropertyChanged("TotalHoursText");
        }

        private void deleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTraining == null)
            {
                MessageBox.Show("Выберите тренировку для удаления");
                return;
            }

            Trainings.Remove(SelectedTraining);
            SaveToFile();
            OnPropertyChanged("CountTraining");
            OnPropertyChanged("TotalHoursText");
            MessageBox.Show("Тренировка удалена");
        }

        public void SaveToFile()
        {
            List<string> lines = new List<string>();
            foreach (Training item in Trainings)
            {
                string loadText = "";
                if (item.Load != null)
                {
                    loadText = item.Load.Replace(",", " ").Replace("\r", " ").Replace("\n", " ");
                }
                string desc = "";
                if (item.Description != null)
                {
                    desc = item.Description.Replace(",", " ").Replace("\r", " ").Replace("\n", " ");
                }
                string line = item.DateTraining.ToString("yyyy-MM-dd") + "," + item.TypeTraining + "," + item.TimeTraining + "," + loadText + "," + desc;
                lines.Add(line);
            }
            File.WriteAllLines("trainings.txt", lines);
        }

        public void LoadFromFile()
        {
            if (File.Exists("trainings.txt") == false)
            {
                return;
            }

            string[] lines = File.ReadAllLines("trainings.txt");
            foreach (string line in lines)
            {
                if (line == "")
                {
                    continue;
                }

                string[] parts = line.Split(',');
                if (parts.Length >= 4)
                {
                    try
                    {
                        Training item = new Training();
                        item.DateTraining = Convert.ToDateTime(parts[0]);
                        item.TypeTraining = parts[1];
                        item.TimeTraining = Convert.ToInt32(parts[2]);
                        item.Load = parts[3];
                        if (parts.Length >= 5)
                        {
                            item.Description = parts[4];
                        }
                        Trainings.Add(item);
                    }
                    catch
                    {
                    }
                }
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
