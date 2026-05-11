using System;
using System.Drawing;
using ChessGameBoard.Models;
using ChessGameBoard.Logic;

namespace ChessGameBoard.Logic
{
    /// <summary>
    /// Клас-обробник, що відповідає за фізичне виконання ходів на дошці.
    /// Модифікує стан моделі дошки та викликає зміну черговості ходів.
    /// </summary>
    public class MoveHandler
    {
        private readonly ChessGameBoardModel _boardModel;
        private readonly ChessEngine _engine;

        public MoveHandler(ChessGameBoardModel boardModel, ChessEngine engine)
        {
            _boardModel = boardModel;
            _engine = engine;
        }

        public void ExecuteMove(Point start, Point end, Func<bool, Piece> promotionCallback)
        {
            if (!_engine.IsMoveValid(start, end, _boardModel.GetRawGrid())) return;

            Piece p = _boardModel.GetPiece(start.X, start.Y);
            if (p == null) return;

            MoveType type = _engine.DetermineMoveType(start, end, _boardModel.GetRawGrid());

            switch (type)
            {
                case MoveType.EnPassant:
                    HandleEnPassant(start, end);
                    break;
                case MoveType.Castling:
                    HandleCastling(start, end, p);
                    break;
                case MoveType.Promotion:
                    HandlePromotion(start, end, p, promotionCallback);
                    break;
                default:
                    FinalizeMove(start, end, p);
                    break;
            }
        }

        private void FinalizeMove(Point start, Point end, Piece p)
        {
            Point? nextEnPassant = null;

            if (p is Pawn && Math.Abs(start.X - end.X) == 2)
            {
                nextEnPassant = new Point((start.X + end.X) / 2, start.Y);
            }

            _boardModel.SetPiece(end.X, end.Y, p);
            _boardModel.SetPiece(start.X, start.Y, null);
            p.HasMoved = true;

            _engine.SwitchTurn(nextEnPassant);
        }

        private void HandleEnPassant(Point start, Point end)
        {
            Piece pawn = _boardModel.GetPiece(start.X, start.Y);

            _boardModel.SetPiece(start.X, end.Y, null);

            _boardModel.SetPiece(end.X, end.Y, pawn);
            _boardModel.SetPiece(start.X, start.Y, null);

            pawn.HasMoved = true;
            _engine.SwitchTurn();
        }

        private void HandleCastling(Point start, Point end, Piece king)
        {
            // Визначаємо координати тури залежно від сторони рокірування (коротка/довга)
            int rookStartCol = (end.Y == 6) ? 7 : 0;
            int rookEndCol = (end.Y == 6) ? 5 : 3;

            Piece rook = _boardModel.GetPiece(start.X, rookStartCol);

            _boardModel.SetPiece(end.X, end.Y, king);
            _boardModel.SetPiece(start.X, start.Y, null);
            king.HasMoved = true;

            if (rook != null)
            {
                _boardModel.SetPiece(start.X, rookEndCol, rook);
                _boardModel.SetPiece(start.X, rookStartCol, null);
                rook.HasMoved = true;
            }

            _engine.SwitchTurn();
        }

        private void HandlePromotion(Point start, Point end, Piece p, Func<bool, Piece> promotionCallback)
        {
            Piece newPiece = promotionCallback(p.IsWhite);
            if (newPiece == null) newPiece = new Queen(p.IsWhite);

            _boardModel.SetPiece(end.X, end.Y, newPiece);
            _boardModel.SetPiece(start.X, start.Y, null);
            newPiece.HasMoved = true;

            _engine.SwitchTurn();
        }
    }
}