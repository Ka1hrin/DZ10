namespace BuildFactory
{
    public class House
    {
        private static int _houseNumber = 0;
        public int BuildNumber { get; }
        private int _height;
        private byte _floors;
        private int _flats;
        private byte _entrances;

        internal House()
        {
            BuildNumber = GetBuildNumber();
            Height = 15;
            Floors = 5;
            Flats = 100;
            Entrances = 4;
        }
        internal House(int height, byte floors, int flats, byte entrances)
        {
            BuildNumber = GetBuildNumber();

            Height = height;
            Floors = floors;
            Flats = flats;
            Entrances = entrances;
        }

        public int Height
        {
            get { return _height; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Высота здания не может быть отрицательной");
                _height = value;
            }
        }

        public byte Floors
        {
            get { return _floors; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество этажей не может быть отрицательным");
                _floors = value;
            }
        }

        public int Flats
        {
            get { return _flats; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество квартир не может быть отрицательным");
                _flats = value;
            }
        }

        public byte Entrances
        {
            get { return _entrances; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество подъездов не может быть отрицательным");
                _entrances = value;
            }
        }

        /// <summary>
        /// Метод, который считает уникальный номер дома
        /// </summary>
        private static int GetBuildNumber()
        {
            return ++_houseNumber;
        }
        /// <summary>
        /// Выводит информацию о здании
        /// </summary>
        public void PrintInfo()
        {
            Console.WriteLine($"Номер здания: {BuildNumber}, Высота здания: {_height}, Количество этажей: {_floors}, Количество квартир: {_flats}, Количество подъездов: {_entrances}" +
                $" Высота этажа: {FloorHeight()}, Количество квартир в подъезде: {FlatInEntrancesCount()}, Количество квартир на этаже: {FlatInFloorCount()}");
        }

        /// <summary>
        /// Вычисляет высоту одного этажа
        /// </summary>
        public double FloorHeight()
        {
            double floorHeight = (double)_height / _floors;
            return floorHeight;
        }

        /// <summary>
        /// Вычисляет количество квартир в одном подъезде
        /// </summary>
        public int FlatInEntrancesCount()
        {
            return _flats / _entrances;
        }

        /// <summary>
        /// Вычисляет среднее количество квартир на одном этажеы
        /// </summary>
        public int FlatInFloorCount()
        {
            return _flats / _entrances / _floors;
        }
    }
}