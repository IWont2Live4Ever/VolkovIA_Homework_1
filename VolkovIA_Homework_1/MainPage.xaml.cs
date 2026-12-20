namespace VolkovIA_Homework_1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            VisitDatePicker.MinimumDate = DateTime.Today;
            VisitDatePicker.MaximumDate = DateTime.Today.AddDays(30);
            VisitDatePicker.Date = DateTime.Today.AddDays(1);
        }

        private void OnGuestMinusClicked(object sender, EventArgs e)
        {
            if (GuestsStepper.Value > GuestsStepper.Minimum)
                GuestsStepper.Value -= GuestsStepper.Increment;
        }

        private void OnGuestPlusClicked(object sender, EventArgs e)
        {
            if (GuestsStepper.Value < GuestsStepper.Maximum)
                GuestsStepper.Value += GuestsStepper.Increment;
        }

        private void OnSaveClicked(object sender, EventArgs e)
        {
            DisplayAlert("Сохранено", "Черновик анкеты сохранён.", "ОК");
        }

        private void OnSendClicked(object sender, EventArgs e)
        {
            var name = NameEntry.Text?.Trim() ?? "";
            var email = EmailEntry.Text?.Trim() ?? "";

            if (name.Length == 0)
            {
                ResultCard.IsVisible = false;
                DisplayAlert("Ошибка", "Заполни обязательное поле «Имя».", "ОК");
                NameEntry.Focus();
                return;
            }

            if (email.Length < 3 || !email.Contains('@'))
            {
                ResultCard.IsVisible = false;
                DisplayAlert("Ошибка", "Проверь обязательное поле «Email».", "ОК");
                EmailEntry.Focus();
                return;
            }

            var level = LevelJunior.IsChecked ? "Junior"
                      : LevelMiddle.IsChecked ? "Middle"
                      : LevelSenior.IsChecked ? "Senior"
                      : "не выбран";

            var section = SectionPicker.SelectedIndex > 0
                ? SectionPicker.SelectedItem?.ToString() ?? "не выбрана"
                : "не выбрана";

            var guests = GuestsCheck.IsChecked ? GuestsStepper.Value.ToString("0") : "0";

            var questionText = QuestionEditor.Text?.Trim() ?? "";
            var question = QuestionSwitch.IsToggled && questionText.Length > 0 ? questionText : "—";

            ResultLabel.Text =
                $"Имя: {name}\n" +
                $"Email: {email}\n" +
                $"Согласие на обработку данных: {(ConsentCheck.IsChecked ? "да" : "нет")}\n" +
                $"Дата митапа: {VisitDatePicker.Date:dd.MM.yyyy}\n" +
                $"Секция: {section}\n" +
                $"Уровень: {level}\n" +
                $"Приду с гостями: {(GuestsCheck.IsChecked ? "да" : "нет")}\n" +
                $"Гостей: {guests}\n" +
                $"Вопрос спикеру: {question}";

            ResultLabel.IsVisible = true;
            ResultCard.IsVisible = true;
        }
    }
}