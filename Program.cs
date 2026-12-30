using System;
using System.Collections.Generic;

namespace Lab1_OOP
{
    // Клас для зберігання інформації про одну гру
    public class Game
    {
        private static int _gameIdCounter = 1; // Статичний лічильник для унікальних ID

        public int GameId { get; }
        public string OpponentName { get; }
        public int Rating { get; }
        public bool IsWin { get; }

        public Game(string opponentName, int rating, bool isWin)
        {
            this.GameId = _gameIdCounter++;
            this.OpponentName = opponentName;
            this.Rating = rating;
            this.IsWin = isWin;
        }
    }

    // Клас акаунту гравця
    public class GameAccount
    {
        public string UserName { get; set; }
        private int _currentRating;
        private List<Game> _gamesHistory = new List<Game>();

        public int CurrentRating
        {
            get { return _currentRating; }
            private set
            {
                // Рейтинг не може стати менше 1
                _currentRating = value < 1 ? 1 : value;
            }
        }

        public int GamesCount
        {
            get { return _gamesHistory.Count; }
        }

        public GameAccount(string userName, int initialRating = 100)
        {
            this.UserName = userName;
            this.CurrentRating = initialRating;
        }

        public void WinGame(string opponentName, int rating)
        {
            if (rating < 0)
            {
                throw new ArgumentException("Рейтинг, на який грають, не може бути від'ємним.");
            }

            CurrentRating += rating;
            _gamesHistory.Add(new Game(opponentName, rating, true));
        }

        public void LoseGame(string opponentName, int rating)
        {
            if (rating < 0)
            {
                throw new ArgumentException("Рейтинг, на який грають, не може бути від'ємним.");
            }

            CurrentRating -= rating;
            _gamesHistory.Add(new Game(opponentName, rating, false));
        }

        public void GetStats()
        {
            Console.WriteLine($"=== Статистика гравця: {UserName} ===");
            Console.WriteLine($"Поточний рейтинг: {CurrentRating} | Зіграно ігор: {GamesCount}");
            Console.WriteLine("Історія ігор:");

            foreach (var game in _gamesHistory)
            {
                string result = game.IsWin ? "Перемога" : "Поразка";
                Console.WriteLine($"  ID: {game.GameId} | Опонент: {game.OpponentName} | Результат: {result} | Рейтинг гри: {game.Rating}");
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Створюємо 2 гравців
            GameAccount player1 = new GameAccount("Олександр", 100);
            GameAccount player2 = new GameAccount("Дмитро", 50);

            // Імітація кількох ігор
            player1.WinGame(player2.UserName, 30);
            player2.LoseGame(player1.UserName, 30);

            player1.LoseGame(player2.UserName, 25);
            player2.WinGame(player1.UserName, 25);

            // Перевірка, що рейтинг не падає нижче 1
            player1.WinGame(player2.UserName, 100);
            player2.LoseGame(player1.UserName, 100);

            // Виводимо статистику обох гравців
            player1.GetStats();
            player2.GetStats();

            // Демонстрація помилки при від'ємному рейтингу
            try
            {
                player1.WinGame(player2.UserName, -10);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Перехоплено помилку: {ex.Message}");
            }
        }
    }
}
