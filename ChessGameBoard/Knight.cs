using System;
using System.Drawing;

namespace ChessGameBoard.Models
{
    /// <summary>
    /// Представляє шахову фігуру - Кінь.
    /// Характеризується унікальною здатністю "перестрибувати" через інші фігури.
    /// </summary>
    public class Knight : Piece
    {
        /// <summary>
        /// Повертає візуальний символ фігури (Юнікод).
        /// </summary>
        public override string Symbol => IsWhite ? "♘" : "♞";

        /// <summary>
        /// Відносна цінність фігури (30 одиниць).
        /// </summary>
        public override int Value => 30;

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="Knight"/>.
        /// </summary>
        /// <param name="isWhite">Колір фігури.</param>
        public Knight(bool isWhite) : base(isWhite) { }

        /// <summary>
        /// Реалізує математичну логіку руху коня "Г-подібною" траєкторією.
        /// Оскільки кінь може стрибати через фігури, перевірка перешкод на шляху не потрібна.
        /// </summary>
        /// <param name="start">Початкова координата.</param>
        /// <param name="end">Цільова координата.</param>
        /// <param name="board">Поточний стан ігрової дошки.</param>
        /// <returns>True, якщо хід відповідає правилам руху коня.</returns>
        protected override bool IsValidMoveInternal(Point start, Point end, Piece[,] board)
        {
            int dx = Math.Abs(start.X - end.X);
            int dy = Math.Abs(start.Y - end.Y);

            // Кінь ходить на 2 клітинки по одній осі та на 1 по іншій
            return (dx == 2 && dy == 1) || (dx == 1 && dy == 2);
        }

        /// <summary>
        /// Створює глибоку копію об'єкта Коня для використання в симуляціях ШІ.
        /// </summary>
        /// <returns>Новий екземпляр фігури з аналогічними параметрами.</returns>
        public override Piece Clone() => new Knight(IsWhite) { HasMoved = this.HasMoved };
    }
}