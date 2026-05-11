using System;
using System.Drawing;

namespace ChessGameBoard.Models
{
    /// <summary>
    /// Представляє шахову фігуру - Король.
    /// Містить логіку руху, включаючи базову перевірку можливості рокірування.
    /// </summary>
    public class King : Piece
    {
        /// <summary>
        /// Повертає візуальний символ фігури.
        /// </summary>
        public override string Symbol => IsWhite ? "♔" : "♚";

        /// <summary>
        /// Вага фігури для алгоритму оцінки позиції ШІ.
        /// </summary>
        public override int Value => 900;

        /// <summary>
        /// Вказує, що дана фігура є королем.
        /// </summary>
        public override bool IsKing => true;

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="King"/>.
        /// </summary>
        /// <param name="isWhite">Колір фігури.</param>
        public King(bool isWhite) : base(isWhite) { }

        /// <summary>
        /// Перевіряє геометричну можливість ходу короля.
        /// </summary>
        /// <param name="start">Початкова координата.</param>
        /// <param name="end">Цільова координата.</param>
        /// <param name="board">Поточний стан ігрової дошки.</param>
        /// <returns>True, якщо хід відповідає правилам руху короля.</returns>
        protected override bool IsValidMoveInternal(Point start, Point end, Piece[,] board)
        {
            int diffX = Math.Abs(start.X - end.X);
            int diffY = Math.Abs(start.Y - end.Y);

            // Перевірка стандартного ходу на одну клітинку в будь-якому напрямку
            if (diffX <= 1 && diffY <= 1) return true;

            // Перевірка геометричних умов для рокірування (хід на дві клітинки по горизонталі)
            if (diffX == 0 && diffY == 2 && !HasMoved)
            {
                int stepY = (end.Y > start.Y) ? 1 : -1;

                // Перевірка відсутності перешкод на шляху до рокірування
                if (board[start.X, start.Y + stepY] == null && board[start.X, start.Y + 2 * stepY] == null)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Створює глибоку копію об'єкта Короля.
        /// </summary>
        /// <returns>Новий екземпляр фігури з ідентичними властивостями.</returns>
        public override Piece Clone() => new King(IsWhite) { HasMoved = this.HasMoved };
    }
}