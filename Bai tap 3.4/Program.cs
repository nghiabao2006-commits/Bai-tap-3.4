using System;

class Program
{
    // Bai tap 1: Calculator
    static void Calculator()
    {
        Console.Clear();

        Console.WriteLine("=== CALCULATOR ===");

        Console.Write("Nhap so thu nhat a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhap so thu hai b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhap phep toan (+, -, *, /, %): ");
        char op = char.Parse(Console.ReadLine());

        try
        {
            double result = op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' => b == 0
                    ? throw new DivideByZeroException()
                    : a / b,
                '%' => b == 0
                    ? throw new DivideByZeroException()
                    : a % b,
                _ => throw new InvalidOperationException("Phep toan khong hop le!")
            };

            Console.WriteLine($"Ket qua: {result:F2}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Loi: Khong the chia cho 0!");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Loi: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Nhan phim bat ky de quay lai Menu...");
        Console.ReadKey();
    }


    // Bai tap 2: Phuong trinh bac 2
    static void QuadraticEquation()
    {
        Console.Clear();

        Console.WriteLine("=== PHUONG TRINH BAC 2 ===");

        Console.Write("Nhap he so a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhap he so b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhap he so c: ");
        double c = double.Parse(Console.ReadLine());

        if (a == 0)
        {
            if (b == 0)
            {
                if (c == 0)
                {
                    Console.WriteLine("Phuong trinh co vo so nghiem.");
                }
                else
                {
                    Console.WriteLine("Phuong trinh vo nghiem.");
                }
            }
            else
            {
                double x = -c / b;
                Console.WriteLine($"Phuong trinh co mot nghiem: x = {x:F2}");
            }
        }
        else
        {
            double delta = b * b - 4 * a * c;

            if (delta > 0)
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                Console.WriteLine("Phuong trinh co hai nghiem phan biet:");
                Console.WriteLine($"x1 = {x1:F2}");
                Console.WriteLine($"x2 = {x2:F2}");
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);

                Console.WriteLine($"Phuong trinh co nghiem kep: x = {x:F2}");
            }
            else
            {
                Console.WriteLine("Phuong trinh vo nghiem.");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Nhan phim bat ky de quay lai Menu...");
        Console.ReadKey();
    }


    // Kiem tra so nguyen to
    static bool IsPrime(int n)
    {
        if (n < 2)
            return false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }


    // Kiem tra so hoan hao
    static bool IsPerfectNumber(int n)
    {
        if (n <= 1)
            return false;

        int sum = 1;

        for (int i = 2; i <= n / 2; i++)
        {
            if (n % i == 0)
                sum += i;
        }

        return sum == n;
    }


    // In day Fibonacci
    static void PrintFibonacci(int n)
    {
        int a = 0;
        int b = 1;

        Console.Write($"Fibonacci {n} so: ");

        for (int i = 0; i < n; i++)
        {
            Console.Write(a);

            if (i < n - 1)
                Console.Write(", ");

            int next = a + b;
            a = b;
            b = next;
        }

        Console.WriteLine();
    }


    // Bai tap 3: So nguyen to, so hoan hao va Fibonacci
    static void NumberAndFibonacci()
    {
        Console.Clear();

        Console.WriteLine("=== SO NGUYEN TO, SO HOAN HAO VA FIBONACCI ===");

        Console.Write("Nhap so nguyen duong N: ");
        int n = int.Parse(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("N phai la so nguyen duong!");
        }
        else
        {
            if (IsPrime(n))
            {
                Console.WriteLine($"{n} la so nguyen to!");
            }
            else
            {
                Console.WriteLine($"{n} khong la so nguyen to.");
            }

            if (IsPerfectNumber(n))
            {
                Console.WriteLine($"{n} la so hoan hao!");
            }
            else
            {
                Console.WriteLine($"{n} khong la so hoan hao.");
            }

            PrintFibonacci(n);
        }

        Console.WriteLine();
        Console.WriteLine("Nhan phim bat ky de quay lai Menu...");
        Console.ReadKey();
    }


    // Hien thi Menu
    static void ShowMenu()
    {
        Console.Clear();

        Console.WriteLine(" ");
        Console.WriteLine("       CHUONG TRINH BAI TAP 3");
        Console.WriteLine(" ");
        Console.WriteLine("1. Chay Bai tap 1 (Calculator)");
        Console.WriteLine("2. Chay Bai tap 2 (Phuong trinh bac 2)");
        Console.WriteLine("3. Chay Bai tap 3 (So nguyen to & Fibonacci)");
        Console.WriteLine("0. Thoat chuong trinh");
        Console.WriteLine(" ");
    }


    static void Main()
    {
        int choice;

        do
        {
            ShowMenu();

            Console.Write("Nhap lua chon cua ban: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Calculator();
                    break;

                case 2:
                    QuadraticEquation();
                    break;

                case 3:
                    NumberAndFibonacci();
                    break;

                case 0:
                    Console.Clear();
                    Console.WriteLine("Da thoat chuong trinh!");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    Console.WriteLine("Nhan phim bat ky de tiep tuc...");
                    Console.ReadKey();
                    break;
            }

        } while (choice != 0);
    }
}