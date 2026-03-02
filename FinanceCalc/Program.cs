namespace FinanceCalc
{
    
        class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ФИНАНСОВЫЙ КАЛЬКУЛЯТОР ===");
                Console.WriteLine("1. Расчет кредита");
                Console.WriteLine("2. Конвертер валют");
                Console.WriteLine("3. Калькулятор вкладов");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите опцию: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CalculateCredit();
                        break;
                    case "2":
                        CurrencyConverter();
                        break;
                    case "3":
                        DepositCalculator();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Некорректный выбор. Нажмите Enter для повторного ввода.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void CalculateCredit()
        {
            Console.Clear();
            Console.WriteLine("--- Расчет кредита ---");
            Console.Write("Введите сумму кредита (руб): ");
            if (!double.TryParse(Console.ReadLine(), out double principal) || principal < 0)
            {
                Console.WriteLine("Ошибка ввода. Нажмите Enter для возврата в меню.");
                Console.ReadLine();
                return;
            }

            Console.Write("Введите срок кредита (месяцев): ");
            if (!int.TryParse(Console.ReadLine(), out int months) || months <= 0)
            {
                Console.WriteLine("Ошибка ввода. Нажмите Enter для возврата в меню.");
                Console.ReadLine();
                return;
            }

            Console.Write("Введите процентную ставку (% годовых): ");
            if (!double.TryParse(Console.ReadLine(), out double rate) || rate < 0)
            {
                Console.WriteLine("Ошибка ввода. Нажмите Enter для возврата в меню.");
                Console.ReadLine();
                return;
            }

            double monthlyRate = rate / 100 / 12;
            double monthlyPayment = principal * monthlyRate / (1 - Math.Pow(1 + monthlyRate, -months));
            double totalPayment = monthlyPayment * months;
            double overpayment = totalPayment - principal;

            Console.WriteLine($"\nЕжемесячный платеж: {monthlyPayment:F2} руб");
            Console.WriteLine($"Общая сумма выплат: {totalPayment:F2} руб");
            Console.WriteLine($"Переплата по кредиту: {overpayment:F2} руб");
            Console.WriteLine("\nНажмите Enter для возврата в меню.");
            Console.ReadLine();
        }

        static void CurrencyConverter()
        {
            Console.Clear();
            Console.WriteLine("--- Конвертер валют ---");
            Console.Write("Введите исходную валюту (RUB, USD, EUR): ");
            string from = Console.ReadLine()?.ToUpper();

            Console.Write("Введите целевую валюту (RUB, USD, EUR): ");
            string to = Console.ReadLine()?.ToUpper();

            Console.Write("Введите сумму: ");
            if (!double.TryParse(Console.ReadLine(), out double amount) || amount < 0)
            {
                Console.WriteLine("Ошибка ввода. Нажмите Enter для возврата в меню.");
                Console.ReadLine();
                return;
            }

            double result = 0;
            if (from == to)
            {
                result = amount;
            }
            else if ((from == "USD" && to == "RUB") || (from == "2" && to == "1")) result = amount * 90.0;
            else if ((from == "EUR" && to == "RUB") || (from == "3" && to == "1")) result = amount * 98.5;
            else if ((from == "EUR" && to == "USD") || (from == "3" && to == "2")) result = amount * 1.09;
            else if ((from == "RUB" && to == "USD" )|| (from == "1" && to == "2")) result = amount / 90.0;
            else if ((from == "RUB" && to == "EUR" )|| (from == "1" && to == "3")) result = amount / 98.5;
            else if ((from == "USD" && to == "EUR") || (from == "2" && to == "3")) result = amount / 1.09;
            else
            {
                Console.WriteLine("Ошибка: недопустимая валюта.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"\nРезультат конвертации: {result:F2} {to}");
            Console.WriteLine("Нажмите Enter для возврата в меню.");
            Console.ReadLine();
        }

        static void DepositCalculator()
        {
            Console.Clear();
            Console.WriteLine("--- Калькулятор вкладов ---");
            Console.Write("Введите сумму вклада (руб): ");
            if (!double.TryParse(Console.ReadLine(), out double principal) || principal < 0)
            {
                Console.WriteLine("Ошибка ввода. Нажмите Enter для возврата в меню.");
                Console.ReadLine();
                return;
            }

            Console.Write("Введите срок вклада (месяцев): ");
            if (!int.TryParse(Console.ReadLine(), out int months) || months <= 0)
            {
                Console.WriteLine("Ошибка ввода. Нажмите Enter для возврата в меню.");
                Console.ReadLine();
                return;
            }

            Console.Write("Введите процентную ставку (% годовых): ");
            if (!double.TryParse(Console.ReadLine(), out double rate) || rate < 0)
            {
                Console.WriteLine("Ошибка ввода. Нажмите Enter для возврата в меню.");
                Console.ReadLine();
                return;
            }

            Console.Write("Тип вклада (1 - с капитализацией, 2 - без капитализации): ");
            string type = Console.ReadLine();

            double income = 0;
            double total = 0;

            if (type == "2")
            {
                income = principal * rate * months / 12 / 100;
                total = principal + income;
            }
            else if (type == "1")
            {
                total = principal * Math.Pow(1 + rate / 100 / 12, months);
                income = total - principal;
            }
            else
            {
                Console.WriteLine("Ошибка ввода типа вклада.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"\nДоход по вкладу: {income:F2} руб");
            Console.WriteLine($"Итоговая сумма: {total:F2} руб");
            Console.WriteLine("Нажмите Enter для возврата в меню.");
            Console.ReadLine();
        }
    }
}