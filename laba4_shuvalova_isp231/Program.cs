int[] numbers = [1, 2, 3, 4, 5];
int[] numbers2 = new int[5] { 1, 2, 3, 4, 5 };
numbers[0] = 7;
Console.WriteLine(numbers[1]);
Console.WriteLine(numbers.Length);
foreach (var i in numbers)
{
    Console.WriteLine(i);
}

object[] text = [1, 2, 3, "vasya"];
dynamic[] txt = [1, 2, 3, "vasya"]; //python

//списки
List<string> people = ["vasya", "petya"];
List<string> people2 = new List<string> { "vasya", "petya" };

Console.WriteLine(people.Count);
foreach (var i in people)
{
    Console.WriteLine(i);
}
people.Add("kolya");
people.Clear();
people.Remove("kolya");
people.RemoveAt(1);
people.Insert(0, "sasha");


//6.1
int[] numbers61 = [-1, -2, -3, 4, 5, 6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
int result = 0;
foreach(int i in numbers61)
{
    if (i > 0)
        result++;
}
Console.WriteLine(result);


//6.2
int[] numbers6 = [-1, -2, -3, 4, 5, 6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
int n = numbers6.Length;
int k = n / 2;
int temp;

for (int i = 0; i < k; i++)
{
    temp = numbers6[i];
    numbers6[i] = numbers6[n - i - 1];
    numbers6[n - i - 1] = temp;

}
foreach (int i in numbers)
{
    Console.WriteLine($"{i} \t");
}



int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
int temp1;
for (int i = 0; i < nums.Length - 1; i++)
{
    for (int j = i +1; j < nums.Length; j++)
    {
        if (nums[i] > nums[j])
        {
            temp1 = nums[i];
            nums[i] = nums[j];
            nums[j] = temp1;

        }
    }
}
Console.WriteLine("вывод: ");
for (int i = 0; i < nums.Length; i++)
{
    Console.WriteLine(nums[i]);
}

 
//самостоятельные задания
//1

string[] mass = ["shield", "potion", "sword", "potion", "potion"];
Console.WriteLine(mass);
//2
int[] score = [10,20,15,30,25];
int record = 0;
foreach (int i in score)
{
    record += i;
}
Console.WriteLine(record);

//3

int[] maxi = [1, 3, 9, 7, 2];
int s3 = 0;
foreach (int i in maxi)
{
    if (i > s3)
    {
        s3 = i;
    }
}
Console.WriteLine(s3);

//4

int[] chisla = [1, 2, 3, 4, 5];
int a = 0;
int b = 0;

foreach (int i in chisla)
{
    if (i % 2 == 0)
    {
        a += 1;
    }
    else
    {
        b += 1;
    }
}
Console.WriteLine("количество чётных: ");
Console.WriteLine(a);
Console.WriteLine("количество нечётных: ");
Console.WriteLine(b);



//5
int[] levels = [120, 95, 110, 105, 100];
int s = levels.Min();
Console.WriteLine(s);
//6
int s1 = 0;
int s2 = 0;
string[] massive_wins = ["win", "loss", "win", "win", "loss"];
foreach (string i in massive_wins)
{
    if (i == "win")
    {
        s1 += 1;
    }
    else
    {
        s2 += 1;
    }
}
Console.WriteLine($"количество побед: ");
Console.WriteLine(s1);
Console.WriteLine("количество поражений: ");
Console.WriteLine(s2);


//7
int[] avg = [15, 20, 25, 30, 10];
int s7 = 0;
int y = avg.Length;
foreach(int i in avg)
{
    s7 += i;
    
}
var result7 = s7 / y;
Console.WriteLine(result7);
//8

List<string> geralt = new List<string>(){"Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"};

for (int i = 0; i < geralt.Count; i++)
{
    if (geralt[i] == "Ласточка")
    {
        geralt[i] = "Кошка";
    }
    Console.WriteLine(geralt[i]);
}
//9
List<string> company = new List<string>() { "Garrus", "Tali", "Mordin", "Grunt", "Jack" };
List<string> role = new List<string>() { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };
for (int i = 0; i < company.Count; i++)
{
    Console.WriteLine(company[i] + ":" + role[i]);
    
}

