using System;
using System.Drawing;

namespace ChessGameBoard.Models
{
    /// <summary>
    /// Представляє шахову фігуру - Слон.
    /// Фігура, що пересувається на будь-яку кількість вільних клітинок по діагоналі.
    /// </summary>
    public class Bishop : SlidingPiece
    {
        /// <summary>
        /// Повертає візуальний символ фігури (Юнікод).
        /// </summary>
        public override string Symbol => IsWhite ? "♗" : "♝";

        /// <summary>
        /// Відносна цінність фігури (30 одиниць).
        /// </summary>
        public override int Value => 30;

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="Bishop"/>.
        /// </summary>
        /// <param name="isWhite">Колір фігури.</param>
        public Bishop(bool isWhite) : base(isWhite) { }

        /// <summary>
        /// Реалізує логіку перевірки діагонального руху слона.
        /// </summary>
        /// <param name="start">Початкова координата.</param>
        /// <param name="end">Цільова координата.</param>
        /// <param name="board">Поточний стан ігрової дошки.</param>
        /// <returns>True, якщо хід є діагональним та шлях вільний від інших фігур.</returns>
        protected override bool IsValidMoveInternal(Point start, Point end, Piece[,] board)
        {
            // Умова діагонального ходу: зміна по X повинна дорівнювати зміні по Y
            if (Math.Abs(start.X - end.X) != Math.Abs(start.Y - end.Y)) return false;

            // Перевірка, чи немає інших фігур на шляху (реалізовано в SlidingPiece)
            return IsPathClear(start, end, board);
        }

        /// <summary>
        /// Створює глибоку копію об'єкта Слона для використання в симуляціях ШІ.
        /// </summary>
        /// <returns>Новий екземпляр фігури з аналогічними параметрами.</returns>
        public override Piece Clone() => new Bishop(IsWhite) { HasMoved = this.HasMoved };
    }
}