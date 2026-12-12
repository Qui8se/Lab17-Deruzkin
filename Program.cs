//  Шаг 7

int[] scores = new int[7];

for (int i = 0; i < scores.Length; i++)
{
    Console.Write($"Результат {i + 1}: ");
    scores[i] = Convert.ToInt32(Console.ReadLine());
}


int SumArray(int[] numbers)
{
    int sum = 0;

    foreach (int number in numbers)
    {
        sum += number;
    }

    return sum;
}
Console.WriteLine($"Сумма: {SumArray(scores)}");




int[] numbers = { -10, -3, -20 };

int FindMax(int[] numbers)
{
    int max = numbers[0];

    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] > max)
        {
            max = numbers[i];
        }
    }

    return max;
}




int FindMin(int[] numbers)
{
    int min = numbers[0];

    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] < min)
        {
            min = numbers[i];
        }
    }

    return min;
}
Console.WriteLine($"Минимум: {FindMin(scores)}");
Console.WriteLine($"Максимум: {FindMax(scores)}");



int CountAtLeast(int[] numbers, int limit)
{
    int count = 0;

    foreach (int number in numbers)
    {
        if (number >= limit)
        {
            count++;
        }
    }

    return count;
}
Console.WriteLine($"Результаты 50+ {CountAtLeast(scores, 50)}");





Console.WriteLine("Какой результат найти: ");
int target = int.Parse(Console.ReadLine());

int FindIndex(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return i;
        }
    }
    return -1;
}
Console.WriteLine(FindIndex(scores, target));

if (FindIndex(scores, target) == -1)
{
    Console.WriteLine("Результат не найден");
}
else
{
    Console.WriteLine($"Первый индекс: {FindIndex(scores, target)}");
}






double CalculateAverage(int[] numbers)
{
    return (double)SumArray(numbers) / numbers.Length;
}
int[] values = { 1, 2 };
Console.WriteLine(CalculateAverage(values));
