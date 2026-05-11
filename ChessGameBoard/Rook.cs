using System.Drawing;

namespace ChessGameBoard.Models
{
    /// <summary>
    /// Представляє шахову фігуру - Тура.
    /// Фігура, що пересувається на будь-яку кількість вільних клітинок по вертикалі або горизонталі.
    /// </summary>
    public class Rook : SlidingPiece
    {
        /// <summary>
        /// Повертає візуальний символ фігури (Юнікод).
        /// </summary>
        public override string Symbol => IsWhite ? "♖" : "♜";

        /// <summary>
        /// Відносна цінність фігури (50 одиниць).
        /// </summary>
        public override int Value => 50;

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="Rook"/>.
        /// </summary>
        /// <param name="isWhite">Колір фігури.</param>
        public Rook(bool isWhite) : base(isWhite) { }

        /// <summary>
        /// Реалізує логіку перевірки лінійного руху тури.
        /// </summary>
        /// <param name="start">Початкова координата.</param>
        /// <param name="end">Цільова координата.</param>
        /// <param name="board">Поточний стан ігрової дошки.</param>
        /// <returns>True, якщо хід є строго вертикальним або горизонтальним та шлях вільний.</returns>
        protected override bool IsValidMoveInternal(Point start, Point end, Piece[,] board)
        {
            // Умова прямолінійного ходу: одна з координат (X або Y) повинна залишатися незмінною
            if (start.X != end.X && start.Y != end.Y) return false;

            // Перевірка відсутності перешкод на шляху (реалізовано в SlidingPiece)
            return IsPathClear(start, end, board);
        }

        /// <summary>
        /// Створює глибоку копію об'єкта Тури.
        /// </summary>
        /// <returns>Новий екземпляр фігури зі збереженням стану HasMoved.</returns>
        public override Piece Clone() => new Rook(IsWhite) { HasMoved = this.HasMoved };
    }
}