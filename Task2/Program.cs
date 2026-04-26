using System;
using System.Collections.Generic;
using System.IO;

namespace CollectionTasks
{
    public static class CollectionProcessor
    {
        // ==================== ЗАДАНИЕ 6 ====================
        public static void RemoveAllByValue(List<int> list, int value)
        {
            if (list == null)
            {
                Console.WriteLine("Ошибка: список не может быть null!");
                return;
            }

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == value)
                {
                    list.RemoveAt(i);
                }
            }
        }

        // ==================== ЗАДАНИЕ 7 ====================
        public static void ReverseBetweenFirstAndLastE(List<int> list, int e)
        {
            if (list == null)
            {
                Console.WriteLine("Ошибка: список не может быть null!");
                return;
            }

            int firstIndex = -1;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == e)
                {
                    firstIndex = i;
                    break;
                }
            }

            int lastIndex = -1;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == e)
                {
                    lastIndex = i;
                    break;
                }
            }

            if (firstIndex == -1 || lastIndex == -1 || firstIndex == lastIndex)
            {
                Console.WriteLine("Элемент " + e + " входит менее двух раз. Реверс невозможен.");
                return;
            }

            int left = firstIndex + 1;
            int right = lastIndex - 1;

            while (left < right)
            {
                int temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left = left + 1;
                right = right - 1;
            }
        }

        // ==================== ЗАДАНИЕ 8 ====================
        public static void AnalyzeFilmViews(HashSet<string>[] viewers, HashSet<string> allFilms,
            out HashSet<string> watchedByAll, out HashSet<string> watchedBySome, out HashSet<string> watchedByNone)
        {
            watchedByAll = new HashSet<string>();
            watchedBySome = new HashSet<string>();
            watchedByNone = new HashSet<string>();

            if (viewers == null || viewers.Length == 0 || allFilms == null || allFilms.Count == 0)
            {
                Console.WriteLine("Ошибка: некорректные данные!");
                return;
            }

            // Фильмы, которые посмотрели ВСЕ
            watchedByAll = new HashSet<string>(viewers[0]);

            for (int i = 1; i < viewers.Length; i++)
            {
                HashSet<string> temp = new HashSet<string>();

                foreach (string film in watchedByAll)
                {
                    if (viewers[i].Contains(film))
                    {
                        temp.Add(film);
                    }
                }

                watchedByAll = temp;
            }

            // Фильмы, которые посмотрели НЕКОТОРЫЕ
            foreach (string film in allFilms)
            {
                bool watchedByAtLeastOne = false;

                for (int i = 0; i < viewers.Length; i++)
                {
                    if (viewers[i].Contains(film))
                    {
                        watchedByAtLeastOne = true;
                        break;
                    }
                }

                if (watchedByAtLeastOne)
                {
                    watchedBySome.Add(film);
                }
            }

            // Фильмы, которые НИКТО не посмотрел
            foreach (string film in allFilms)
            {
                bool watchedByAnyone = false;

                for (int i = 0; i < viewers.Length; i++)
                {
                    if (viewers[i].Contains(film))
                    {
                        watchedByAnyone = true;
                        break;
                    }
                }

                if (!watchedByAnyone)
                {
                    watchedByNone.Add(film);
                }
            }
        }

        // ==================== ЗАДАНИЕ 9 ====================
        public static void PrintFrequentVoicedConsonants(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Ошибка: файл не найден!");
                return;
            }

            HashSet<char> voicedConsonants = new HashSet<char>();
            char[] voicedArray = { 'б', 'в', 'г', 'д', 'ж', 'з', 'й', 'л', 'м', 'н', 'р' };
            for (int i = 0; i < voicedArray.Length; i++)
            {
                voicedConsonants.Add(voicedArray[i]);
            }

            Dictionary<char, int> letterCounts = new Dictionary<char, int>();

            string text = File.ReadAllText(filePath).ToLower();

            string currentWord = "";
            HashSet<char> lettersInCurrentWord = new HashSet<char>();

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];

                bool isLetter = (ch >= 'а' && ch <= 'я') || ch == 'ё';

                if (isLetter)
                {
                    currentWord = currentWord + ch;
                }
                else
                {
                    if (currentWord.Length > 0)
                    {
                        lettersInCurrentWord = new HashSet<char>();

                        for (int j = 0; j < currentWord.Length; j++)
                        {
                            char letter = currentWord[j];

                            if (voicedConsonants.Contains(letter) && !lettersInCurrentWord.Contains(letter))
                            {
                                lettersInCurrentWord.Add(letter);

                                if (letterCounts.ContainsKey(letter))
                                {
                                    letterCounts[letter] = letterCounts[letter] + 1;
                                }
                                else
                                {
                                    letterCounts[letter] = 1;
                                }
                            }
                        }

                        currentWord = "";
                    }
                }
            }

            if (currentWord.Length > 0)
            {
                lettersInCurrentWord = new HashSet<char>();

                for (int j = 0; j < currentWord.Length; j++)
                {
                    char letter = currentWord[j];

                    if (voicedConsonants.Contains(letter) && !lettersInCurrentWord.Contains(letter))
                    {
                        lettersInCurrentWord.Add(letter);

                        if (letterCounts.ContainsKey(letter))
                        {
                            letterCounts[letter] = letterCounts[letter] + 1;
                        }
                        else
                        {
                            letterCounts[letter] = 1;
                        }
                    }
                }
            }

            List<char> result = new List<char>();

            foreach (char letter in voicedConsonants)
            {
                if (letterCounts.ContainsKey(letter) && letterCounts[letter] > 1)
                {
                    result.Add(letter);
                }
            }

            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = i + 1; j < result.Count; j++)
                {
                    if (result[i] > result[j])
                    {
                        char temp = result[i];
                        result[i] = result[j];
                        result[j] = temp;
                    }
                }
            }

            if (result.Count == 0)
            {
                Console.WriteLine("Звонких согласных, входящих более чем в одно слово, не найдено.");
            }
            else
            {
                Console.Write("Звонкие согласные, входящие более чем в одно слово: ");
                for (int i = 0; i < result.Count; i++)
                {
                    Console.Write(result[i]);
                    if (i < result.Count - 1)
                    {
                        Console.Write(", ");
                    }
                }
                Console.WriteLine();
            }
        }
    }

        internal class Program
    {
        private static int ReadInt(string message)
        {
            int result = 0;
            string input = "";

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

        private static string ReadString(string message)
        {
            string input = "";

            while (true)
            {
                Console.Write(message);
                input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Ошибка: ввод не может быть пустым!");
                    continue;
                }

                return input;
            }
        }

        private static List<int> ReadList(string message)
        {
            List<int> list = new List<int>();

            Console.WriteLine("\n" + message);

            int count = 0;
            while (true)
            {
                count = ReadInt("Введите количество элементов списка: ");

                if (count > 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Ошибка: количество должно быть больше нуля!");
                }
            }

            for (int i = 0; i < count; i++)
            {
                int number = ReadInt("Элемент " + (i + 1) + ": ");
                list.Add(number);
            }

            return list;
        }

        private static void PrintList(List<int> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("(список пуст)");
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i]);
                if (i < list.Count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();
        }

        private static void PrintSet(HashSet<string> set)
        {
            if (set.Count == 0)
            {
                Console.WriteLine("(пусто)");
                return;
            }

            bool first = true;
            foreach (string item in set)
            {
                if (!first)
                {
                    Console.Write(", ");
                }
                Console.Write(item);
                first = false;
            }
            Console.WriteLine();
        }

        private static void Main()
        {

            // ===== ЗАДАНИЕ 6 =====
            Console.WriteLine("--- Задание 6: Удаление элементов с указанным значением ---");

            List<int> list6 = ReadList("Ввод списка для задания 6:");

            Console.Write("\nИсходный список: ");
            PrintList(list6);

            int valueToRemove = ReadInt("Введите значение для удаления: ");
            CollectionProcessor.RemoveAllByValue(list6, valueToRemove);

            Console.Write("После удаления: ");
            PrintList(list6);
            Console.WriteLine();

            // ===== ЗАДАНИЕ 7 =====
            Console.WriteLine("--- Задание 7: Реверс между первым и последним вхождением E ---");

            List<int> list7 = ReadList("Ввод списка для задания 7 (элемент E должен входить минимум 2 раза):");

            Console.Write("\nИсходный список: ");
            PrintList(list7);

            int e = ReadInt("Введите элемент E: ");
            CollectionProcessor.ReverseBetweenFirstAndLastE(list7, e);

            Console.Write("После реверса: ");
            PrintList(list7);
            Console.WriteLine();

            // ===== ЗАДАНИЕ 8 =====
            Console.WriteLine("--- Задание 8: Анализ просмотров фильмов ---");

            Console.WriteLine("\nВвод всех фильмов:");
            int totalFilmsCount;
            while (true)
            {
                totalFilmsCount = ReadInt("Введите количество всех фильмов: ");

                if (totalFilmsCount > 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Ошибка: количество должно быть больше нуля!");
                }
            }

            HashSet<string> allFilms = new HashSet<string>();
            for (int i = 0; i < totalFilmsCount; i++)
            {
                string film = ReadString("Фильм " + (i + 1) + ": ");
                allFilms.Add(film);
            }

            int viewersCount;
            while (true)
            {
                viewersCount = ReadInt("\nВведите количество зрителей: ");

                if (viewersCount > 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Ошибка: количество должно быть больше нуля!");
                }
            }

            HashSet<string>[] viewers = new HashSet<string>[viewersCount];

            for (int i = 0; i < viewersCount; i++)
            {
                Console.WriteLine("\nЗритель " + (i + 1) + ":");

                int filmsCount;
                while (true)
                {
                    filmsCount = ReadInt("Сколько фильмов посмотрел зритель " + (i + 1) + ": ");

                    if (filmsCount >= 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: количество не может быть отрицательным!");
                    }
                }

                viewers[i] = new HashSet<string>();

                for (int j = 0; j < filmsCount; j++)
                {
                    string film = ReadString("  Фильм " + (j + 1) + ": ");
                    viewers[i].Add(film);
                }
            }

            HashSet<string> watchedByAll;
            HashSet<string> watchedBySome;
            HashSet<string> watchedByNone;

            CollectionProcessor.AnalyzeFilmViews(viewers, allFilms,
                out watchedByAll, out watchedBySome, out watchedByNone);

            Console.Write("\nПосмотрели ВСЕ: ");
            PrintSet(watchedByAll);

            Console.Write("Посмотрели НЕКОТОРЫЕ: ");
            PrintSet(watchedBySome);

            Console.Write("Не посмотрел НИКТО: ");
            PrintSet(watchedByNone);
            Console.WriteLine();

            // ===== ЗАДАНИЕ 9 =====
            Console.WriteLine("--- Задание 9: Звонкие согласные в тексте ---");

            string programPath = AppDomain.CurrentDomain.BaseDirectory;
            string file9 = programPath + "russian_text.txt";

            CollectionProcessor.PrintFrequentVoicedConsonants(file9);

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}