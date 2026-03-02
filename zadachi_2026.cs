// See https://aka.ms/new-console-template for more information



// Вывести в одну строку все нечётные числа от 11 до 20

int count = 0;
for (int i = 11; i <= 20; i++)
{ 
    if (i % 2 != 0)
    {
        Console.WriteLine(i + " ");
    }
}

// Посчитать, сколько чисел от 1 до 100 включительно кратны 3
for (int i = 1; i <= 100; i++)
{
    if (i % 3 == 0)
    {
        count++;
    }
}
Console.WriteLine("\nКоличество чисел от 1 до 100, кратных 3: " + count);


// Написать программу, которая показывает на экран квадрат числа, введённого пользователем

Console.WriteLine("Введите число:");

int number = Convert.ToInt32(Console.ReadLine());

int square = number * number; 

Console.WriteLine($"Квадрат числа {number} = {square}");

Console.ReadKey();

while (number <= 1000)
{
    Console.WriteLine(number);
    number = number * 2;
}

Console.ReadKey();


// Запросить пароль (целое число) до тех пор, пока не будет введён правильный пароль.

int correctPassword = 1234; // правильный пароль
int userInput;

Console.WriteLine("Введите пароль:");

do
{
    userInput = Convert.ToInt32(Console.ReadLine());

    if (userInput != correctPassword)
    {
        Console.WriteLine("Неверный пароль. Попробуйте снова:");
    }
}
while (userInput != correctPassword);

Console.WriteLine("Пароль верный! Доступ разрешён.");
Console.ReadKey();


// Вычислить сумму квадратов цифр в введённом числе
Console.WriteLine("Введите число:");
 
int number = Convert.ToInt32(Console.ReadLine());
int sum = 0; 
int originalNumber = number; // сохраняем оригинал для вывода

// Пока число не станет равным 0
while (number > 0)
{
    int digit = number % 10;        // получаем последнюю цифру
    sum = sum + digit * digit;      // прибавляем квадрат цифры
    number = number / 10;           // отбрасываем последнюю цифру
}

Console.WriteLine($"Сумма квадратов цифр числа {originalNumber} = {sum}");
Console.ReadKey();
