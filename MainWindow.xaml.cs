using System;
using System.Windows;
using System.Windows.Threading;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;
using HidLibrary;

namespace Calls_by_hours
{
    public partial class MainWindow : Window
    {
        private RelayController _relayController;
        private DispatcherTimer _timerBasic;
        private DispatcherTimer _timerHoliday;
        private DispatcherTimer _timerCustom;
        bool status = true;


        public MainWindow()
        {
            InitializeComponent();
            InitializeData();

            _timerBasic = new DispatcherTimer();
            _timerBasic.Interval = TimeSpan.FromSeconds(30);
            _timerBasic.Tick += Timer_Tick_Basic;

            _timerHoliday = new DispatcherTimer();
            _timerHoliday.Interval = TimeSpan.FromSeconds(30);
            _timerHoliday.Tick += Timer_Tick_Holiday;

            _timerCustom = new DispatcherTimer();
            _timerCustom.Interval = TimeSpan.FromSeconds(30);
            _timerCustom.Tick += Timer_Tick_Custom;

            HidDevice device = HidDevices.Enumerate(0x1234, 0x5678).FirstOrDefault();
            if (device != null)
            {
                _relayController = new RelayController(device);
                device.OpenDevice();
                _relayController.OpenAllRelaysForFiveSeconds();
            }
            

        }


        private void InitializeData()
        {
            listBoxBasic.Items.Add("12:23");


            listBoxHoliday.Items.Add("15:03");

        }



        private void CheckBoxBasic_Checked(object sender, RoutedEventArgs e)
        {
            if (listBoxBasic.SelectedItem != null)
            {
                MessageBox.Show($"Basic rate selected: {listBoxBasic.SelectedItem}");
            }
        }

        private void CheckBoxHoliday_Checked(object sender, RoutedEventArgs e)
        {
            if (listBoxHoliday.SelectedItem != null)
            {
                MessageBox.Show($"Holiday rate selected: {listBoxHoliday.SelectedItem}");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string hour = textBoxShift1Hour.Text.ToString();
            string min = textBoxShift1Minute.Text.ToString();
            if ((hour != null || min != null) & (hour.Length >= 1 ||min.Length >= 1))
                listBoxlistShift1.Items.Add($"{hour}:{min}");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string hour = textBoxShift2Hour.Text.ToString();
            string min = textBoxShift2Minute.Text.ToString();
            if ((hour != null || min != null) & (hour.Length >= 1 ||min.Length >= 1))
                listBoxlistShift2.Items.Add($"{hour}:{min}");
        }

        private void textBoxShift1Hour_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!int.TryParse(textBoxShift1Hour.Text, out int hour) || hour < 0 || hour > 24)
            {
                //textBoxShift1Hour.Text = "0";
            }
        }

        private void textBoxShift1Hour_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);

            if (!string.IsNullOrEmpty(textBoxShift1Hour.Text) && int.TryParse(textBoxShift1Hour.Text + e.Text, out int newValue))
            {
                if (newValue > 24)
                {
                    e.Handled = true;
                }
            }
        }

        private void textBoxShift1Minute_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!int.TryParse(textBoxShift1Minute.Text, out int hour) || hour < 0 || hour > 24)
            {
                //textBoxShift1Minute.Text = "0";
            }
        }

        private void textBoxShift1Minute_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);

            if (!string.IsNullOrEmpty(textBoxShift1Minute.Text) && int.TryParse(textBoxShift1Minute.Text + e.Text, out int newValue))
            {
                if (newValue > 59)
                {
                    e.Handled = true;
                }
            }
        }

        private void textBoxShift2Hour_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!int.TryParse(textBoxShift2Hour.Text, out int hour) || hour < 0 || hour > 24)
            {
                //textBoxShift1Hour.Text = "0";
            }
        }

        private void textBoxShift2Hour_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);

            if (!string.IsNullOrEmpty(textBoxShift2Hour.Text) && int.TryParse(textBoxShift2Hour.Text + e.Text, out int newValue))
            {
                if (newValue > 24)
                {
                    e.Handled = true;
                }
            }
        }

        private void textBoxShift2Minute_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!int.TryParse(textBoxShift2Minute.Text, out int hour) || hour < 0 || hour > 24)
            {
                //textBoxShift2Minute.Text = "0";
            }
        }

        private void textBoxShift2Minute_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);

            if (!string.IsNullOrEmpty(textBoxShift2Minute.Text) && int.TryParse(textBoxShift2Minute.Text + e.Text, out int newValue))
            {
                if (newValue > 59)
                {
                    e.Handled = true;
                }
            }
        }

        private void checkBoxCustom_Checked(object sender, RoutedEventArgs e)
        {
            
            checkBoxBasic.IsEnabled = false;
            checkBoxHoliday.IsEnabled = false;
            
            if ((listBoxlistShift1.Items.Count == 0 || listBoxlistShift2.Items.Count == 0) && status)
            {
                status = false;
                MessageBox.Show("Нету данных для первой или 2 смены!");
                checkBoxCustom.IsChecked = false;
                checkBoxBasic.IsEnabled = true;
                checkBoxHoliday.IsEnabled = true;
                
            }                
            else
                _timerCustom.Start();
            status = true;
        }

        private void checkBoxCustom_Unchecked(object sender, RoutedEventArgs e)
        {
            checkBoxBasic.IsEnabled = true;
            checkBoxHoliday.IsEnabled = true;
            _timerCustom.Stop();
        }

        private void Timer_Tick_Custom(object sender, EventArgs e)
        {
            string currentTime = DateTime.Now.ToString("HH:mm");
            foreach (var item in listBoxlistShift1.Items)
            {
                if (item.ToString() == currentTime)
                {
                    run(); 
                }
            }
            foreach (var item in listBoxlistShift2.Items)
            {
                if (item.ToString() == currentTime)
                {
                    run();
                }
            }
        }

        private void checkBoxBasic_Checked(object sender, RoutedEventArgs e)
        {           
            checkBoxHoliday.IsEnabled = false;
            checkBoxCustom.IsEnabled = false;
            _timerBasic.Start();
        }

        private void checkBoxBasic_Unchecked(object sender, RoutedEventArgs e)
        {
            checkBoxHoliday.IsEnabled = true;
            checkBoxCustom.IsEnabled = true;
            _timerBasic.Stop();
        }

        private void Timer_Tick_Basic(object sender, EventArgs e)
        {
            string currentTime = DateTime.Now.ToString("HH:mm");
            foreach (var item in listBoxBasic.Items)
            {
                if (item.ToString() == currentTime)
                {
                    run();
                }
            }
        }

        private void checkBoxHoliday_Checked(object sender, RoutedEventArgs e)
        {
            checkBoxBasic.IsEnabled = false;
            checkBoxCustom.IsEnabled = false;
            _timerHoliday.Start();
        }

        private void checkBoxHoliday_Unchecked(object sender, RoutedEventArgs e)
        {
            checkBoxBasic.IsEnabled = true;
            checkBoxCustom.IsEnabled = true;
            _timerHoliday.Stop();
        }

        private void Timer_Tick_Holiday(object sender, EventArgs e)
        {
            string currentTime = DateTime.Now.ToString("HH:mm");
            foreach (var item in listBoxHoliday.Items)
            {
                if (item.ToString() == currentTime)
                {
                    run();
                }
            }
        }

        private void run()
        {
            // TODO: Логика для реле
            MessageBox.Show("Выполняется функция run.");
            _relayController.InitializeRelays(true);
        }

        private void listBoxlistShift1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ListBox list = listBoxlistShift1;
            if (list.SelectedItem != null)
            {

                string selectedItem = list.SelectedItem.ToString();

                MessageBoxResult result = MessageBox.Show("Вы хотите изменить или удалить элемент?",
               "Выбор действия", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    
                    string newValue = Microsoft.VisualBasic.Interaction.InputBox("Введите новое время (чч:мм):", "Изменение времени", selectedItem);

                    if (!string.IsNullOrEmpty(newValue))
                    {
                        if (IsValidTimeFormat(newValue))
                        {
                            int selectedIndex = list.SelectedIndex;
                            list.Items[selectedIndex] = newValue;
                        }
                        else
                        {
                            MessageBox.Show("Неверный формат времени. Пожалуйста, введите время в формате 'чч:мм'.", "Ошибка формата", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                else if (result == MessageBoxResult.No)
                {
                    list.Items.Remove(selectedItem);
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите элемент для изменения или удаления.");
                }
            }
        }

        private void listBoxlistShift2_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ListBox list = listBoxlistShift2;
            if (list.SelectedItem != null)
            {

                string selectedItem = list.SelectedItem.ToString();

                MessageBoxResult result = MessageBox.Show("Вы хотите изменить или удалить элемент?",
               "Выбор действия", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {

                    string newValue = Microsoft.VisualBasic.Interaction.InputBox("Введите новое время (чч:мм):", "Изменение времени", selectedItem);

                    if (!string.IsNullOrEmpty(newValue))
                    {
                        if (IsValidTimeFormat(newValue))
                        {
                            int selectedIndex = list.SelectedIndex;
                            list.Items[selectedIndex] = newValue;
                        }
                        else
                        {
                            MessageBox.Show("Неверный формат времени. Пожалуйста, введите время в формате 'чч:мм'.", "Ошибка формата", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                else if (result == MessageBoxResult.No)
                {
                    list.Items.Remove(selectedItem);
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите элемент для изменения или удаления.");
                }
            }
        }

        private bool IsValidTimeFormat(string time)
        {
            if (time.Length != 5 || time[2] != ':')
                return false;

            if (!int.TryParse(time.Substring(0, 2), out int hours) || hours < 0 || hours > 23)
                return false;

            if (!int.TryParse(time.Substring(3, 2), out int minutes) || minutes < 0 || minutes > 59)
                return false;

            return true;
        }

    }
}