using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace pr8_Validate_Laptev
{
    public partial class FormAdd : Window
    {
        private ObservableCollection<Training> _trainings;
        private Training _originalTraining;

        public Training CurrentTraining { get; set; }
        public string TypeForm { get; set; }
        public string[] TrainingTypes { get; set; }

        public FormAdd(ObservableCollection<Training> trainings, Training training = null)
        {
            _trainings = trainings;
            _originalTraining = training;
            TrainingTypes = new string[] { "Силовая", "Кардио", "Функциональная", "Интервальная", "Восстановительная" };

            if (training == null)
            {
                TypeForm = "Добавление";
                CurrentTraining = new Training();
            }
            else
            {
                TypeForm = "Редактирование";
                CurrentTraining = new Training();
                CurrentTraining.DateTraining = training.DateTraining;
                CurrentTraining.TypeTraining = training.TypeTraining;
                CurrentTraining.TimeTraining = training.TimeTraining;
                CurrentTraining.Load = training.Load;
                CurrentTraining.Description = training.Description;
            }

            InitializeComponent();
            DataContext = this;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(datePicker) || Validation.GetHasError(typeComboBox) || Validation.GetHasError(timeTextBox) || Validation.GetHasError(loadTextBox))
            {
                MessageBox.Show("Исправьте ошибки в полях перед сохранением");
                return;
            }

            if (datePicker.SelectedDate == null || CurrentTraining.TypeTraining == "" || CurrentTraining.TimeTraining <= 0 || CurrentTraining.Load == "")
            {
                MessageBox.Show("Заполните все обязательные поля");
                return;
            }

            if (_originalTraining == null)
            {
                _trainings.Add(CurrentTraining);
            }
            else
            {
                _originalTraining.DateTraining = CurrentTraining.DateTraining;
                _originalTraining.TypeTraining = CurrentTraining.TypeTraining;
                _originalTraining.TimeTraining = CurrentTraining.TimeTraining;
                _originalTraining.Load = CurrentTraining.Load;
                _originalTraining.Description = CurrentTraining.Description;
            }

            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
