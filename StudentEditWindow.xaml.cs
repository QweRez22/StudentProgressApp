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
using System.Windows.Shapes;

namespace Практика
{
    public partial class StudentEditWindow : Window
    {
        private int _studentId = 0;

        // Конструктор для добавления
        public StudentEditWindow()
        {
            InitializeComponent();
            LoadCombos();
        }

        // Конструктор для редактирования
        public StudentEditWindow(int studentId)
        {
            InitializeComponent();
            _studentId = studentId;
            LoadCombos();
            LoadStudentData();
        }

        private void LoadCombos()
        {
            cmbGroup.ItemsSource = DatabaseHelper.GetGroups().DefaultView;
            cmbStudyForm.ItemsSource = DatabaseHelper.GetStudyForms().DefaultView;
        }

        private void LoadStudentData()
        {
            DataTable dt = DatabaseHelper.GetStudentById(_studentId);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtLastName.Text = row["Фамилия"].ToString();
                txtFirstName.Text = row["Имя"].ToString();
                txtMiddleName.Text = row["Отчество"].ToString();
                cmbGroup.SelectedValue = row["Группа_id"];
                cmbStudyForm.SelectedValue = row["Форма_обучения_id"];
                txtYear.Text = row["Год_поступления"].ToString();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Проверка заполнения
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Фамилия и Имя обязательны для заполнения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbGroup.SelectedValue == null || cmbStudyForm.SelectedValue == null)
            {
                MessageBox.Show("Выберите группу и форму обучения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtYear.Text, out int year))
            {
                MessageBox.Show("Год поступления должен быть числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int groupId = (int)cmbGroup.SelectedValue;
            int studyFormId = (int)cmbStudyForm.SelectedValue;

            if (_studentId == 0) // новый
            {
                DatabaseHelper.AddStudent(txtLastName.Text.Trim(), txtFirstName.Text.Trim(),
                                          txtMiddleName.Text.Trim(), groupId, studyFormId, year);
            }
            else // редактирование
            {
                DatabaseHelper.UpdateStudent(_studentId, txtLastName.Text.Trim(), txtFirstName.Text.Trim(),
                                              txtMiddleName.Text.Trim(), groupId, studyFormId, year);
            }

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
