using System;
using System.Collections.Generic;
using System.Globalization;

/// <summary>
/// Обыкновенная дробь. Всегда хранится в несократимом виде, знаменатель > 0.
/// </summary>
class Fraction
{
    private int numerator;
    private int denominator;

    // ---------- Задачи 1-2: поля и конструктор ----------

    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!");

        this.numerator = numerator;
        this.denominator = denominator;

        Simplify();
    }

    public int Numerator => numerator;
    public int Denominator => denominator;

    // ---------- Вспомогательные методы ----------

    private static long GCD(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    // Создаёт дробь из long-значений с проверкой на выход за пределы int
    private static Fraction FromLong(long n, long d)
    {
        if (d == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!");

        long g = GCD(n, d);
        if (g != 0)
        {
            n /= g;
            d /= g;
        }

        if (d < 0)
        {
            n = -n;
            d = -d;
        }

        if (n > int.MaxValue || n < int.MinValue || d > int.MaxValue)
            throw new OverflowException("Результат слишком большой для хранения в int.");

        return new Fraction((int)n, (int)d);
    }

    // ---------- Задача 8: сокращение ----------

    public void Simplify()
    {
        long n = numerator;
        long d = denominator;

        long gcd = GCD(n, d);
        if (gcd != 0)
        {
            n /= gcd;
            d /= gcd;
        }

        if (d < 0)
        {
            n = -n;
            d = -d;
        }

        if (n > int.MaxValue || n < int.MinValue || d > int.MaxValue)
            throw new OverflowException("Число слишком большое.");

        numerator = (int)n;
        denominator = (int)d;
    }

    // ---------- Задачи 4-7: арифметика ----------

    public Fraction Add(Fraction other)
    {
        return FromLong(
            (long)numerator * other.denominator + (long)other.numerator * denominator,
            (long)denominator * other.denominator);
    }

    public Fraction Subtract(Fraction other)
    {
        return FromLong(
            (long)numerator * other.denominator - (long)other.numerator * denominator,
            (long)denominator * other.denominator);
    }

    public Fraction Multiply(Fraction other)
    {
        return FromLong(
            (long)numerator * other.numerator,
            (long)denominator * other.denominator);
    }

    public Fraction Divide(Fraction other)
    {
        if (other.numerator == 0)
            throw new DivideByZeroException("Делить на ноль нельзя!");

        return FromLong(
            (long)numerator * other.denominator,
            (long)denominator * other.numerator);
    }

    // ---------- Задача 9: сравнение ----------
    // Возвращает -1, если this < other; 0, если равны; 1, если this > other

    public int Compare(Fraction other)
    {
        long left = (long)numerator * other.denominator;
        long right = (long)other.numerator * denominator;

        return left.CompareTo(right);
    }

    // ---------- Задача 10: смешанное число ----------

    public string ToMixedNumber()
    {
        int whole = numerator / denominator;
        int remainder = Math.Abs(numerator % denominator);

        if (remainder == 0)
            return whole.ToString();

        if (whole == 0)
            return $"{numerator}/{denominator}";

        return $"{whole} {remainder}/{denominator}";
    }

    // ---------- Задача 3: вывод ----------

    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }

    // ---------- Дополнительные задачи ----------

    // Десятичная запись
    public double ToDecimal()
    {
        return (double)numerator / denominator;
    }

    // Обратная дробь
    public Fraction Reciprocal()
    {
        if (numerator == 0)
            throw new DivideByZeroException("У нуля нет обратной дроби!");

        return FromLong(denominator, numerator);
    }

    // Возведение в целую степень (в том числе отрицательную)
    public Fraction Power(int exponent)
    {
        if (exponent == 0)
            return new Fraction(1, 1);

        Fraction baseFraction = exponent > 0 ? this : Reciprocal();
        int times = Math.Abs(exponent);

        Fraction result = new Fraction(1, 1);
        for (int i = 0; i < times; i++)
            result = result.Multiply(baseFraction);

        return result;
    }

    // Правильная дробь: |числитель| < знаменатель
    public bool IsProper()
    {
        return Math.Abs((long)numerator) < denominator;
    }

    // ---------- Перегрузка операторов ----------

    public static Fraction operator +(Fraction a, Fraction b) => a.Add(b);
    public static Fraction operator -(Fraction a, Fraction b) => a.Subtract(b);
    public static Fraction operator *(Fraction a, Fraction b) => a.Multiply(b);
    public static Fraction operator /(Fraction a, Fraction b) => a.Divide(b);

    public static bool operator ==(Fraction a, Fraction b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Compare(b) == 0;
    }

    public static bool operator !=(Fraction a, Fraction b) => !(a == b);

    // Пара к перегрузке == и !=
    public override bool Equals(object obj)
    {
        return obj is Fraction other && this == other;
    }

    public override int GetHashCode()
    {
        // Дробь всегда несократима, поэтому хэш по полям корректен
        return HashCode.Combine(numerator, denominator);
    }
}

class Program
{
    // История вычислений
    static readonly List<string> history = new List<string>();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        bool again;
        do
        {
            Console.WriteLine("================================");
            Console.WriteLine("       КАЛЬКУЛЯТОР ДРОБЕЙ");
            Console.WriteLine("================================");

            Console.WriteLine();
            Console.WriteLine("Введите первую дробь:");
            Fraction f1 = ReadFraction();

            Console.WriteLine();
            Console.WriteLine("Выберите операцию:");
            Console.WriteLine("1. Сложение");
            Console.WriteLine("2. Вычитание");
            Console.WriteLine("3. Умножение");
            Console.WriteLine("4. Деление");
            Console.WriteLine("5. Сравнение");
            Console.WriteLine("6. Сокращение");
            Console.WriteLine("7. Возведение в степень (первая дробь)");
            Console.WriteLine("8. Обратная дробь (первая дробь)");
            Console.WriteLine("9. Информация о дроби (первая дробь)");
            Console.WriteLine("10. Показать историю вычислений");
            Console.WriteLine();

            int choice = ReadInt("Ваш выбор: ", 1, 10);

            try
            {
                ProcessChoice(choice, f1);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.WriteLine();
            again = AskYesNo("Продолжить работу? (Да / Нет): ");
            Console.WriteLine();
        }
        while (again);

        if (history.Count > 0)
        {
            Console.WriteLine("История вычислений за сеанс:");
            PrintHistory();
        }

        Console.WriteLine("До свидания!");
    }

    static void ProcessChoice(int choice, Fraction f1)
    {
        string record;

        switch (choice)
        {
            case 1:
            case 2:
            case 3:
            case 4:
            {
                Console.WriteLine();
                Console.WriteLine("Введите вторую дробь:");
                Fraction f2 = ReadFraction();

                Fraction result;
                string sign;

                if (choice == 1) { result = f1 + f2; sign = "+"; }
                else if (choice == 2) { result = f1 - f2; sign = "-"; }
                else if (choice == 3) { result = f1 * f2; sign = "*"; }
                else { result = f1 / f2; sign = "÷"; }

                record = $"{f1} {sign} {f2} = {result}";
                Console.WriteLine();
                Console.WriteLine("Результат: " + record);

                if (!result.IsProper() && result.Denominator != 1)
                    Console.WriteLine("Смешанное число: " + result.ToMixedNumber());

                Console.WriteLine("Десятичная запись: " + FormatDecimal(result));
                break;
            }

            case 5:
            {
                Console.WriteLine();
                Console.WriteLine("Введите вторую дробь:");
                Fraction f2 = ReadFraction();

                int cmp = f1.Compare(f2);
                string sign = cmp > 0 ? ">" : cmp < 0 ? "<" : "=";

                record = $"{f1} {sign} {f2}";
                Console.WriteLine();
                Console.WriteLine("Результат: " + record);
                Console.WriteLine(f1 == f2 ? "Дроби равны." : "Дроби не равны.");
                break;
            }

            case 6:
            {
                // Дробь, введённая пользователем, уже сокращена конструктором.
                // Чтобы показать сокращение, просим ввести дробь ещё раз «сырыми» числами.
                Console.WriteLine();
                Console.WriteLine("Введите дробь для сокращения (без предварительного сокращения):");
                int n = ReadInt("Числитель: ");
                int d = ReadNonZeroInt("Знаменатель: ");

                Fraction simplified = new Fraction(n, d);
                record = $"{n}/{d} = {simplified}";
                Console.WriteLine();
                Console.WriteLine("Результат: " + record);
                break;
            }

            case 7:
            {
                int exp = ReadInt("Введите целую степень: ");
                Fraction result = f1.Power(exp);

                record = $"({f1})^{exp} = {result}";
                Console.WriteLine();
                Console.WriteLine("Результат: " + record);
                Console.WriteLine("Десятичная запись: " + FormatDecimal(result));
                break;
            }

            case 8:
            {
                Fraction result = f1.Reciprocal();

                record = $"1 / ({f1}) = {result}";
                Console.WriteLine();
                Console.WriteLine("Результат: " + record);
                break;
            }

            case 9:
            {
                Console.WriteLine();
                Console.WriteLine($"Дробь: {f1}");
                Console.WriteLine("Вид: " + (f1.IsProper() ? "правильная" : "неправильная"));
                Console.WriteLine("Смешанное число: " + f1.ToMixedNumber());
                Console.WriteLine("Десятичная запись: " + FormatDecimal(f1));

                record = $"Информация о {f1}: " +
                         (f1.IsProper() ? "правильная" : "неправильная") +
                         $", {f1.ToMixedNumber()}, {FormatDecimal(f1)}";
                break;
            }

            default: // 10
            {
                Console.WriteLine();
                PrintHistory();
                return; // в историю саму историю не пишем
            }
        }

        history.Add(record);
    }

    // ---------- Ввод данных с проверкой ----------

    static Fraction ReadFraction()
    {
        int n = ReadInt("Числитель: ");
        int d = ReadNonZeroInt("Знаменатель: ");
        return new Fraction(n, d);
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();

            if (int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= min && value <= max)
                return value;

            if (min == int.MinValue && max == int.MaxValue)
                Console.WriteLine("Ошибка: введите целое число.");
            else
                Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
        }
    }

    static int ReadNonZeroInt(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value != 0)
                return value;

            Console.WriteLine("Ошибка: знаменатель не может быть равен нулю.");
        }
    }

    static bool AskYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string answer = (Console.ReadLine() ?? "").Trim().ToLower();

            if (answer == "да" || answer == "д" || answer == "yes" || answer == "y")
                return true;
            if (answer == "нет" || answer == "н" || answer == "no" || answer == "n")
                return false;

            Console.WriteLine("Пожалуйста, ответьте «Да» или «Нет».");
        }
    }

    // ---------- Вывод ----------

    static string FormatDecimal(Fraction f)
    {
        return f.ToDecimal().ToString("0.######", CultureInfo.InvariantCulture);
    }

    static void PrintHistory()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("История пока пуста.");
            return;
        }

        for (int i = 0; i < history.Count; i++)
            Console.WriteLine($"{i + 1}. {history[i]}");
    }
}
