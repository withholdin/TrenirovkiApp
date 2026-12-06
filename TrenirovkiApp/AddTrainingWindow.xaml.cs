using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TrenirovkiApp
{
    /// <summary>
    /// Логика взаимодействия для AddTrainingWindow.xaml
    /// </summary>
    public partial class AddTrainingWindow : Window
    {
        public AddTrainingWindow()
        {
            InitializeComponent();
        }
        private void SaveBut(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NameTren.Text))
            {
                MessageBox.Show("Введите название тренировки!");
                return;
            }
            if (DateTren.SelectedDate == null)
            {
                MessageBox.Show("Введите дату тренировки!");
                return;
            }
            if (string.IsNullOrEmpty(TimeBox.Text))
            {
                MessageBox.Show("Введите время тренировки!");
                return;
            }
            if (!int.TryParse(TimeBox.Text.Trim(), out int time) || time <=0)
            {
                MessageBox.Show("Введите корректное время!");
                return;
            }
            if (string.IsNullOrEmpty(Calorii.Text))
            {
                MessageBox.Show("Введите потраченные калории!");
                return;
            }
            if (!int.TryParse(Calorii.Text.Trim(), out int ccal) || ccal <= 0)
            {
                MessageBox.Show("Введите корректное число калорий");
                return;
            }

            string name = NameTren.Text.Trim();
            DateTime date = DateTren.SelectedDate.Value.Date;
            string timeText = TimeBox.Text.Trim();
            string ccalText = Calorii.Text.Trim();

            string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=WorkoutDB;Trusted_Connection=True;TrustServerCertificate=True;";
            string insert = "insert into Trainings(Name, Trainingdate, Duration, Calories) values (@NAME, @TRAININGDATE, @DURATION, @CALORIES) ";

            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand insertCommand = new SqlCommand(insert, connection);
                insertCommand.Parameters.AddWithValue("@NAME", name);
                insertCommand.Parameters.Add("@TRAININGDATE", SqlDbType.Date).Value = date;
                insertCommand.Parameters.Add("@DURATION", SqlDbType.Int).Value = timeText;
                insertCommand.Parameters.Add("@CALORIES", SqlDbType.Int).Value = ccalText;

                insertCommand.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Тренировка успешно добавлена!");

                TrainingsWindow trainingsWindow = new TrainingsWindow();
                trainingsWindow.Show();
                Close();




            }
            catch (Exception ex)
            {

                MessageBox.Show("Ошибка: " + ex.Message);
            }

        }
    }
}
