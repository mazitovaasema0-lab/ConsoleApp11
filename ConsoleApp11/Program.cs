namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Создание объектов классов ===\n");
            Животное животное1 = new Животное("Бездомное", 3);
            Собака собака1 = new Собака("Дружок", 5, "Шарик");
            Собака собака2 = new Собака("Рекс", 2, "Бобик");
            Кошка кошка1 = new Кошка("Мурка", 4, "Белая");
            Кошка кошка2 = new Кошка("Снежок", 1, "Серая");
            List<Животное> животные = new List<Животное>();

            животные.Add(животное1);
            животные.Add(собака1);
            животные.Add(собака2);
            животные.Add(кошка1);
            животные.Add(кошка2);

            Console.WriteLine("=== Вывод информации о животных ===\n");
            foreach (Животное животное in животные)
            {
                животное.Показать();
                Console.Write("Голос: ");
                животное.Голос();
                Console.WriteLine();
            }
            Console.WriteLine("\n=== Демонстрация работы с массивом ===\n");

            Животное[] массивЖивотных = new Животное[4];
            массивЖивотных[0] = new Собака("Барбос", 3, "Тузик");
            массивЖивотных[1] = new Кошка("Васька", 2, "Рыжая");
            массивЖивотных[2] = new Собака("Жучка", 4, "Буська");
            массивЖивотных[3] = new Кошка("Мурзик", 1, "Черная");

            foreach (Животное животное in массивЖивотных)
            {
                животное.Показать();
                Console.Write("Голос: ");
                животное.Голос();
                Console.WriteLine("-------------------");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadLine();
        }
        class Животное
        {
            public string Имя { get; set; }
            public int Возраст { get; set; }
            public Животное()
            {
                Имя = "Неизвестно";
                Возраст = 0;
            }

            public Животное(string имя, int возраст)
            {
                Имя = имя;
                Возраст = возраст;
            }
            public virtual void Показать()
            {
                Console.WriteLine($"Животное: имя={Имя}, возраст={Возраст} лет");
            }

            public virtual void Голос()
            {
                Console.WriteLine("мычание");
            }
        }
        class Собака : Животное
        {
            protected string _кличка;
            public Собака() : base()
            {
                _кличка = "Без клички";
            }

            public Собака(string имя, int возраст, string кличка) : base(имя, возраст)
            {
                if (!string.IsNullOrEmpty(кличка)) _кличка = кличка;
                else _кличка = "Без клички";
            }
            public string Кличка
            {
                get { return _кличка; }
                set { if (!string.IsNullOrEmpty(value)) _кличка = value; }
            }
            public override void Показать()
            {
                Console.WriteLine($"Собака: имя={Имя}, возраст={Возраст} лет, кличка={_кличка}");
            }

            public override void Голос()
            {
                Console.WriteLine("Гав-Гав");
            }
        }

        class Кошка : Животное
        {
            protected string _окраска;
            public Кошка() : base()
            {
                _окраска = "Неизвестна";
            }

            public Кошка(string имя, int возраст, string окраска) : base(имя, возраст)
            {
                if (!string.IsNullOrEmpty(окраска)) _окраска = окраска;
                else _окраска = "Неизвестна";
            }
            public string Окраска
            {
                get { return _окраска; }
                set { if (!string.IsNullOrEmpty(value)) _окраска = value; }
            }
            public override void Показать()
            {
                Console.WriteLine($"Кошка: имя={Имя}, возраст={Возраст} лет, окраска={_окраска}");
            }

            public override void Голос()
            {
                Console.WriteLine("Мяу-Мяу");
            }
        }
    }
}
