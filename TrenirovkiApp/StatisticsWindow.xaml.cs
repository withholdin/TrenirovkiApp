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
    /// Логика взаимодействия для StatisticsWindow.xaml
    /// </summary>
    public partial class StatisticsWindow : Window
    {
        public StatisticsWindow()
        {
            InitializeComponent();
            Vse_trenirovki();
            Sum_ccal();
        }
        private void Vse_trenirovki()
        {
            string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=WorkoutDB;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "select count(*) as vsego_trenirovok from Trainings";

            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    int Vsego_Trenirovok = Convert.ToInt32(reader["vsego_trenirovok"]);

                    Kolvo.Text = $"{Vsego_Trenirovok}";
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void Sum_ccal()
        {
            string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=WorkoutDB;Trusted_Connection=True;TrustServerCertificate=True;";
            string query = "select sum(Calories) as vsego_ccal from Trainings";

            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    int Vsego_Ccal = Convert.ToInt32(reader["vsego_ccal"]);

                    KolvoCcal.Text = $"{Vsego_Ccal}";
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Ошибка: " + ex.Message);
            }
            
        }
        private void CloseBut(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}
