using ChessGameBoard.Models;

namespace ChessGameBoard.Logic
{
    /// <summary>
    /// Відповідає за статичну оцінку стану шахової дошки.
    /// Використовується алгоритмом ШІ для визначення вигідності поточної позиції.
    /// </summary>
    public class BoardEvaluator
    {
        /// <summary>
        /// Обчислює сумарну вартість фігур на дошці.
        /// </summary>
        /// <param name="board">Масив фігур, що представляє поточний стан гри.</param>
        /// <returns>
        /// Додатне значення, якщо перевага у Чорних (ШІ), 
        /// від'ємне — якщо у Білих, або 0 — якщо позиція рівна.
        /// </returns>
        public int Evaluate(Piece[,] board)
        {
            int score = 0;

            // Прохід по всіх клітинках ігрового поля
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Piece p = board[x, y];
                    if (p == null) continue;

                    // Додаємо вартість фігури: чорні (ШІ) — позитивно, білі — негативно.
                    // Це дозволяє алгоритму Мінімакс максимізувати власну вигоду.
                    score += p.IsWhite ? -p.Value : p.Value;
                }
            }

            return score;
        }
    }
}