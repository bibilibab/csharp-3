string[] choices = { "Камень", "Ножницы", "Бумага", "Огонь", "Вода" };
Random random = new Random();
Console.WriteLine("Добро пожаловать в расширеную версию игры 'Камень, Ножницы, Бумага, Огонь, Вода'!" );
int playerWins= 0;
int computerWins= 0;
while (true)
{
    Console.WriteLine("Сделайте ваш выбор: 1 - Камень, 2 - Ножницы, 3 - Бумага, 4 - Огонь, 5 - Вода, или 'q' для выхода:"); 
    string choice= Console.ReadLine();
    if (choice== "q")
    {
        Console.WriteLine("Спасибо за игру, до свидания!");
        break;
    }
    if (!int.TryParse(choice, out int userChoice) || userChoice<1 || userChoice > 5)
    {
        Console.WriteLine("Некорректный ввод. Пожалуйста введите число от 1 до 5");
        continue;
    }
    int computerChoice= random.Next(1,5);
    Console.WriteLine($"вы выбрали: {choices[userChoice-1]}");
    Console.WriteLine($"компьютер выбрал: {choices[computerChoice-1]} ");
    if (computerChoice == userChoice)
    {
        Console.WriteLine("Это ничья!");
    }
    else if ((userChoice == 1 && (computerChoice == 2 || computerChoice == 4)) ||
            (userChoice == 2 && (computerChoice == 3 || computerChoice == 5)) ||
            (userChoice == 3 && (computerChoice == 1 || computerChoice == 5)) ||
            (userChoice == 4 && (computerChoice == 3 || computerChoice == 2)) ||
            (userChoice == 5 && (computerChoice == 1 || computerChoice == 4)))
    {
        Console.WriteLine("вы победили!");
        playerWins++;
    }
    else
    {
        Console.WriteLine("Вы проиграли");
        computerWins++;
    }
    Console.WriteLine($"Счет: игрок - {playerWins} компьютер - {computerWins}");
    if (computerWins==3)
    {
        Console.WriteLine("победил компьютер");
        break;
    }
    if (playerWins==3)
    {
        Console.WriteLine("поздравляю, вы победили");
        break;
    } 
}