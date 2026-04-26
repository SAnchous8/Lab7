using System;
using System.IO;

namespace FileTasks
{
    /// <summary>
    /// Класс, содержащий статические методы для работы с файлами.
    /// </summary>
    public static class FileProcessor
    {
        // ==================== ЗАДАНИЕ 1 ====================

        /// <summary>
        /// Заполняет текстовый файл случайными целыми числами (по одному в строке).
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="count">Количество чисел.</param>
        /// <param name="minValue">Минимальное значение.</param>
        /// <param name="maxValue">Максимальное значение.</param>
        public static void FillFileOneNumberPerLine(string filePath, int count, int minValue, int maxValue)
        {
            Random random = new Random();
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                for (int i = 0; i < count; i++)
                {
                    int number = random.Next(minValue, maxValue + 1);
                    writer.WriteLine(number);
                }
            }
        }

        /// <summary>
        /// Проверяет, содержит ли файл заданное число (по одному числу в строке).
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="targetNumber">Искомое число.</param>
        /// <returns>true, если число найдено; иначе false.</returns>
        public static bool ContainsNumber(string filePath, int targetNumber)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Ошибка: файл не найден!");
                return false;
            }

            string[] lines = File.ReadAllLines(filePath);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length == 0)
                {
                    continue;
                }

                int number;
                if (int.TryParse(lines[i], out number))
                {
                    if (number == targetNumber)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // ==================== ЗАДАНИЕ 2 ====================

        /// <summary>
        /// Заполняет текстовый файл случайными целыми числами (по несколько в строке).
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="totalNumbers">Общее количество чисел.</param>
        /// <param name="numbersPerLine">Количество чисел в строке.</param>
        /// <param name="minValue">Минимальное значение.</param>
        /// <param name="maxValue">Максимальное значение.</param>
        public static void FillFileMultipleNumbersPerLine(string filePath, int totalNumbers, int numbersPerLine, int minValue, int maxValue)
        {
            Random random = new Random();
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                int writtenCount = 0;

                while (writtenCount < totalNumbers)
                {
                    string line = "";

                    for (int j = 0; j < numbersPerLine && writtenCount < totalNumbers; j++)
                    {
                        int number = random.Next(minValue, maxValue + 1);

                        if (j > 0)
                        {
                            line = line + " ";
                        }

                        line = line + number;
                        writtenCount = writtenCount + 1;
                    }

                    writer.WriteLine(line);
                }
            }
        }

        /// <summary>
        /// Вычисляет сумму элементов из файла, которые кратны заданному числу k.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="k">Делитель.</param>
        /// <returns>Сумма кратных элементов.</returns>
        public static int SumMultiplesOfK(string filePath, int k)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Ошибка: файл не найден!");
                return 0;
            }

            if (k == 0)
            {
                Console.WriteLine("Ошибка: k не может быть равно нулю!");
                return 0;
            }

            int sum = 0;
            string[] lines = File.ReadAllLines(filePath);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                string currentNumber = "";

                for (int j = 0; j < line.Length; j++)
                {
                    char ch = line[j];

                    if (ch == ' ' || ch == '\t')
                    {
                        if (currentNumber.Length > 0)
                        {
                            int number;
                            if (int.TryParse(currentNumber, out number))
                            {
                                if (number % k == 0)
                                {
                                    sum = sum + number;
                                }
                            }

                            currentNumber = "";
                        }
                    }
                    else
                    {
                        currentNumber = currentNumber + ch;
                    }
                }

                // Проверяем последнее число в строке
                if (currentNumber.Length > 0)
                {
                    int number;
                    if (int.TryParse(currentNumber, out number))
                    {
                        if (number % k == 0)
                        {
                            sum = sum + number;
                        }
                    }
                }
            }

            return sum;
        }

        // ==================== ЗАДАНИЕ 3 ====================

        /// <summary>
        /// Переписывает в другой файл строки, в которых нет цифр.
        /// </summary>
        /// <param name="sourcePath">Исходный файл.</param>
        /// <param name="destinationPath">Файл назначения.</param>
        public static void CopyLinesWithoutDigits(string sourcePath, string destinationPath)
        {
            if (!File.Exists(sourcePath))
            {
                Console.WriteLine("Ошибка: исходный файл не найден!");
                return;
            }

            string[] lines = File.ReadAllLines(sourcePath);

            using (StreamWriter writer = new StreamWriter(destinationPath))
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    bool hasDigit = false;

                    for (int j = 0; j < line.Length; j++)
                    {
                        char ch = line[j];

                        if (ch >= '0' && ch <= '9')
                        {
                            hasDigit = true;
                            break;
                        }
                    }

                    if (!hasDigit)
                    {
                        writer.WriteLine(line);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Основной класс программы с тестированием.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Безопасный ввод целого числа.
        /// </summary>
        private static int ReadInt(string message)
        {
            int result;
            string input;

            while (true)
            {
                Console.Write(message);
                input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Ошибка: ввод не может быть пустым!");
                    continue;
                }

                if (int.TryParse(input, out result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Ошибка: введите целое число!");
                }
            }
        }

        private static void Main()
        {
            Console.WriteLine("=== ТЕСТИРОВАНИЕ ФАЙЛОВЫХ ЗАДАНИЙ ===\n");

            // ===== ЗАДАНИЕ 1 =====
            Console.WriteLine("--- Задание 1: Поиск числа в файле (по одному в строке) ---");
            string file1 = "numbers1.txt";
            FileProcessor.FillFileOneNumberPerLine(file1, 20, 1, 100);
            Console.WriteLine("Файл numbers1.txt заполнен 20 случайными числами (1-100).");

            int searchNumber = ReadInt("Введите число для поиска: ");
            bool found = FileProcessor.ContainsNumber(file1, searchNumber);
            Console.WriteLine("Число " + searchNumber + (found ? " найдено" : " не найдено") + " в файле.\n");

            // ===== ЗАДАНИЕ 2 =====
            Console.WriteLine("--- Задание 2: Сумма чисел, кратных k (по несколько в строке) ---");
            string file2 = "numbers2.txt";
            FileProcessor.FillFileMultipleNumbersPerLine(file2, 30, 5, 1, 50);
            Console.WriteLine("Файл numbers2.txt заполнен 30 случайными числами (по 5 в строке, 1-50).");

            int k = ReadInt("Введите число k для поиска кратных: ");
            int sum = FileProcessor.SumMultiplesOfK(file2, k);
            Console.WriteLine("Сумма чисел, кратных " + k + ": " + sum + "\n");

            // ===== ЗАДАНИЕ 3 =====
            Console.WriteLine("--- Задание 3: Копирование строк без цифр ---");
            string file3source = "text.txt";
            string file3dest = "text_no_digits.txt";

            // Создаём тестовый текстовый файл
            File.WriteAllText(file3source, "Привет мир\nСтрока с цифрой 5\nЕщё одна строка\nТест123\nЧистая строка\n");
            Console.WriteLine("Создан файл text.txt с тестовыми строками.");

            FileProcessor.CopyLinesWithoutDigits(file3source, file3dest);
            Console.WriteLine("Строки без цифр скопированы в text_no_digits.txt\n");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}