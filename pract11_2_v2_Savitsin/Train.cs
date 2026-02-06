using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract11_2_v2_Savitsin
{
    public class Train
    {
        private string name; //Название пункта
        private int number; //Номер пункта
        private string time; //Время отправления

        //Метод для установки данных поезда
        public void SetData(string n, int num, string t)
        {
            name = n;
            number = num;
            time = t;
        }
        //Методы для получения данных
        public int GetNumber()
        {
            return number;
        }
        public string GetName()
        {
            return name;
        }
        public string GetTime()
        {
            return time;
        }
        //Методы для вывода информации
        public string GetInfo()
        {
            return $"№{number} в {name} в {time}";
        }
        //Сортировка по номеру
        public static void SortNum(List<Train> trainlist)
        {
            for (int i = 0; i < trainlist.Count - 1; i++)
            {
                for (int j = i + 1; j < trainlist.Count; j++)
                {
                    if (trainlist[i].GetNumber() > trainlist[j].GetNumber())
                    {
                        Train temp = trainlist[i];
                        trainlist[i] = trainlist[j];
                        trainlist[j] = temp;
                    }
                }
            }
        }
        //Сортировка по названию
        public static void SortName(List<Train> trainlist)
        {
            for (int i = 0; i < trainlist.Count - 1; i++)
            {
                for (int j = i + 1; j < trainlist.Count; j++)
                {
                    if (string.Compare(trainlist[i].GetName(), trainlist[j].GetName()) > 0)
                    {
                        Train temp = trainlist[i];
                        trainlist[i] = trainlist[j];
                        trainlist[j] = temp;
                    }
                }
            }
        }
    }
}
