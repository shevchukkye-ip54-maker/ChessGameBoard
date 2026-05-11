using System.Drawing;

namespace ChessGameBoard.Logic
{
    /// <summary>
    /// Представляє структуру даних, що містить інформацію про переміщення фігури.
    /// Використовується для передачі координат ходу між логічними модулями та ШІ.
    /// </summary>
    public class MoveInfo
    {
        /// <summary>
        /// Початкова точка ходу (координати клітинки).
        /// </summary>
        public Point Start { get; }

        /// <summary>
        /// Кінцева цільова точка ходу.
        /// </summary>
        public Point End { get; }

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="MoveInfo"/> із зазначеними координатами.
        /// </summary>
        /// <param name="start">Координати відправлення.</param>
        /// <param name="end">Координати призначення.</param>
        public MoveInfo(Point start, Point end)
        {
            Start = start;
            End = end;
        }
    }
}