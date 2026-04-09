using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Практика
{
   
    public partial class MainWindow : Window
    {
        private DataTable studentsTable;

        public MainWindow()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                studentsTable = DatabaseHelper.GetStudents();
                dgStudents.ItemsSource = studentsTable.DefaultView;
                txtStatus.Text = $"Загружено записей: {studentsTable.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshData()
        {
            LoadStudents();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            StudentEditWindow editWindow = new StudentEditWindow(); // режим добавления
            if (editWindow.ShowDialog() == true)
                RefreshData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem == null)
            {
                MessageBox.Show("Выберите студента для редактирования.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DataRowView row = (DataRowView)dgStudents.SelectedItem;
            int studentId = Convert.ToInt32(row["ID"]);
            StudentEditWindow editWindow = new StudentEditWindow(studentId);
            if (editWindow.ShowDialog() == true)
                RefreshData();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem == null)
            {
                MessageBox.Show("Выберите студента для удаления.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DataRowView row = (DataRowView)dgStudents.SelectedItem;
            int studentId = Convert.ToInt32(row["ID"]);

            // Проверка наличия оценок
            if (DatabaseHelper.StudentHasGrades(studentId))
            {
                MessageBox.Show("Невозможно удалить студента, так как у него есть оценки. Сначала удалите оценки в разделе 'Успеваемость'.",
                                "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранного студента?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                DatabaseHelper.DeleteStudent(studentId);
                RefreshData();
            }
        }

      
    }
}



