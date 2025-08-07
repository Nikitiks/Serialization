using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Serialization
{
    public static class FileXML
    {
        static public string file;

        static public bool Save(List<Fraction> obj)
        {
            if (file == null) return false;

            XmlSerializer serializer = new XmlSerializer(typeof(List<Fraction>));
            using(FileStream fs = new FileStream(file, FileMode.Create))
            {
                serializer.Serialize(fs, obj);
            }
            return true;
        }
        static public bool Load(ref List<Fraction> obj)
        {
            if (!File.Exists(file)) return false;

            XmlSerializer serializer = new XmlSerializer(typeof(List<Fraction>));
            using (FileStream fs = new FileStream(file, FileMode.Open))
            {
                obj = (List<Fraction>)serializer.Deserialize(fs);
            }

            if (obj != null)
                return true;

            else
                return false;
        }
    }
    public static class FileJson
    {
        static public string file;

        static private JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
           Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        static private JsonSerializerOptions Options_fraction = new JsonSerializerOptions
        {
            WriteIndented = true ,
            Converters = { new FractionConverter() }
        };

        static public bool Save(List<Fraction> obj)
        {
            if (file == null) return false;

            string strjson = JsonSerializer.Serialize(obj, Options_fraction);
            File.WriteAllText(file, strjson);
            return true;
        }

        static public bool Save<T>(T obj)
        {
            if (file == null) return false;

            string strjson = JsonSerializer.Serialize(obj, Options);
            File.WriteAllText(file, strjson);
            return true;
        }
        static public bool Load<T>(ref T obj)
        {
            if (!File.Exists(file)) return false;

            string fileString = File.ReadAllText(file);
            obj = JsonSerializer.Deserialize<T>(fileString);

            if (obj != null)
                return true;

            else
                return false;
        }
    }
    public class FractionConverter : JsonConverter<Fraction>
    {
        public override Fraction? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string str = reader.GetString();
            var parts = str.Split('/');
            int num = int.Parse(parts[0]);
            int den = int.Parse(parts[1]);
            return new Fraction(num, den);
        }

        public override void Write(Utf8JsonWriter writer, Fraction value, JsonSerializerOptions options)
        {
            writer.WriteStringValue($"{value.Numerator}/{value.Denominator}"); 
        }
    }

    [JsonConverter(typeof(FractionConverter))]
    public class Fraction
    {
        private int numerator;
        private int denominator;

        public int Numerator
        {
            get => numerator;
            set => numerator = value;
        }

        public int Denominator
        {
            get => denominator;
            set
            {
                if (value == 0)
                    throw new ArgumentException("Знаменатель не может быть равен нулю.");
                denominator = value;
            }
        }
        public Fraction() { }
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю.");

            this.numerator = numerator;
            this.denominator = denominator;
            Simplify(); // упрощаем дробь при создании
        }

        // Метод для упрощения дроби
        private void Simplify()
        {
            int gcd = GCD(Math.Abs(numerator), Math.Abs(denominator));
            numerator /= gcd;
            denominator /= gcd;

            // Если знаменатель отрицательный, переносим знак вверх
            if (denominator < 0)
            {
                numerator *= -1;
                denominator *= -1;
            }
        }

        // НОД — наибольший общий делитель
        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int tmp = a % b;
                a = b;
                b = tmp;
            }
            return a;
        }

        
        public static Fraction operator +(Fraction a, Fraction b)
        {
            int num = a.numerator * b.denominator + b.numerator * a.denominator;
            int den = a.denominator * b.denominator;
            return new Fraction(num, den);
        }

        
        public static Fraction operator -(Fraction a, Fraction b)
        {
            int num = a.numerator * b.denominator - b.numerator * a.denominator;
            int den = a.denominator * b.denominator;
            return new Fraction(num, den);
        }

        
        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(a.numerator * b.numerator, a.denominator * b.denominator);
        }

        
        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Нельзя делить на нулевую дробь");

            return new Fraction(a.numerator * b.denominator, a.denominator * b.numerator);
        }

        
        public override string ToString()
        {
            if (denominator == 1)
                return numerator.ToString();
            return $"{numerator}/{denominator}";
        }
    }

    public class Array_Fraction
    {
        public List<Fraction> fractions;

        public Array_Fraction()
        {
            fractions = new List<Fraction>();
        }

        public Array_Fraction(params List<Fraction> f)
        {
            fractions = new List<Fraction>(f);
        }

        public void Add(params List<Fraction> fraction)
        {
            foreach (var it in fraction)
                fractions.Add(it);
        }
        public void SaveXML(string f = null)
        {
            if (string.IsNullOrEmpty(f))
                f = "ArrayFractSaveXML.xml";
            

                FileXML.file = f;
            if (FileXML.Save(fractions))
            {
                Console.WriteLine($"Данные сохранены в файл {f}");
            }
            else
            {
                throw new FileLoadException($"Ошибка сохранения данных в файл {f}");
            }
        }
        public void LoadXML(string f = null)
        {
            if (string.IsNullOrEmpty(f))
                f = "ArrayFractSaveXML.xml";
            

            FileXML.file = f;
            if (FileXML.Load(ref fractions))
            {
                Console.WriteLine($"Данные загружены из файла {f}");
            }
            else
            {
                throw new FileLoadException($"Ошибка загрузки данных из файла {f}");
            }
        }
        public void Save(string f = null)
        {
            if (string.IsNullOrEmpty(f))
                f = "Array_Fract_Save.json";
            

            FileJson.file = f;
            if (FileJson.Save(fractions))
            {
                Console.WriteLine($"Данные сохранены в файл {f}");
            }
            else
            {
                throw new FileLoadException($"Ошибка сохранения данных в файл {f}");
            }
        }
        public void Load(string f = null)
        {
            if (string.IsNullOrEmpty(f))
                f = "Array_Fract_Save.json";

            FileJson.file = f;
            if (FileJson.Load(ref fractions))
            {
                Console.WriteLine($"Данные загружены из файла {f}");
            }
            else
            {
                throw new FileLoadException($"Ошибка загрузки данных из файла {f}");
            }
        }

        public override string ToString()
        {
            return string.Join(", ",fractions);
        }

    }
    public class Article
    {
        public string Title { get; set; }             // Название статьи
        public int CharacterCount { get; set; }       // Кол-во символов
        public string Preview { get; set; }           // Анонс статьи

        public void Input()
        {
            Console.Write("Введите название статьи: ");
            Title = Console.ReadLine();

            Console.Write("Введите количество символов: ");
            int count = 0;
            while (!int.TryParse(Console.ReadLine(), out count) || count <= 0)
            {
                Console.Write("Ошибка. Введите положительное число: ");
            }
            CharacterCount = count;

            Console.Write("Введите анонс статьи: ");
            Preview = Console.ReadLine();
        }

        public void Print()
        {
            Console.WriteLine(this);
        }

        public override string ToString()
        {
            return $"     Статья: {Title}\n     Кол-во символов: {CharacterCount}\n     Анонс: {Preview}"; 
        }
    }
    public class Journal
    {
        public string Title { get; set; }             // Название журнала
        public string Publisher { get; set; }         // Название издательства
        public DateTime ReleaseDate { get; set; }     // Дата выпуска
        public int PageCount { get; set; }            // Кол-во страниц

        public List<Article> Articles { get; set; } = new List<Article>();
        public Journal()
        {
            
        }

        public void Copy(Journal other)
        {
            Title = other.Title;
            Publisher = other.Publisher;
            ReleaseDate = other.ReleaseDate;
            PageCount = other.PageCount;
            Articles = new List <Article>(other.Articles);
        }

        // Метод для ввода информации о журнале
        public void Input()
        {
            Console.Write("Введите название журнала: ");
            Title = Console.ReadLine();

            Console.Write("Введите название издательства: ");
            Publisher = Console.ReadLine();

            Console.Write("Введите дату выпуска (в формате ГГГГ-ММ-ДД): ");
            DateTime tempDate;
            while (!DateTime.TryParse(Console.ReadLine(), out tempDate))
            {
                Console.Write("Неверный формат. Повторите ввод (ГГГГ-ММ-ДД): ");
            }

            Console.Write("Введите количество страниц: ");
            int tempCount = 0;
            while (!int.TryParse(Console.ReadLine(), out tempCount) || tempCount <= 0)
            {
                Console.Write("Неверное число. Повторите ввод: ");
            }
            PageCount = tempCount;

            Console.Write("Введите количество статей: ");
            int count;
            while (!int.TryParse(Console.ReadLine(), out count) || count < 0)
            {
                Console.Write("Ошибка. Введите неотрицательное число: ");
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nСтатья #{i + 1}:");
                var article = new Article();
                article.Input();
                Articles.Add(article);
            }
        }

        // Метод для вывода информации
        public void Print()
        {
            Console.WriteLine(this);
        }
        public string ToJsonStr()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions
            {
                WriteIndented = true,

            });
        }
        public void Save(string f = null)
        {
            if (string.IsNullOrEmpty(f))
                f = "Journal_Save.json";

            FileJson.file = f;
            try
            {
                if (FileJson.Save(this))
                {
                    Console.WriteLine($"Данные сохранены в файл {f}");
                }
                else
                {
                    throw new FileLoadException($"Ошибка сохранения данных в файл {f}");
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void Load(string f = null)
        {
            if (string.IsNullOrEmpty(f))
                f = "Journal_Save.json";

            FileJson.file = f;
            Journal load = new Journal();
            try
            {
                if (FileJson.Load(ref load))
            {
                Console.WriteLine($"Данные загружены из файла {f}");
                this.Copy(load);
            }
            else
            {
                throw new FileLoadException($"Ошибка загрузки данных из файла {f}");
            }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public override string ToString()
        {
            return $"\nИнформация о журнале:\nНазвание: {Title}\nИздательство: {Publisher}\nДата выпуска: {ReleaseDate:yyyy-MM-dd}\nКоличество страниц: {PageCount}\nСтатей: {Articles.Count}:\n" + string.Join("\n" + new string('-',100) + "\n", Articles);
        }
    }

    public class ArrayJournal
    {
        public List<Journal> journals = new List<Journal>();

        public ArrayJournal()
        {

        }
        
        public ArrayJournal(params List<Journal> journal)
        {
            journals = new List<Journal>(journal);
        }

        public void Save(string f = null)
        {
            if (string.IsNullOrEmpty(f))
                f = "ArrayJournalSave.json";

            FileJson.file = f;
            try
            {
                if (FileJson.Save(journals))
                {
                    Console.WriteLine($"Данные сохранены в файл {f}");
                }
                else
                {
                    throw new FileLoadException($"Ошибка сохранения данных в файл {f}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void Load(string f = null)
        {
            if (string.IsNullOrEmpty(f))
                f = "ArrayJournalSave.json";

            FileJson.file = f;
            try
            {
                if (FileJson.Load(ref journals))
                {
                    Console.WriteLine($"Данные загружены из файла {f}");
                }
                else
                {
                    throw new FileLoadException($"Ошибка загрузки данных из файла {f}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public override string ToString()
        {
            return string.Join("\n\n", journals);
        }
    }
}
