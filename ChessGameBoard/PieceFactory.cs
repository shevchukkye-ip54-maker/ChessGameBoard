using System;
using System.Collections.Generic;
using System.Linq;
using ChessGameBoard.Models;

namespace ChessGameBoard.Logic
{
    /// <summary>
    /// Статичний клас, що реалізує патерн "Фабрика" для створення об'єктів шахових фігур.
    /// Централізує логіку ініціалізації фігур за типом або символом.
    /// </summary>
    public static class PieceFactory
    {
        /// <summary>
        /// Словник делегатів для швидкого створення екземплярів фігур за їхньою назвою.
        /// </summary>
        private static readonly Dictionary<string, Func<bool, Piece>> _creators =
            new Dictionary<string, Func<bool, Piece>>(StringComparer.OrdinalIgnoreCase)
        {
            { "pawn", (w) => new Pawn(w) },
            { "rook", (w) => new Rook(w) },
            { "knight", (w) => new Knight(w) },
            { "bishop", (w) => new Bishop(w) },
            { "queen", (w) => new Queen(w) },
            { "king", (w) => new King(w) }
        };

        /// <summary>
        /// Створює об'єкт фігури на основі рядкової назви типу.
        /// </summary>
        /// <param name="type">Назва типу фігури (наприклад, "pawn", "king").</param>
        /// <param name="isWhite">Колір фігури.</param>
        /// <returns>Екземпляр класу, успадкованого від <see cref="Piece"/>, або null.</returns>
        public static Piece Create(string type, bool isWhite)
        {
            if (_creators.ContainsKey(type)) return _creators[type](isWhite);
            return null;
        }

        /// <summary>
        /// Створює об'єкт фігури на основі графічного символу Юнікод.
        /// Використовується переважно в режимі редактора дошки.
        /// </summary>
        /// <param name="symbol">Символ фігури (наприклад, "♙", "♜").</param>
        /// <returns>Відповідний об'єкт фігури з автоматично визначеним кольором.</returns>
        public static Piece CreateBySymbol(string symbol)
        {
            if (string.IsNullOrEmpty(symbol)) return null;

            // Визначаємо колір на основі належності до набору білих символів
            bool isWhite = "♙♖♘♗♕♔".Contains(symbol);

            if ("♙♟".Contains(symbol)) return new Pawn(isWhite);
            if ("♖♜".Contains(symbol)) return new Rook(isWhite);
            if ("♘♞".Contains(symbol)) return new Knight(isWhite);
            if ("♗♝".Contains(symbol)) return new Bishop(isWhite);
            if ("♕♛".Contains(symbol)) return new Queen(isWhite);
            if ("♔♚".Contains(symbol)) return new King(isWhite);

            return null;
        }
    }
}