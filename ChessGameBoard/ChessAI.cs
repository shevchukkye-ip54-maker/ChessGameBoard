using System;
using System.Collections.Generic;
using System.Drawing;
using ChessGameBoard.Models;

namespace ChessGameBoard.Logic
{
    /// <summary>
    /// Представляє інтелект шахового супротивника.
    /// Використовує алгоритм Мінімакс для пошуку найкращого ходу на задану глибину.
    /// </summary>
    public class ChessAI
    {
        private readonly ChessEngine _engine;
        private readonly BoardEvaluator _evaluator;

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="ChessAI"/>.
        /// </summary>
        /// <param name="engine">Двигун гри для отримання доступних ходів.</param>
        public ChessAI(ChessEngine engine)
        {
            _engine = engine;
            _evaluator = new BoardEvaluator();
        }

        /// <summary>
        /// Знаходить оптимальний хід для ШІ на основі поточної позиції.
        /// </summary>
        /// <param name="board">Поточний стан дошки.</param>
        /// <param name="depth">Глибина рекурсивного пошуку.</param>
        /// <returns>Інформація про найкращий знайдений хід або null, якщо ходів немає.</returns>
        public MoveInfo GetBestMove(Piece[,] board, int depth)
        {
            var moves = _engine.GetAllValidMoves(board, false);
            if (moves.Count == 0) return null;

            MoveInfo bestMove = null;
            int bestScore = int.MinValue;

            foreach (var move in moves)
            {
                Piece[,] tempBoard = ApplyMoveSimulated(board, move.Start, move.End);
                int score = Minimax(tempBoard, depth - 1, false);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }
            return bestMove;
        }

        /// <summary>
        /// Реалізує рекурсивний алгоритм Мінімакс для оцінки гілок ходів.
        /// </summary>
        /// <param name="board">Стан дошки для аналізу.</param>
        /// <param name="depth">Залишкова глибина пошуку.</param>
        /// <param name="isMaximizing">Флаг: чи є поточний хід ходом максимізації (для ШІ).</param>
        /// <returns>Числова оцінка позиції.</returns>
        private int Minimax(Piece[,] board, int depth, bool isMaximizing)
        {
            if (depth == 0) return _evaluator.Evaluate(board);

            var moves = _engine.GetAllValidMoves(board, !isMaximizing);

            if (moves.Count == 0) return _evaluator.Evaluate(board);

            if (isMaximizing)
            {
                int maxEval = int.MinValue;
                foreach (var m in moves)
                {
                    Piece[,] simulatedBoard = ApplyMoveSimulated(board, m.Start, m.End);
                    maxEval = Math.Max(maxEval, Minimax(simulatedBoard, depth - 1, false));
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
                foreach (var m in moves)
                {
                    Piece[,] simulatedBoard = ApplyMoveSimulated(board, m.Start, m.End);
                    minEval = Math.Min(minEval, Minimax(simulatedBoard, depth - 1, true));
                }
                return minEval;
            }
        }

        /// <summary>
        /// Створює повністю незалежну копію дошки та виконує на ній умовний хід.
        /// Використовує глибоке копіювання фігур для запобігання пошкодженню основного стану гри.
        /// </summary>
        /// <param name="board">Оригінальна дошка.</param>
        /// <param name="start">Початкова точка ходу.</param>
        /// <param name="end">Кінцева точка ходу.</param>
        /// <returns>Новий масив фігур після виконання ходу.</returns>
        private Piece[,] ApplyMoveSimulated(Piece[,] board, Point start, Point end)
        {
            Piece[,] nextBoard = new Piece[8, 8];

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    if (board[x, y] != null)
                    {
                        nextBoard[x, y] = board[x, y].Clone();
                    }
                }
            }

            Piece movingPiece = nextBoard[start.X, start.Y];
            nextBoard[end.X, end.Y] = movingPiece;
            nextBoard[start.X, start.Y] = null;

            if (movingPiece != null)
            {
                movingPiece.HasMoved = true;
            }

            return nextBoard;
        }
    }
}