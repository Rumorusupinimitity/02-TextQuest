Console.WriteLine("Ты стоишь на распутье. Куда идешь: лево, право или прямо?");
string choice = Console.ReadLine();

switch (choice)
{
    case "лево":
        Console.WriteLine("Ты нашел сундук с золотом! Поздравляю!");
        break;
    case "право":
        Console.WriteLine("Ты встретил дракона. Игра окончена.");
        break;
    case "прямо":
        Console.WriteLine("Ты вышел к замку принцессы. Поздравляю!");
        break;
    default:
        Console.WriteLine("Ты растерялся и остался стоять на месте.");
        break;
}
