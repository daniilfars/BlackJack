using System;
using System.Collections;
using System.Collections.Generic;

class DeckOfCards
{
    private List<string> Deck;  // Колода карт
    private Random rnd = new Random(); // Для перемешивания

    public DeckOfCards()
    {
        Deck = new List<string> { "2", "2", "2", "2", "3", "3", "3", "3", "4", "4", "4", "4", "5", "5", "5", "5", "6", "6", "6", "6", "7", "7", "7", "7", "8", "8", "8", "8", "9", "9", "9", "9", "10", "10", "10", "10", "J", "J", "J", "J", "Q", "Q", "Q", "Q", "K", "K", "K", "K", "A", "A", "A", "A" };
        Mix();
    }

    public string DrawCard()
    {
        if (Deck.Count == 0)
            throw new InvalidOperationException("Колода пуста");
        string card = Deck[0];
        Deck.RemoveAt(0);
        return card;
    }

    private void Mix()
    {
        int n = Deck.Count; 
        while (n > 1) // Алгоритм Фишера-Йейтса для перемешивания
        {
            n--;
            int k = rnd.Next(n + 1); // Генерируем случайный индекс от 0 до n
            string value = Deck[k]; 
            Deck[k] = Deck[n]; // Меняем местами элементы
            Deck[n] = value;
        }
    }
}

interface IHand
{
    List<string> Hand { get; set; } // Рука
    int Points { get; set; } // Количество очков
    void Add(DeckOfCards deck); // Добавление карты в руку
}

class Player : IHand
{
    public Player(DeckOfCards deck)
    {
        Add(deck);
        Add(deck);
    }

    public List<string> Hand { get; set; } = new List<string>();
    public int Points { get; set; }
    private void RecalculatePoints()//Пересчёт очков
    {
        int total = 0, aces = 0;

        foreach(string card in Hand)
        {
            if (card == "A")
            {
                aces++;
                total += 11;
            }
            else if (card == "J" || card == "Q" || card == "K")
                total += 10;
            else
                total += int.Parse(card);
        }

        while(total > 21 && aces > 0)
        {
            total -= 10;//Заменяем туз на 1
            aces--;
        }

        Points = total;
    }
    public void Add(DeckOfCards deck)
    {
        Hand.Add(deck.DrawCard());
        RecalculatePoints();
    }
}

class Program
{
    private static void Main(string[] args)
    {
        const int MaxPoints = 21;
        while (true) // Игровой цикл
        {
            Console.WriteLine();
            Console.Write("Начать игру ( 1/2 ): ");

            try
            {
                int flag = int.Parse(Console.ReadLine());
                if (flag == 2)
                    break;
                else if (flag != 1)
                {
                    Console.WriteLine("Выберите начать игру (1) или же закончить (2)");
                    continue;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Выберите начать игру (1) или же закончить (2)");
                continue;
            }

            DeckOfCards deck = new DeckOfCards();
            Player player = new Player(deck);
            Player bot = new Player(deck);

            Console.WriteLine();
            Console.WriteLine($"У дилера: {bot.Hand[0]} и [скрытая карта]");
            Console.WriteLine($"У вас: {string.Join(", ", player.Hand)} = {player.Points} очка/очков");

            if (player.Points == MaxPoints)
            {
                if(bot.Points == MaxPoints)
                    Console.WriteLine($"Ничья. У вас и у дилера {bot.Points} очка/очков, BlackJack!");
                else
                    Console.WriteLine($"BlackJack! Вы выиграли! У дилера было {bot.Points} очка/очков");

                continue;
            }

            Console.WriteLine();

            while (true) 
            {
                Console.WriteLine("Выберите действие ( 1/2 ): 1. Взять карту");
                Console.WriteLine("                           2. Остановиться");

                string playerChoice = Console.ReadLine();
                Console.WriteLine();

                if (playerChoice == "1")
                {
                    try
                    {
                        player.Add(deck);
                    }
                    catch(InvalidOperationException e)
                    {
                        Console.WriteLine(e.Message);
                        break;
                    }

                    Console.WriteLine();
                    Console.WriteLine($"У вас: {string.Join(", ", player.Hand)} = {player.Points} очка/очков");

                    if (player.Points > MaxPoints)
                    {
                        Console.WriteLine($"Перебор, вы проиграли. У дилера было {bot.Points} очка/очков");
                        break;
                    }
                    else if(player.Points == MaxPoints)
                    {
                        Console.WriteLine($"Вы выиграли! У дилера было {bot.Points} очка/очков");
                        break;
                    }
                }

                else if (playerChoice == "2")
                {
                    Console.WriteLine($"У дилера: {string.Join(", ", player.Hand)} = {player.Points} очков");

                    while (bot.Points < 17)
                    {
                        bot.Add(deck);
                    }

                    Console.WriteLine("Дилер добирает карты");
                    Console.WriteLine();

                    if (bot.Points > MaxPoints)
                    {
                        Console.WriteLine($"Вы выиграли! У дилера перебор, {bot.Points} очка/очков");
                        break;
                    }
                    else if (player.Points > bot.Points)
                        Console.WriteLine($"Вы выиграли! У дилера {bot.Points} очка/очков");
                    else if (player.Points == bot.Points)
                        Console.WriteLine($"Ничья. У дилера тоже {bot.Points} очка/очков");
                    else
                        Console.WriteLine($"Вы проиграли. У дилера {bot.Points} очка/очков");
                    break;
                }
            }
        }
    }
}