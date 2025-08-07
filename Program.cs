namespace Serialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //            Задание 1
            //Создайте программу для работы с массивом дробей(числитель и знаменатель).Она должна иметь такую функциональность:

            //Ввод массива дробей с клавиатуры;
            //            Сериа­лизация массива дробей;
            //            Сохранение сериали­зованного массива в файл;
            //            Загрузка сериали­зованного массива из файла.После загрузки нужно произвести десериа­лизацию.
            //Выбор конкретного формата сериализации необходимо сделать вам.Обращаем ваше внимание, что выбор должен быть обоснованным.

            Array_Fraction fractions = new Array_Fraction(
                new Fraction(2, 7),
                new Fraction(12, 5),
                new Fraction(20, 15),
                new Fraction(10, 3),
                new Fraction(1, 5),
                new Fraction(2, 6)
            );
            fractions.SaveXML();

            //fractions.Add(new Fraction(9, 4));
            //Console.WriteLine(fractions);
            //fractions.Save();

            //Array_Fraction fraction1 = new Array_Fraction();
            //fraction1.Load();
            //Console.WriteLine(fraction1);

            //Задание 2
            //Создайте программу для работы с информацией о журнале. Нужно хранить такую информацию об журнале:

            //Название журнала;
            //            Название издательства;
            //            Дата выпуска;
            //            Количество страниц.
            //У программы должна быть такая функциональность:

            //Ввод информации о журнале;
            //            Вывод информации о журнале;
            //            Сериализация журнала;
            //            Сохранение сериали­зованного журнала в файл;
            //            Загрузка сериали­зованного журнала из файла.После загрузки нужно произвести десериали­зацию журнала.
            //Выбор конкретного формата сериализации необходимо сделать вам.Обращаем ваше внимание, что выбор должен быть обоснованным.

            //Journal exampleJournal = new Journal
            //{
            //    Title = "Наука и жизнь",
            //    Publisher = "Издательский дом «Наука»",
            //    ReleaseDate = new DateTime(2025, 6, 1),
            //    PageCount = 96
            //};
            //exampleJournal.Print();
            //exampleJournal.Save();

            //Journal loadJournal = new Journal();
            //loadJournal.Load();
            //loadJournal.Print();

            //Задание 3
            //Добавьте к предыдущему заданию список статей из журнала. Нужно хранить такую информацию о каждой статье:

            //            Название статьи;
            //            Количество символов;
            //            Анонс статьи.
            //Измените функциональность из предыдущего задания таким образом, чтобы она учитывала список статей.

            //Выбор конкретного формат сериализации необходимо сделать вам.Обращаем ваше внимание, что выбор должен быть обоснованным.

            Journal exampleJournal = new Journal
            {
                Title = "Технологии будущего",
                Publisher = "Научный мир",
                ReleaseDate = new DateTime(2025, 5, 10),
                PageCount = 120,
                Articles = new List<Article>
                {
                    new Article
                    {
                        Title = "Искусственный интеллект в медицине",
                        CharacterCount = 4500,
                        Preview = "Как ИИ помогает диагностировать заболевания и предсказывать риски..."
                    },
                    new Article
                    {
                        Title = "Квантовые компьютеры",
                        CharacterCount = 3800,
                        Preview = "Что такое квантовые вычисления и почему они важны для науки?"
                    },
                    new Article
                    {
                        Title = "Нейроинтерфейсы: соединение мозга и машины",
                        CharacterCount = 5200,
                        Preview = "Новейшие разработки в области интерфейсов мозг-компьютер и их применение."
                    }
                }
            };
            exampleJournal.Print();
            exampleJournal.Save();

            Journal loadJournal = new Journal();
            loadJournal.Load();
            loadJournal.Print();

            //Задание 4
            //Добавьте к предыдущему заданию возможность создания массива журналов.

            //Измените функциональность из второго задания таким образом, чтобы она учи­тывала массив журналов.

            //Выбор конкретного формат сериализации необходимо сделать вам.Обращаем ваше внимание, что выбор должен быть обоснованным.
            ArrayJournal library = new ArrayJournal();

            library.journals.AddRange(new List<Journal>
            {
                new Journal
                {
                    Title = "Наука и жизнь",
                    Publisher = "Издательство «Наука»",
                    ReleaseDate = new DateTime(2025, 6, 1),
                    PageCount = 96,
                    Articles = new List<Article>
                    {
                        new Article
                        {
                            Title = "Как работает мозг",
                            CharacterCount = 4300,
                            Preview = "Обзор новых открытий в области нейрофизиологии..."
                        },
                        new Article
                        {
                            Title = "Генная инженерия",
                            CharacterCount = 3900,
                            Preview = "Как редактирование генов меняет медицину и биологию."
                        }
                    }
                },
                new Journal
                {
                    Title = "Техника молодежи",
                    Publisher = "ТМ-Медиа",
                    ReleaseDate = new DateTime(2025, 7, 15),
                    PageCount = 80,
                    Articles = new List<Article>
                    {
                        new Article
                        {
                            Title = "История электромобилей",
                            CharacterCount = 3100,
                            Preview = "От первых разработок до современных Тесла и Beyond."
                        }
                    }
                },
                new Journal
                {
                    Title = "Popular Science",
                    Publisher = "PopSci Russia",
                    ReleaseDate = new DateTime(2025, 8, 1),
                    PageCount = 100,
                    Articles = new List<Article>
                    {
                        new Article
                        {
                            Title = "Космический туризм",
                            CharacterCount = 5000,
                            Preview = "Частные полеты в космос — насколько это реально уже сегодня?"
                        },
                        new Article
                        {
                            Title = "Жизнь под водой",
                            CharacterCount = 4200,
                            Preview = "Технологии подводных станций и автономных морских роботов."
                        }
                    }
                }
            });

            library.Save();

        }
    }
}
