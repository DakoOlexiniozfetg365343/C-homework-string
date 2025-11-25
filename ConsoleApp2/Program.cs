Console.WriteLine("Виберіть завдання:1,2,3,4....");
var choice = Console.ReadLine();

switch (choice)
{
    case "1":
        Task1.Run();
        break;
    case "2":
        Task2.Run();
        break;
    case "3":
        Task3.Run();
        break;
    case "4":
        Task4.Run();
        break;
    case "5":
        Task5.Run();
        break;
    case "6":
        Task6.Run();
        break;
    case "7":
        Task7.Run();
        break;
    case "8":
        Task8.Run(new string[] { "Hello World","3" });
        break;
    case "9":
        Task9.Run(3,3,3);
        break;
    default:
        Console.WriteLine("Невідоме завдання");
        break;
}