using System.Drawing;

namespace ChessGameBoard.Models
{
    /// <summary>
    /// Абстрактний базовий клас для всіх шахових фігур.
    /// Визначає загальні властивості та методи, необхідні для функціонування фігури на дошці.
    /// </summary>
    public abstract class Piece
    {
        /// <summary>
        /// Визначає колір фігури (true — біла, false — чорна).
        /// </summary>
        public bool IsWhite { get; }

        /// <summary>
        /// Вага фігури для алгоритму оцінки стану дошки.
        /// </summary>
        public abstract int Value { get; }

        /// <summary>
        /// Вказує, чи є дана фігура королем (необхідно для логіки шаху/мату).
        /// </summary>
        public virtual bool IsKing => false;

        /// <summary>
        /// Прапорець, що вказує, чи робила фігура хоча б один хід (важливо для рокірування та подвійного ходу пішака).
        /// </summary>
        public bool HasMoved { get; set; } = false;

        /// <summary>
        /// Текстовий символ (Юнікод), що представляє фігуру.
        /// </summary>
        public abstract string Symbol { get; }

        /// <summary>
        /// Ініціалізує загальні властивості фігури.
        /// </summary>
        /// <param name="isWhite">Колір створюваної фігури.</param>
        protected Piece(bool isWhite) => IsWhite = isWhite;

        /// <summary>
        /// Виконує високорівневу перевірку можливості ходу, включаючи межі дошки та колір цільової фігури.
        /// Реалізує патерн "Шаблонний метод".
        /// </summary>
        /// <param name="start">Початкова позиція.</param>
        /// <param name="end">Кінцева позиція.</param>
        /// <param name="board">Поточний масив стану дошки.</param>
        /// <returns>True, якщо хід допустимий за загальними правилами.</returns>
        public bool CanMove(Point start, Point end, Piece[,] board)
        {
            if (end.X < 0 || end.X > 7 || end.Y < 0 || end.Y > 7) return false;

            if (start == end) return false;

            Piece target = board[end.X, end.Y];
            if (target != null && target.IsWhite == this.IsWhite) return false;

            return IsValidMoveInternal(start, end, board);
        }

        /// <summary>
        /// Внутрішній метод для реалізації специфічної логіки руху кожної конкретної фігури.
        /// </summary>
        /// <param name="start">Початкова координата.</param>
        /// <param name="end">Цільова координата.</param>
        /// <param name="board">Масив фігур.</param>
        /// <returns>True, якщо хід відповідає геометричним правилам фігури.</returns>
        protected abstract bool IsValidMoveInternal(Point start, Point end, Piece[,] board);

        /// <summary>
        /// Створює глибоку копію об'єкта фігури. Використовується ШІ для симуляції ходів без зміни основного стану гри.
        /// </summary>
        /// <returns>Новий об'єкт-двійник поточної фігури.</returns>
        public abstract Piece Clone();
    }
}