using System;
using System.Drawing;

namespace ChessGameBoard.Models
{
    /// <summary>
    /// Представляє шахову фігуру - Пішак.
    /// Реалізує специфічну логіку руху, включаючи подвійний хід на початку та взяття на проході.
    /// </summary>
    public class Pawn : Piece
    {
        /// <summary>
        /// Повертає візуальний символ фігури (Юнікод).
        /// </summary>
        public override string Symbol => IsWhite ? "♙" : "♟";

        /// <summary>
        /// Відносна цінність фігури (10 одиниць).
        /// </summary>
        public override int Value => 10;

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="Pawn"/>.
        /// </summary>
        /// <param name="isWhite">Колір фігури.</param>
        public Pawn(bool isWhite) : base(isWhite) { }

        /// <summary>
        /// Стандартна перевірка ходу (використовується загальним двигуном).
        /// </summary>
        protected override bool IsValidMoveInternal(Point start, Point end, Piece[,] board)
        {
            return CanMoveExtended(start, end, board, null);
        }

        /// <summary>
        /// Розширена перевірка ходу пішака, що враховує можливість взяття на проході.
        /// </summary>
        /// <param name="start">Початкова точка.</param>
        /// <param name="end">Цільова точка.</param>
        /// <param name="board">Стан дошки.</param>
        /// <param name="enPassantSquare">Координати поля для взяття на проході (якщо є).</param>
        /// <returns>True, якщо хід відповідає правилам.</returns>
        public bool CanMoveExtended(Point start, Point end, Piece[,] board, Point? enPassantSquare)
        {
            int direction = IsWhite ? -1 : 1;
            int diffX = end.X - start.X;
            int diffY = Math.Abs(end.Y - start.Y);

            // Перевірка ходу вперед (без взяття)
            if (diffY == 0)
            {
                // Хід на 1 клітинку
                if (diffX == direction && board[end.X, end.Y] == null) return true;

                // Перший хід на 2 клітинки
                if (diffX == 2 * direction && !HasMoved &&
                    board[end.X, end.Y] == null &&
                    board[start.X + direction, start.Y] == null) return true;
            }

            // Перевірка атаки (по діагоналі)
            if (diffY == 1 && diffX == direction)
            {
                // Звичайне взяття фігури суперника
                if (board[end.X, end.Y] != null && board[end.X, end.Y].IsWhite != this.IsWhite) return true;

                // Взяття на проході (En Passant)
                if (enPassantSquare.HasValue && end == enPassantSquare.Value) return true;
            }

            return false;
        }

        /// <summary>
        /// Створює глибоку копію об'єкта Пішака.
        /// </summary>
        /// <returns>Новий екземпляр фігури.</returns>
        public override Piece Clone() => new Pawn(IsWhite) { HasMoved = this.HasMoved };
    }
}