using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для TrainingsWindow.xaml
    /// </summary>
    public partial class TrainingsWindow : Window
    {
        public TrainingsWindow()
        {
            InitializeComponent();
            DownloadList();
        }
        private void DownloadList()
        {
            LoadSpisokList.Items.Clear();
            string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=WorkoutDB;Trusted_Connection=True;TrustServerCertificate=True;";
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();
                
                string query = "select Name, Duration, Calories from Trainings";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string name = reader["Name"].ToString();
                    string duration = reader["Duration"].ToString();
                    string calories = reader["Calories"].ToString();
                    LoadSpisokList.Items.Add($"{name} - {duration} мин. - {calories} ккал");
                }
                reader.Close();

                connection.Close();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void AddBut(object sender, RoutedEventArgs e)
        {
            AddTrainingWindow trainingWindow = new AddTrainingWindow();
            trainingWindow.Show();
            Close();
        }

        private void DeleteBut(object sender, RoutedEventArgs e)
        {
            if(LoadSpisokList.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            string selected = LoadSpisokList.SelectedItem.ToString();
            string[] parts = selected.Split( new[] { " - " }, StringSplitOptions.None);
            if(parts.Length < 3 )
            {
                MessageBox.Show("Неверный формат строки");
                return;
            }
            string name = parts[0].Trim();
            string durationText = parts[1].Replace("мин.", "").Trim();
            int duration = int.Parse(durationText);
            string caloriesText = parts[2].Replace("ккал", "").Trim();
            int calories = int.Parse(caloriesText);
            
            string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=WorkoutDB;Trusted_Connection=True;TrustServerCertificate=True;";
            string request = "delete from Trainings where Name = @Name and Duration = @Duration and Calories = @Calories";
            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();


                SqlCommand command = new SqlCommand(request, connection);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Duration", duration);
                command.Parameters.AddWithValue("@Calories", calories);

                int commandDelete = command.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Запись успешно удалена!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }

            DownloadList();
          
        }
    }
}
