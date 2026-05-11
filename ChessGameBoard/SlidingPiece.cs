using System;
using System.Drawing;

namespace ChessGameBoard.Models
{
    /// <summary>
    /// Базовий абстрактний клас для фігур з дальнім типом ходу (ковзання).
    /// Містить спільну логіку для перевірки наявності перешкод на шляху фігури.
    /// </summary>
    public abstract class SlidingPiece : Piece
    {
        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="SlidingPiece"/>.
        /// </summary>
        /// <param name="isWhite">Колір фігури.</param>
        protected SlidingPiece(bool isWhite) : base(isWhite) { }

        /// <summary>
        /// Перевіряє, чи є шлях між початковою та кінцевою точками вільним від інших фігур.
        /// </summary>
        /// <param name="start">Початкова точка ходу.</param>
        /// <param name="end">Кінцева точка ходу.</param>
        /// <param name="board">Поточний стан ігрового поля.</param>
        /// <returns>True, якщо всі клітинки між стартом і фінішем (не включаючи їх) порожні.</returns>
        protected bool IsPathClear(Point start, Point end, Piece[,] board)
        {
            // Визначаємо напрямок руху по осях (-1, 0 або 1)
            int stepX = Math.Sign(end.X - start.X);
            int stepY = Math.Sign(end.Y - start.Y);

            // Починаємо перевірку з першої клітинки після стартової
            int currX = start.X + stepX;
            int currY = start.Y + stepY;

            // Цикл триває, доки ми не досягнемо цільової клітинки
            while (currX != end.X || currY != end.Y)
            {
                // Якщо на шляху знайдено будь-яку фігуру — шлях заблоковано
                if (board[currX, currY] != null) return false;

                currX += stepX;
                currY += stepY;
            }

            return true;
        }
    }
}