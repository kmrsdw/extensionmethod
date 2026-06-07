using System;

class Program
{
    static void Main()
    {
        int n = 21;
        Console.WriteLine($"{n} является числом Фибоначчи? {n.IsFibonacci()}");

        string sentence = "Это тестовая строка с словами";
        Console.WriteLine($"Количество слов: {sentence.WordCount()}");
        Console.WriteLine($"Длина последнего слова: {sentence.LengthOfLastWord()}");
    }
}
