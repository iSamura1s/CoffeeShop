using System;
using System.Text;

namespace CoffeeShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            while (running)
            {
                Console.WriteLine("--- Кав'ярня ---");
                Console.WriteLine("1 - довідка про програму та сутності");
                Console.WriteLine("2 - таблиця вартості кави за об'ємом (табулювання)");
                Console.WriteLine("3 - звіт продажів напоїв по днях (таблиця на два входи)");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowVolumePriceTable();
                        Pause();
                        break;
                    case "3":
                        Console.WriteLine("Поки не зроблено.");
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

        static void ShowVolumePriceTable()
        {
            Console.WriteLine("--- Розрахунок вартості кави залежно від об'єму ---");
            Console.WriteLine("Формула: Ціна = 35 + 120 * V (грн), де V — об'єм у літрах.\n");

            double from = 0.20;
            double to = 1.00;
            double step = 0.10;

            Console.WriteLine($"{"Об'єм (л)",12} | {"Ціна (грн)",14}");
            Console.WriteLine(new string('-', 30));

            for (double v = from; v <= to + 1e-9; v += step)
            {
                double price = 35.0 + 120.0 * v;
                Console.WriteLine($"{v,12:F2} | {price,14:F2}");
            }
        }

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

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}