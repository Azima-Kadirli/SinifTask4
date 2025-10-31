using Enum;

Console.WriteLine("Reqem daxil edin:");
int num = Convert.ToInt32(Console.ReadLine());
switch (num)
{
    case 1:
        Console.WriteLine("Red");
        break;
    case 2:
        Console.WriteLine("Green");
        break;
    case 3:
        Console.WriteLine("Blue");
        break;
    case 4:
        Console.WriteLine("Yellow");
        break;
    default:
        Console.WriteLine("Bele bir reng yoxdur.");
        break;
}