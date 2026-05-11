using System;
using System.Collections.Generic;
using System.Drawing;
using ChessGameBoard.Models;

namespace ChessGameBoard.Logic
{
    /// <summary>
    /// Основний логічний двигун шахової гри. 
    /// Відповідає за перевірку правил, черговість ходів та визначення стану гри (шах, мат, пат).
    /// </summary>
    public class ChessEngine
    {
        /// <summary>
        /// Визначає, чий зараз хід (true — білі, false — чорні).
        /// </summary>
        public bool IsWhiteTurn { get; private set; } = true;

        /// <summary>
        /// Координати поля для взяття на проході (En Passant).
        /// </summary>
        public Point? EnPassantSquare { get; set; } = null;

        /// <summary>
        /// Повертає текстове повідомлення про поточний стан ходу.
        /// </summary>
        public string StatusMessage => IsWhiteTurn ? "Хід Білих" : "Хід Чорних";

        /// <summary>
        /// Передає хід наступному гравцеві та оновлює стан поля En Passant.
        /// </summary>
        /// <param name="nextEnPassant">Поле, на яке можна буде стати при взятті на проході.</param>
        public void SwitchTurn(Point? nextEnPassant = null)
        {
            IsWhiteTurn = !IsWhiteTurn;
            EnPassantSquare = nextEnPassant;
        }

        /// <summary>
        /// Визначає тип ходу на основі поточної позиції.
        /// </summary>
        /// <param name="start">Початкова точка.</param>
        /// <param name="end">Кінцева точка.</param>
        /// <param name="board">Масив фігур на дошці.</param>
        /// <returns>Значення переліку MoveType (Normal, Castling, EnPassant, Promotion).</returns>
        public MoveType DetermineMoveType(Point start, Point end, Piece[,] board)
        {
            Piece p = board[start.X, start.Y];

            if (p is Pawn && EnPassantSquare.HasValue && end == EnPassantSquare.Value)
                return MoveType.EnPassant;

            if (p is King && Math.Abs(start.Y - end.Y) == 2)
            {
                if (CanCastle(start, end, board))
                    return MoveType.Castling;
            }

            if (p is Pawn && (end.X == 0 || end.X == 7))
                return MoveType.Promotion;

            return MoveType.Normal;
        }

        /// <summary>
        /// Перевіряє, чи є хід допустимим згідно з усіма правилами шахів.
        /// </summary>
        /// <param name="start">Початкова клітинка.</param>
        /// <param name="end">Цільова клітинка.</param>
        /// <param name="board">Поточна ігрова дошка.</param>
        /// <returns>True, якщо хід дозволений.</returns>
        public bool IsMoveValid(Point start, Point end, Piece[,] board)
        {
            Piece p = board[start.X, start.Y];
            if (p == null || p.IsWhite != IsWhiteTurn) return false;

            Piece target = board[end.X, end.Y];

            if (target != null && target.IsKing) return false;
            if (target != null && target.IsWhite == p.IsWhite) return false;

            if (p is King && Math.Abs(start.Y - end.Y) == 2)
            {
                if (!CanCastle(start, end, board)) return false;
            }
            else if (p is Pawn pawn)
            {
                if (!pawn.CanMoveExtended(start, end, board, EnPassantSquare)) return false;
            }
            else if (!p.CanMove(start, end, board))
            {
                return false;
            }

            return !WouldBeInCheck(p.IsWhite, start, end, board);
        }

        /// <summary>
        /// Визначає, чи знаходиться король вказаного кольору під нападом.
        /// </summary>
        /// <param name="white">Колір короля (true — білий, false — чорний).</param>
        /// <param name="board">Масив фігур.</param>
        /// <returns>True, якщо оголошено шах.</returns>
        public bool IsInCheck(bool white, Piece[,] board)
        {
            Point kingPos = Point.Empty;
            bool kingFound = false;

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i, j] is King && board[i, j].IsWhite == white)
                    {
                        kingPos = new Point(i, j);
                        kingFound = true;
                        break;
                    }
                }
                if (kingFound) break;
            }

            if (!kingFound) return false;

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Piece p = board[i, j];
                    if (p != null && p.IsWhite != white)
                    {
                        if (p is Pawn pawn)
                        {
                            if (pawn.CanMoveExtended(new Point(i, j), kingPos, board, null)) return true;
                        }
                        else if (p.CanMove(new Point(i, j), kingPos, board)) return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Прогнозує, чи призведе вказаний хід до виникнення шаху власному королю.
        /// </summary>
        public bool WouldBeInCheck(bool isWhite, Point start, Point end, Piece[,] board)
        {
            Piece[,] tempBoard = CreateTempBoard(board);

            tempBoard[end.X, end.Y] = tempBoard[start.X, start.Y];
            tempBoard[start.X, start.Y] = null;

            return IsInCheck(isWhite, tempBoard);
        }

        /// <summary>
        /// Отримує список усіх потенційних ходів для конкретної фігури без урахування правил шаху.
        /// </summary>
        public List<MoveInfo> GetPotentialMoves(Point start, Piece[,] board)
        {
            List<MoveInfo> moves = new List<MoveInfo>();
            Piece p = board[start.X, start.Y];
            if (p == null) return moves;

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Point end = new Point(x, y);
                    if (p.CanMove(start, end, board))
                    {
                        Piece target = board[x, y];
                        if (target == null || target.IsWhite != p.IsWhite)
                        {
                            moves.Add(new MoveInfo(start, end));
                        }
                    }
                }
            }
            return moves;
        }

        /// <summary>
        /// Знаходить усі допустимі ходи для всіх фігур вказаного кольору.
        /// </summary>
        public List<MoveInfo> GetAllValidMoves(Piece[,] board, bool isWhite)
        {
            List<MoveInfo> legalMoves = new List<MoveInfo>();

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Piece p = board[x, y];
                    if (p != null && p.IsWhite == isWhite)
                    {
                        var potential = GetPotentialMoves(new Point(x, y), board);
                        foreach (var move in potential)
                        {
                            if (!WouldBeInCheck(isWhite, move.Start, move.End, board))
                            {
                                legalMoves.Add(move);
                            }
                        }
                    }
                }
            }
            return legalMoves;
        }

        /// <summary>
        /// Перевіряє можливість виконання рокірування.
        /// </summary>
        public bool CanCastle(Point start, Point end, Piece[,] board)
        {
            Piece king = board[start.X, start.Y];
            if (king == null || king.HasMoved || IsInCheck(king.IsWhite, board)) return false;

            int rookY = (end.Y == 6) ? 7 : 0;
            Piece rook = board[start.X, rookY];

            if (rook == null || !(rook is Rook) || rook.HasMoved) return false;

            int step = (end.Y == 6) ? 1 : -1;
            for (int y = start.Y + step; y != rookY; y += step)
            {
                if (board[start.X, y] != null) return false;

                if (Math.Abs(start.Y - y) <= 2)
                {
                    if (WouldBeInCheck(king.IsWhite, start, new Point(start.X, y), board)) return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Створює поверхневу копію дошки для швидкої перевірки шаху.
        /// </summary>
        private Piece[,] CreateTempBoard(Piece[,] board)
        {
            Piece[,] copy = new Piece[8, 8];
            for (int i = 0; i < 8; i++)
                for (int j = 0; j < 8; j++)
                    copy[i, j] = board[i, j];
            return copy;
        }

        /// <summary>
        /// Визначає поточний статус гри для відображення в інтерфейсі.
        /// </summary>
        /// <returns>Рядок з повідомленням про хід, шах, мат або пат.</returns>
        public string GetGameStatus(Piece[,] board)
        {
            bool check = IsInCheck(IsWhiteTurn, board);
            var moves = GetAllValidMoves(board, IsWhiteTurn);

            if (moves.Count == 0)
            {
                if (check) return "МАТ! Перемогли " + (IsWhiteTurn ? "Чорні" : "Білі");
                return "ПАТ! Нічия";
            }
            return StatusMessage + (check ? " (ШАХ)" : "");
        }
    }
}