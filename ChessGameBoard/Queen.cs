using System;
using System.Drawing;

namespace ChessGameBoard.Models
{
    /// <summary>
    /// Представляє шахову фігуру - Ферзь (Королева).
    /// Найпотужніша фігура, що поєднує в собі можливості Тури та Слона.
    /// </summary>
    public class Queen : SlidingPiece
    {
        /// <summary>
        /// Повертає візуальний символ фігури (Юнікод).
        /// </summary>
        public override string Symbol => IsWhite ? "♕" : "♛";

        /// <summary>
        /// Відносна цінність фігури (90 одиниць).
        /// </summary>
        public override int Value => 90;

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="Queen"/>.
        /// </summary>
        /// <param name="isWhite">Колір фігури.</param>
        public Queen(bool isWhite) : base(isWhite) { }

        /// <summary>
        /// Реалізує логіку перевірки ходу ферзя.
        /// Дозволяє рух по вертикалі, горизонталі та діагоналі на будь-яку відстань.
        /// </summary>
        /// <param name="start">Початкова координата.</param>
        /// <param name="end">Цільова координата.</param>
        /// <param name="board">Поточний стан ігрової дошки.</param>
        /// <returns>True, якщо хід є коректним та шлях вільний від інших фігур.</returns>
        protected override bool IsValidMoveInternal(Point start, Point end, Piece[,] board)
        {
            // Перевірка на діагональний рух (як у слона)
            bool isDiagonal = Math.Abs(start.X - end.X) == Math.Abs(start.Y - end.Y);

            // Перевірка на прямий рух по осях (як у тури)
            bool isStraight = (start.X == end.X || start.Y == end.Y);

            // Якщо хід не відповідає жодному з типів — він неможливий
            if (!isDiagonal && !isStraight) return false;

            // Перевірка відсутності перешкод на шляху (реалізовано в SlidingPiece)
            return IsPathClear(start, end, board);
        }

        /// <summary>
        /// Створює глибоку копію об'єкта Ферзя для використання в симуляціях ШІ.
        /// </summary>
        /// <returns>Новий екземпляр фігури з аналогічними параметрами.</returns>
        public override Piece Clone() => new Queen(IsWhite) { HasMoved = this.HasMoved };
    }
}