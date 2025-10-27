//Лаба Шаги:
//void SayHello() => Console.WriteLine("Hello");
//SayHello();

//void myGame() => Console.WriteLine("GTA VI");
//myGame();

//Console.WriteLine("Введите свое имя: ");
//string name = Console.ReadLine();
//Console.Write("Введите ваш язык (русский, английский, немецский): ");

//string language = Console.ReadLine().ToLower();
//void SkyHelloRu() => Console.WriteLine($"Привет {name}!");
//void SkyHelloEn() => Console.WriteLine($"Hello {name}!");
//void SkyHelloDe() => Console.WriteLine($"Guten tag {name}!");
//switch (language)
//{
//    case "русский": SkyHelloRu(); break;
//    case "английский":SkyHelloEn(); break;
//    case "немецский":SkyHelloDe(); break;
//    default: Console.WriteLine("Язык не найден");
//        break;
//}

//void print(string messaage)
//{
//    Console.WriteLine(messaage);
//}
//print("Hello");

//void Sum(int x, int y)
//{
//    int result = x + y;
//    Console.WriteLine(result);
//}
//Sum(19, 23);
//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());

//void PrintPerson(string personName , int age , string vuz)
//{

//    Console.WriteLine($"Имя: {personName} , возраст  {age} , вуз {vuz}");
//}
//PrintPerson(vuz: "ВФ Волгу", age: 18, personName: "Иван");

//string GetMessage()  => "Hello";

//int GetNumber()
//{
//    return 10;
//}


//Console.WriteLine(GetMessage());
//int number = Convert.ToInt32
//    (Console.ReadLine());
//void Checkalue(int number);
//{
//    if (number < 0)
//    {
//        Console.WriteLine("Число отрицательное");
//        return;
//    }
//    Console.WriteLine("Число положительное");
//}
//CheckValue(number);

//Random random = new();
//int number = random.Next(1 ,100);
//Console.WriteLine(number);

//void ShowWelcomeMessage() => Console.WriteLine("Здраствуйте!");
//void ShowGoodbayMessage() => Console.WriteLine("Досвидание");
//string GetWeather()
//{
//    string[] weather = ["Солнечно", "Пасмурно", "Дождливо", "Ураган"];
//    Random random = new Random();
//    int index = random.Next(weather.Length);
//    return weather{ index};
//}
//ShowWelcomeMessage();
//Console.WriteLine...


//int Factorial(int n)
//{
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);
//}
//Console.WriteLine(Factorial(5));
//void Compare(int[] numbers1, int[] numbers2)
//{
//    int Sum(int[] numbers)
//    {
//        int result = 0;
//        foreach (int number in numbers)
//            result += number;
//        return result;
//    }

//    int sum1 = Sum(numbers1);
//    int sum2 = Sum(numbers2);

//    if (sum1 > sum2) Console.WriteLine("Первый массив больше");
//    else if (sum1 < sum2) Console.WriteLine("Второй массив больше");
//    else Console.WriteLine("Массивы равны");
//}
//void GreetUser(string name) => Console.WriteLine($"Привет, {name}!");
//int AddNumbers(int a, int b) => a + b;
//bool IsEven(int n) => n % 2 == 0;
//int FindMax(int[] arr) => arr.Max();
//double CelsiusToFahrenheit(double c) => c * 9 / 5 + 32;
//int SumPositive(int[] numbers)
//{
//    int limit = 0;
//    int result = 0;

//    foreach (int number in numbers)
//    {
//        if (IsPassed(number, limit)) result += number;
//    }
//    return result;

//    static bool IsPassed(int number, int lim)
//    {
//        return number > lim;
//    }
//}

//Задания
//Задание 1
//1) Ничего
// 2) void ShowWelcomeMessage()
// 3) Метод вызовет ошибку компиляции
// 4) void PrintNumber(int number)
// 5) PrintMessage('Hello, World!')


// Задание 2
//void GreetUser(string userName)
//{
//    Console.WriteLine($"Привет, {userName}! Добро пожаловать в программу!");
//}
//GreetUser("Денис");


// Задание 3
//int AddNumbers(int a, int b)
//{
//    return a + b;
//}
//Console.WriteLine($"Сумма 5 и 3: {AddNumbers(5, 3)}");


// Задание 4
//bool IsEven(int number)
//{
//    return number % 2 == 0;
//}
//Console.WriteLine($"4 четное: {IsEven(4)}");
//Console.WriteLine($"5 четное: {IsEven(5)}");


// Задание 5
//int FindMax(int[] numbers)
//{
//    int max = numbers[0];
//    for (int i = 1; i < numbers.Length; i++)
//    {
//        if (numbers[i] > max)
//            max = numbers[i];
//    }
//    return max;
//}
//int[] testArray = [1, 5, 3, 9, 2];
//Console.WriteLine($"Максимум в массиве: {FindMax(testArray)}");


// Задание 6
//double ConvertCelsiusToFahrenheit(double celsius)
//{
//    return celsius * 9 / 5 + 32;
//}
//Console.WriteLine($"25°C в Фаренгейтах: {ConvertCelsiusToFahrenheit(25)}");


// Задание 7
//int CountVowels(string text)
//{
//    int count = 0;
//    string vowels = "aeiouаеёиоуыэюя";
//    foreach (char c in text.ToLower())
//    {
//        if (vowels.Contains(c))
//            count++;
//    }
//    return count;
//}
//Console.WriteLine($"Гласных в 'Hello World': {CountVowels("Hello World")}");


// Задание 8
//string GeneratePassword(int length)
//{
//    Random rand = new Random();
//    string chars = "abcdwijfsyucnm1234567890";
//    char[] password = new char[length];
//    for (int i = 0; i < length; i++)
//    {
//        password[i] = chars[rand.Next(chars.Length)];
//    }
//    return new string(password);
//}
//Console.WriteLine($"Случайный пароль: {GeneratePassword(8)}");


// Задание 9
//bool IsPalindrome(string text)
//{
//    string cleaned = text.Replace(" ", "").ToLower();
//    for (int i = 0; i < cleaned.Length / 2; i++)
//    {
//        if (cleaned[i] != cleaned[cleaned.Length - 1 - i])
//            return false;
//    }
//    return true;
//}
//Console.WriteLine($"'галупци давай' палиндром: {IsPalindrome("галупци давай")}");


// Задание 10
//int[] ReverseArray(int[] array)
//{
//    int[] reversed = new int[array.Length];
//    for (int i = 0; i < array.Length; i++)
//    {
//        reversed[i] = array[array.Length - 1 - i];
//    }
//    return reversed;
//}
//int[] original = [1, 2, 3, 4, 5];
//int[] reversed = ReverseArray(original);
//Console.WriteLine($"Развернутый массив: [{string.Join(", ", reversed)}]");


// Задание 11
//void Calculator()
//{
//    double Add(double a, double b) => a + b;
//    double Subtract(double a, double b) => a - b;
//    double Multiply(double a, double b) => a * b;
//    double Divide(double a, double b) => b != 0 ? a / b : double.NaN;

//    Console.WriteLine("1. Сложение");
//    Console.WriteLine("2. Вычитание");
//    Console.WriteLine("3. Умножение");
//    Console.WriteLine("4. Деление");
//    Console.Write("Выберите операцию: ");
//    int choice = Convert.ToInt32(Console.ReadLine());

//    Console.Write("Введите первое число: ");
//    double num1 = Convert.ToDouble(Console.ReadLine());
//    Console.Write("Введите второе число: ");
//    double num2 = Convert.ToDouble(Console.ReadLine());

//    switch (choice)
//    {
//        case 1: Console.WriteLine($"Результат: {Add(num1, num2)}"); break;
//        case 2: Console.WriteLine($"Результат: {Subtract(num1, num2)}"); break;
//        case 3: Console.WriteLine($"Результат: {Multiply(num1, num2)}"); break;
//        case 4: Console.WriteLine($"Результат: {Divide(num1, num2)}"); break;
//        default: Console.WriteLine("Неверный выбор"); break;
//    }
//}
//Calculator();


// Задание 12
bool IsPrime(int n)
{
    if (n < 2) return false;
    for (int i = 2; i <= Math.Sqrt(n); i++)
    {
        if (n % i == 0) return false;
    }
    return true;
}

void PrintPrimesUpTo(int n)
{
    Console.Write($"Простые числа до {n}: ");
    for (int i = 2; i <= n; i++)
    {
        if (IsPrime(i))
            Console.Write(i + " ");
    }
    Console.WriteLine();
}
PrintPrimesUpTo(20);