using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pract11_2_v2_Savitsin
{
    public partial class Form1 : Form
    {
        //Список для хранения всех поездов
        List<Train> trains = new List<Train>();
        public Form1()
        {
            InitializeComponent();
            listTrains.ColumnCount = 3; //Создаем 3 колонки
            listTrains.Columns[0].HeaderText = "Номер";
            listTrains.Columns[1].HeaderText = "Пункт";
            listTrains.Columns[2].HeaderText = "Время";
            ShowTrains();
        }
        //Метод для отображения всех поездов
        void ShowTrains()
        {
            listTrains.Rows.Clear(); //Очищаем таблицу
            foreach (Train t in trains) //Проходим по всем поездам
            {
                //Добавляем строек в таблицу
                listTrains.Rows.Add(t.GetNumber(), t.GetName(), t.GetTime());
            }
        }
        //Кнопка "Добавить поезд"
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "") //Проверка, что поле не пустое
            {
                MessageBox.Show("Введите пункт назначения");
                return;
            }
            else
            {
                //Создаем новый объект поезда
                Train t = new Train();
                //Получаем данные из полей ввода на форме
                string name = txtName.Text; //Пункт
                int number = (int)numTrain.Value; //Номер
                string time = timeTrain.Value.ToString("HH:mm"); //Время
                //Устанавливаем данные в объект поезда
                t.SetData(name, number, time);
                //Добавляем поезд в общий список
                trains.Add(t);
                //Обновляем таблицу
                ShowTrains();
                //Очищаем поле ввода пункта
                txtName.Clear();
            }
        }
        //Кнопка "Найти поезд"
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSearch.Text, out int num)) //Конвертируем в число
            {
                foreach (Train t in trains) //Проходим по всем поездам
                {
                    if (t.GetNumber() == num) //Если номер текущего совпадает с искомым
                    {
                        //Формируем строку с информацией о нахождении
                        txtResult.Text = $"Найден: №{t.GetNumber()} в {t.GetName()} в {t.GetTime()}";
                        return; //выходим из цикла
                    }
                }
                //если не нашли
                txtResult.Text = "Не найден";
            }
            else
            {
                //если введено не число
                txtResult.Text = "Не число";
            }
        }
        //Кнопка "Сортировать по номеру"
        private void btnSortNum_Click(object sender, EventArgs e)
        {
            //Вызываем метод для сортировки по номеру
            Train.SortNum(trains);
            //Обновляем таблицу
            ShowTrains();
        }
        //Кнопка "Сортировать по названию"
        private void btnSortName_Click(object sender, EventArgs e)
        {
            //Вызываем метод для сортировки по названию
            Train.SortName(trains);
            //Обновляем таблицу
            ShowTrains();
        }
    }
}
