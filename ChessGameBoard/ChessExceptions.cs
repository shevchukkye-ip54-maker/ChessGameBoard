using System;

namespace ChessGameBoard.Logic
{
    /// <summary>
    /// Базовий клас для всіх винятків, що виникають у межах логіки шахової гри.
    /// </summary>
    public class ChessException : Exception
    {
        public ChessException(string message) : base(message) { }
    }

    /// <summary>
    /// Абстрактний клас для винятків, пов'язаних безпосередньо з некоректними маніпуляціями фігурами.
    /// </summary>
    public abstract class ChessMoveException : ChessException
    {
        protected ChessMoveException(string message) : base(message) { }
    }

    /// <summary>
    /// Виняток, що генерується при спробі виконати хід, який порушує геометричні 
    /// правила фігури або правила безпеки короля (шах).
    /// </summary>
    public class InvalidMoveException : ChessMoveException
    {
        /// <summary>
        /// Ініціалізує новий виняток із зазначенням координат помилкового ходу.
        /// </summary>
        /// <param name="move">Рядкове представлення ходу (наприклад, "e2-e5").</param>
        public InvalidMoveException(string move) : base($"Хід {move} неможливий за правилами шахів.") { }
    }

    /// <summary>
    /// Виняток, що виникає при спробі гравця зробити хід фігурою суперника поза чергою.
    /// </summary>
    public class WrongTurnException : ChessMoveException
    {
        /// <summary>
        /// Ініціалізує новий виняток із зазначенням кольору, який має ходити зараз.
        /// </summary>
        /// <param name="color">Назва кольору ("Білі" або "Чорні").</param>
        public WrongTurnException(string color) : base($"Зараз хід {color}. Ви не можете ходити фігурою іншого кольору.") { }
    }
}