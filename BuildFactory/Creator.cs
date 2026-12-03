using System;
using System.Collections;

namespace BuildFactory
{
    public class Creator
    {
        private static Hashtable _houses = new Hashtable();
        private Creator() { }

        #region Создать здание (перегрузка)
        public static House CreateBuild()
        {
            return AddBuild(new House());
        }

        public static House CreateBuild(int height, byte floors, int flats, byte entrances)
        {
            return AddBuild(new House(height, floors, flats, entrances));
        }
        #endregion
        #region Добавить здание в таблицу 
        /// <summary>
        /// Кладет здание в хеш-таблицу
        /// </summary>
        private static House AddBuild(House house)
        {
            _houses.Add(house.BuildNumber, house);
            return house;
        }
        #endregion
        #region Удалить здание из таблицы
        public static void RemoveBuild(int buildNumber)
        {
            if (_houses.ContainsKey(buildNumber))
            {
                _houses.Remove(buildNumber);
                Console.WriteLine($"Счет {buildNumber} успешно закрыт.");
            }
            else
            {
                Console.WriteLine($"Счет {buildNumber} не найден!");
            }
        }
        #endregion
        #region Вывести все здания
        public static void PrintAll()
        {
            Console.WriteLine("Список всех зданий (на данный момент):");
            foreach (DictionaryEntry item in _houses)
            {
                ((House)item.Value!).PrintInfo();
            }
            Console.WriteLine();
        }
        #endregion

    }
}
