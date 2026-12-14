using System;
using System.Text;
using System.Globalization;

namespace CoffeeShop
{
    internal class Program
    {
        const int DrinkCapacity = 100;
        static int[] drinkIds = new int[DrinkCapacity];
        static string[] drinkNames = new string[DrinkCapacity];
        static double[] drinkVolumes = new double[DrinkCapacity];
        static double[] drinkPrices = new double[DrinkCapacity];
        static double[] drinkCosts = new double[DrinkCapacity];
        static int[] drinkSales = new int[DrinkCapacity];
        static bool[] drinkInMenu = new bool[DrinkCapacity];
        static int[] drinkCategoryIds = new int[DrinkCapacity];
        static int drinkCount = 0;
        static int nextDrinkId = 1;
        
        static void Main(string[] args)
        {
            //Встановлення UTF8
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Прапорець роботи головного циклу меню
            bool running = true;
            const int capacity = 100;
            double[] oldDrinkVolumes = new double[capacity];
            int volumeCount = 0;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        RunPriceTabulation();
                        Pause();
                        break;
                    case "3":
                        RunMarginCalculator();
                        Pause();
                        break;
                    case "4":
                        ShowSalesTable();
                        Pause();
                        break;
                    case "5":
                        double vol = ReadDouble("Введіть об'єм напою (л, 0.05..5.0): ", 0.05, 5.0);
                        AddValue(drinkVolumes, ref volumeCount, vol);
                        Console.WriteLine();
                        PrintValuesTable(drinkVolumes, volumeCount);
                        Pause();
                        break;
                    case "6":
                        PrintValuesTable(drinkVolumes, volumeCount);
                        if (volumeCount > 0)
                        {
                            int num = ReadInt("Введіть номер елемента для видалення: ", 1, volumeCount);
                            if (RemoveAt(drinkVolumes, ref volumeCount, num))
                            {
                                Console.WriteLine("Елемент видалено.");
                            }
                            Console.WriteLine();
                            PrintValuesTable(drinkVolumes, volumeCount);
                        }
                        Pause();
                        break;
                    case "7":
                        PrintValuesTable(drinkVolumes, volumeCount);
                        Console.WriteLine();
                        if (TryFindMaxValue(drinkVolumes, volumeCount, out double maxVal, out int maxNum))
                        {
                            Console.WriteLine($"Найбільше значення: {maxVal:F2} (позиція №{maxNum}).");
                        }
                        else
                        {
                            Console.WriteLine("Статистика недоступна: масив порожній.");
                        }
                        Pause();
                        break;
                    case "8":
                        int sampleInt = 20;
                        double[] sampleArr = { 10.0, 25.0, 40.0 };
                        Console.WriteLine($"До викликів: sampleInt = {sampleInt}, sampleArr[1] = {sampleArr[1]:F2}");

                        TryModifyValueType(sampleInt);
                        ModifyArrayElement(sampleArr, 1, 75.0);

                        Console.WriteLine($"Після викликів: sampleInt = {sampleInt}, sampleArr[1] = {sampleArr[1]:F2}");
                        Pause();
                        break;
                    case "9":
                        PrintDrinksTable(
                            drinkIds,
                            drinkNames,
                            drinkVolumes,
                            drinkPrices,
                            drinkCosts,
                            drinkSales,
                            drinkInMenu,
                            drinkCategoryIds,
                            drinkCount);

                        if (drinkCount > 0)
                        {
                            double avgMargin = CalculateAverageMarginPercent(drinkPrices, drinkCosts, drinkCount);
                            Console.WriteLine($"Середня маржинальність напоїв: {avgMargin:F2}%.");
                        }
                        Pause();
                        break;
                    case "10":
                        AddDrinkRecord();
                        Pause();
                        break;
                    case "11":
                        SeedSampleDrinks();
                        Console.WriteLine();
                        PrintDrinksTable(
                            drinkIds,
                            drinkNames,
                            drinkVolumes,
                            drinkPrices,
                            drinkCosts,
                            drinkSales,
                            drinkInMenu,
                            drinkCategoryIds,
                            drinkCount);
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }
        // Додає значення в масив фіксованої довжини та збільшує лічильник через ref
        static void AddValue(double[] values, ref int count, double newValue)
        {
            if (count >= values.Length)
            {
                Console.WriteLine("Масив заповнений, неможливо додати нове значення.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        // Виводить елементи масиву до count таблицею з порядковими номерами
        static void PrintValuesTable(double[] values, int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Список значень порожній.");
                return;
            }

            Console.WriteLine($"{"№",4} | {"Значення",12}");
            Console.WriteLine(new string('-', 21));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} | {values[i],12:F2}");
            }
        }

        // Знаходить найбільше значення та його номер (1..count) через out-параметри
        static bool TryFindMaxValue(double[] values, int count, out double maxValue, out int maxNumber)
        {
            if (count <= 0)
            {
                maxValue = 0.0;
                maxNumber = 0;
                return false;
            }

            maxValue = values[0];
            maxNumber = 1;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxNumber = i + 1;
                }
            }
            return true;
        }
        // Видаляє елемент за номером (1..count), зсуває решту вліво та зменшує count через ref
        static bool RemoveAt(double[] values, ref int count, int number)
        {
            if (number < 1 || number > count)
            {
                Console.WriteLine("Помилка: некоректний номер елемента.");
                return false;
            }

            int index = number - 1;
            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            values[count] = 0.0;
            return true;
        }

        // Демонстрація зміни значимого параметра без ref (змінюється лише копія)
        static void TryModifyValueType(int number)
        {
            number += 50;
        }

        // Демонстрація зміни елемента масиву (посилальний тип - зміна зберігається)
        static void ModifyArrayElement(double[] values, int index, double newVal)
        {
            values[index] = newVal;
        }
        
        // Виведення головного меню застосунку
        static void ShowMenu()
        {
            Console.WriteLine("--- Кав'ярня ---");
            Console.WriteLine("1  - довідка про програму та сутності");
            Console.WriteLine("2  - таблиця вартості кави за об'ємом (табулювання)");
            Console.WriteLine("3  - розрахунок маржинальності позиції меню");
            Console.WriteLine("4  - звіт продажів напоїв по днях (таблиця на два входи)");
            Console.WriteLine("5  - додати значення (об'єм напою, л)");
            Console.WriteLine("6  - видалити значення за номером");
            Console.WriteLine("7  - показати список і статистику (максимум)");
            Console.WriteLine("8  - дослід: значимий параметр vs елемент масиву");
            Console.WriteLine("9  - показати всі напої у меню та підсумок");
            Console.WriteLine("10 - додати новий напій у меню");
            Console.WriteLine("11 - заповнити сховище 6 готовими напоями");
            Console.WriteLine("0  - вихід");
            Console.Write("Ваш вибір: ");
        }
        
        // Метод виведення довідки про тему проєкту, сутності та поля
        static void ShowAbout()
        {
            Console.WriteLine("--- Довідка про застосунок ---");
            Console.WriteLine("Тема №30: Кав'ярня");
            Console.WriteLine("Сутності: Користувач, Напій у меню, Категорія напою (довідник).");
            Console.WriteLine("\nГоловна сутність: «Напій у меню» (8 полів):");
            Console.WriteLine("  1. int    код                   - унікальний ідентифікатор напою");
            Console.WriteLine("  2. string назва                 - назва напою в меню");
            Console.WriteLine("  3. double об'єм                 - об'єм порції (у літрах або мл)");
            Console.WriteLine("  4. double ціна                  - роздрібна ціна продажу (грн)");
            Console.WriteLine("  5. double собівартість          - витрати на приготування (грн)");
            Console.WriteLine("  6. int    кількість продажів    - кількість проданих порцій за день");
            Console.WriteLine("  7. bool   чи є в меню           - наявність напою для замовлення");
            Console.WriteLine("  8. int    код категорії напою   - зовнішній ключ з довідника категорій");
            Console.WriteLine("\nПідсумкові величини:");
            Console.WriteLine("  - Маржинальність кожної позиції: (ціна - собівартість) / ціна * 100%");
            Console.WriteLine("  - Топ продажів: напій з найбільшою кількістю продажів за день.");
        }

        // Метод побудови таблиці продажів на два входи вкладеними циклами
        static void ShowSalesTable()
        {
            Console.WriteLine("--- Звіт продажів напоїв по днях ---");
            // Перевірка коректності введення кількості рядків
            int rows = ReadInt("Введіть кількість позицій напоїв (рядків, 1..50): ", 1, 50);
            int cols = ReadInt("Введіть кількість днів (стовпців, 1..31): ", 1, 31);

            Console.WriteLine();

            int[] colTotals = new int[cols]; // Масив для накопичення підсумків по стовпцях
            int grandTotal = 0; // Загальний підсумок по всій таблиці

            Console.Write($"{"Напій",-12}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{"День " + col,10}");
            }
            Console.WriteLine($"{"Разом",12}");

            Console.WriteLine(new string('-', 12 + cols * 10 + 12));

            // Зовнішній цикл формує рядки (напої)
            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0; // Сума по поточному рядку обнуляється на кожній ітерації
                Console.Write($"{"Напій #" + row,-12}");

                for (int col = 1; col <= cols; col++)
                {
                    int sold = 10 + row * 3 + col * 2; // Обчислення кількості продажів
                    Console.Write($"{sold,10}");

                    rowTotal += sold;
                    colTotals[col - 1] += sold;
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,12}"); // Підсумок рядка в останньому стовпці
            }

            // Виведення нижнього рядка підсумків по стовпцях та загального підсумку
            Console.WriteLine(new string('-', 12 + cols * 10 + 12));
            Console.Write($"{"Разом",-12}");

            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colTotals[col],10}");
            }

            Console.WriteLine($"{grandTotal,12}");
        }
        
        // Безпечне зчитування дійсного числа в заданих межах [min; max]
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    || double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: введіть коректне дробове число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Безпечне зчитування цілого числа в заданих межах [min; max]
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim();

                if (!int.TryParse(raw, out int value))
                {
                    Console.WriteLine("Помилка: введіть коректне ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }
        
        static string ReadNonEmptyString(string prompt)
     {
         while (true)
         {
             Console.Write(prompt);
             string raw = (Console.ReadLine() ?? "").Trim();

             if (string.IsNullOrWhiteSpace(raw))
             {
                 Console.WriteLine("Помилка: значення не може бути порожнім.");
                 continue;
             }

             return raw;
         }
     }

     static bool ReadYesNo(string prompt)
     {
         while (true)
         {
             Console.Write(prompt);
             string raw = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

             if (raw == "так" || raw == "да" || raw == "y" || raw == "yes" || raw == "1")
             {
                 return true;
             }

             if (raw == "ні" || raw == "нет" || raw == "n" || raw == "no" || raw == "0")
             {
                 return false;
             }

             Console.WriteLine("Помилка: введіть «так» або «ні».");
         }
     }

     static void AddDrinkRecord()
        {
            if (drinkCount >= DrinkCapacity)
            {
                Console.WriteLine("Сховище напоїв заповнене (максимум 100 записів).");
                return;
            }

            Console.WriteLine("--- Додавання нового напою в меню ---");
            string name = ReadNonEmptyString("Назва напою: ");
            double volume = ReadDouble("Об'єм порції (л, 0.05..5.0): ", 0.05, 5.0);
            double price = ReadDouble("Роздрібна ціна (грн, 1.0..10000.0): ", 1.0, 10000.0);
            double cost = ReadDouble("Собівартість (грн, 0.0..10000.0): ", 0.0, price);
            int sales = ReadInt("Кількість продажів за день (0..10000): ", 0, 10000);
            bool inMenu = ReadYesNo("Чи є в меню (так/ні): ");
            int categoryId = ReadInt("Код категорії напою (1..50): ", 1, 50);

            if (TryAppendDrink(name, volume, price, cost, sales, inMenu, categoryId))
            {
                Console.WriteLine($"Додано напій №{drinkIds[drinkCount - 1]}: «{drinkNames[drinkCount - 1]}».");
            }
        }

        // Внутрішній помічник для запису одного напою в паралельні масиви
        static bool TryAppendDrink(
            string name,
            double volume,
            double price,
            double cost,
            int sales,
            bool inMenu,
            int categoryId)
        {
            if (drinkCount >= DrinkCapacity)
            {
                return false;
            }

            drinkIds[drinkCount] = nextDrinkId;
            drinkNames[drinkCount] = name;
            drinkVolumes[drinkCount] = volume;
            drinkPrices[drinkCount] = price;
            drinkCosts[drinkCount] = cost;
            drinkSales[drinkCount] = sales;
            drinkInMenu[drinkCount] = inMenu;
            drinkCategoryIds[drinkCount] = categoryId;

            drinkCount++;
            nextDrinkId++;
            return true;
        }

        // Виводить усі наявні записи напоїв таблицею та кількість записів під нею
        static void PrintDrinksTable(
            int[] ids,
            string[] names,
            double[] volumes,
            double[] prices,
            double[] costs,
            int[] sales,
            bool[] inMenu,
            int[] categoryIds,
            int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine(
                $"{"№",4} | {"Назва",-22} | {"Об'єм",7} | {"Ціна",8} | {"Собів.",8} | {"Продажі",7} | {"Меню",4} | {"Кат.",4}");
            Console.WriteLine(new string('-', 82));

            for (int i = 0; i < count; i++)
            {
                string menuMark = inMenu[i] ? "так" : "ні";
                Console.WriteLine(
                    $"{ids[i],4} | {names[i],-22} | {volumes[i],7:F2} | {prices[i],8:F2} | {costs[i],8:F2} | {sales[i],7} | {menuMark,4} | {categoryIds[i],4}");
            }

            Console.WriteLine($"\nЗаписів: {count}.");
        }

        // Заповнює сховище 6 готовими напоями без запитань до користувача
        static void SeedSampleDrinks()
        {
            if (drinkCount > 0)
            {
                Console.WriteLine("Сховище вже містить записи; тестові дані додано поверх наявних.");
            }

            int added = 0;

            if (TryAppendDrink("Еспресо класичний", 0.06, 45.0, 12.0, 64, true, 1)) added++;
            if (TryAppendDrink("Капучино великий", 0.30, 75.0, 22.0, 82, true, 2)) added++;
            if (TryAppendDrink("Лате карамельний", 0.35, 85.0, 26.0, 51, true, 2)) added++;
            if (TryAppendDrink("Американо з молоком", 0.25, 60.0, 15.0, 47, true, 1)) added++;
            if (TryAppendDrink("Матча тонік", 0.30, 95.0, 34.0, 29, false, 3)) added++;
            if (TryAppendDrink("Какао пряне", 0.25, 70.0, 20.0, 38, true, 4)) added++;

            Console.WriteLine($"Додано готових записів: {added} (усього у сховищі: {drinkCount}).");
        }

        // Обчислює середню маржинальність (%) усіх напоїв; нічого не виводить
        static double CalculateAverageMarginPercent(double[] prices, double[] costs, int count)
        {
            if (count <= 0)
            {
                return 0.0;
            }

            double sumMargin = 0.0;
            for (int i = 0; i < count; i++)
            {
                sumMargin += CalculateMarginPercent(prices[i], costs[i]);
            }

            return sumMargin / count;
        }
        
        // Обчислює ціну напою за об'ємом (л) і повертає результат без виведення в консоль
        static double CalculateDrinkPrice(double volume)
        {
            return 35.0 + 120.0 * volume;
        }

        // Обчислює маржинальність позиції у відсотках і повертає результат
        static double CalculateMarginPercent(double price, double cost)
        {
            if (price <= 0)
            {
                return 0.0;
            }

            return ((price - cost) / price) * 100.0;
        }

        // Табулювання вартості напою за заданими початком, кінцем і кроком
        static void TabulatePrice(double from, double to, double step)
        {
            Console.WriteLine($"{"Об'єм (л)",12} | {"Ціна (грн)",14}");
            Console.WriteLine(new string('-', 30));

            for (double v = from; v <= to + 1e-9; v += step)
            {
                double price = CalculateDrinkPrice(v);
                Console.WriteLine($"{v,12:F2} | {price,14:F2}");
            }
        }

        // Зчитує параметри табулювання та запускає побудову таблиці
        static void RunPriceTabulation()
        {
            Console.WriteLine("--- Розрахунок вартості кави залежно від об'єму ---");
            Console.WriteLine("Формула: Ціна = 35 + 120 * V (грн), де V - об'єм у літрах.\n");

            double from = ReadDouble("Введіть початковий об'єм (л, 0.05..2.0): ", 0.05, 2.0);
            double to = ReadDouble("Введіть кінцевий об'єм (л, 0.05..5.0): ", from, 5.0);
            double step = ReadDouble("Введіть крок зміни об'єму (л, 0.01..1.0): ", 0.01, 1.0);

            Console.WriteLine();
            TabulatePrice(from, to, step);
        }

        // Запитує ціну та собівартість, викликає обчислення і виводить маржинальність
        static void RunMarginCalculator()
        {
            Console.WriteLine("--- Розрахунок маржинальності позиції меню ---");
            double price = ReadDouble("Введіть ціну напою (грн, 1..10000): ", 1.0, 10000.0);
            double cost = ReadDouble("Введіть собівартість напою (грн, 0..10000): ", 0.0, price);

            double margin = CalculateMarginPercent(price, cost);
            Console.WriteLine($"\nМаржинальність позиції: {margin:F2}%");
        }
        
        // Метод для паузи та очищення консолі перед поверненням у меню
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}