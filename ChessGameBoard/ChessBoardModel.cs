using System;
using ChessGameBoard.Models;
using ChessGameBoard.Logic;

namespace ChessGameBoard.Logic
{
    /// <summary>
    /// Представляє модель даних шахової дошки.
    /// Відповідає за зберігання стану фігур та початкову розстановку.
    /// </summary>
    public class ChessGameBoardModel
    {
        /// <summary>
        /// Двовимірний масив, що зберігає об'єкти фігур.
        /// </summary>
        private readonly Piece[,] _grid = new Piece[8, 8];

        /// <summary>
        /// Встановлює фігуру у вказану клітинку дошки.
        /// </summary>
        /// <param name="x">Координата ряду (0-7).</param>
        /// <param name="y">Координата стовпця (0-7).</param>
        /// <param name="piece">Об'єкт фігури або null для очищення клітинки.</param>
        public void SetPiece(int x, int y, Piece piece) => _grid[x, y] = piece;

        /// <summary>
        /// Повертає фігуру, що знаходиться у вказаній клітинці.
        /// </summary>
        /// <param name="x">Координата ряду.</param>
        /// <param name="y">Координата стовпця.</param>
        /// <returns>Об'єкт <see cref="Piece"/> або null.</returns>
        /// <exception cref="IndexOutOfRangeException">Виникає при спробі доступу за межі дошки.</exception>
        public Piece GetPiece(int x, int y)
        {
            if (x < 0 || x > 7 || y < 0 || y > 7)
                throw new IndexOutOfRangeException("Координати поза межами дошки.");
            return _grid[x, y];
        }

        /// <summary>
        /// Створює копію поточного масиву фігур.
        /// Використовується для передачі стану дошки логічним модулям без ризику прямої зміни даних.
        /// </summary>
        /// <returns>Поверхнева копія двовимірного масиву фігур.</returns>
        public Piece[,] GetRawGrid() => (Piece[,])_grid.Clone();

        /// <summary>
        /// Виконує початкову розстановку шахових фігур для нової партії.
        /// Очищує дошку та ініціалізує фігури через <see cref="PieceFactory"/>.
        /// </summary>
        public void InitializeStandard()
        {
            for (int i = 0; i < 8; i++)
                for (int j = 0; j < 8; j++) _grid[i, j] = null;

            for (int i = 0; i < 8; i++)
            {
                _grid[1, i] = PieceFactory.Create("pawn", false);
                _grid[6, i] = PieceFactory.Create("pawn", true);
            }

            _grid[0, 0] = PieceFactory.Create("rook", false);
            _grid[0, 7] = PieceFactory.Create("rook", false);
            _grid[0, 1] = PieceFactory.Create("knight", false);
            _grid[0, 6] = PieceFactory.Create("knight", false);
            _grid[0, 2] = PieceFactory.Create("bishop", false);
            _grid[0, 5] = PieceFactory.Create("bishop", false);
            _grid[0, 3] = PieceFactory.Create("queen", false);
            _grid[0, 4] = PieceFactory.Create("king", false);

            _grid[7, 0] = PieceFactory.Create("rook", true);
            _grid[7, 7] = PieceFactory.Create("rook", true);
            _grid[7, 1] = PieceFactory.Create("knight", true);
            _grid[7, 6] = PieceFactory.Create("knight", true);
            _grid[7, 2] = PieceFactory.Create("bishop", true);
            _grid[7, 5] = PieceFactory.Create("bishop", true);
            _grid[7, 3] = PieceFactory.Create("queen", true);
            _grid[7, 4] = PieceFactory.Create("king", true);
        }
    }
}