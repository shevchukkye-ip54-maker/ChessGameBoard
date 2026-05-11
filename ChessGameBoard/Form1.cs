using System;
using System.Drawing;
using System.Windows.Forms;
using ChessGameBoard.Logic;
using ChessGameBoard.Models;

namespace ChessGameBoard
{
    /// <summary>
    /// Головне вікно програми. Відповідає за відображення інтерфейсу користувача, 
    /// обробку натискань на дошку та взаємодію між візуальною частиною та логікою гри.
    /// </summary>
    public partial class Form1 : Form
    {
        private Button[,] squares = new Button[8, 8];
        private ChessGameBoardModel boardModel = new ChessGameBoardModel();
        private ChessEngine engine = new ChessEngine();
        private ChessAI ai;
        private MoveHandler moveHandler;
        private Button firstClick = null;
        private string selectedPieceSymbol = "";

        /// <summary>
        /// Ініціалізує компоненти форми та налаштовує основні об'єкти гри.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            ai = new ChessAI(engine);
            moveHandler = new MoveHandler(boardModel, engine);

            CreateBoard();
            CreateControlPanel();

            StartNewGame();
        }

        /// <summary>
        /// Скидає стан дошки до початкової розстановки та оновлює інтерфейс.
        /// </summary>
        private void StartNewGame()
        {
            boardModel.InitializeStandard();
            UpdateBoardUI();
            UpdateStatus();
        }

        /// <summary>
        /// Обробник події натискання на клітинку шахової дошки.
        /// Реалізує два режими: звичайну гру та редактор розстановки.
        /// </summary>
        private void Square_Click(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;
            Point pos = (Point)clicked.Tag;

            // Логіка режиму редактора (ручна розстановка фігур)
            if (chkEdit.Checked)
            {
                ProcessEditModeClick(pos);
                return;
            }

            ProcessGameMove(clicked, pos);
        }

        /// <summary>
        /// Обробляє натискання у режимі редактора для додавання або видалення фігур.
        /// </summary>
        private void ProcessEditModeClick(Point pos)
        {
            if (string.IsNullOrEmpty(selectedPieceSymbol))
            {
                boardModel.SetPiece(pos.X, pos.Y, null);
            }
            else
            {
                Piece p = PieceFactory.CreateBySymbol(selectedPieceSymbol);

                if (p is King && IsKingAlreadyOnBoard(p.IsWhite))
                {
                    MessageBox.Show($"Король {(p.IsWhite ? "білого" : "чорного")} кольору вже є на дошці!", "Обмеження");
                    return;
                }
                boardModel.SetPiece(pos.X, pos.Y, p);
            }

            UpdateBoardUI();
            UpdateStatus();
        }

        /// <summary>
        /// Обробляє вибір фігури та спробу виконання ходу гравцем.
        /// </summary>
        private void ProcessGameMove(Button clicked, Point pos)
        {
            if (firstClick == null)
            {
                Piece p = boardModel.GetPiece(pos.X, pos.Y);
                if (p != null && p.IsWhite == engine.IsWhiteTurn)
                {
                    firstClick = clicked;
                    clicked.BackColor = Color.LightBlue;
                }
            }
            else
            {
                Point start = (Point)firstClick.Tag;
                try
                {
                    moveHandler.ExecuteMove(start, pos, PromotePawn);

                    UpdateBoardUI();
                    UpdateStatus();

                    if (chkAI.Checked && engine.IsWhiteTurn == false)
                    {
                        Application.DoEvents();
                        MakeAiMove();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                firstClick = null;
                UpdateBoardUI();
            }
        }

        /// <summary>
        /// Видаляє всі фігури з дошки після підтвердження користувачем.
        /// </summary>
        private void btnClearBoard_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Ви впевнені, що хочете видалити всі фігури з дошки?",
                "Очищення дошки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                for (int i = 0; i < 8; i++)
                    for (int j = 0; j < 8; j++)
                        boardModel.SetPiece(i, j, null);

                firstClick = null;
                UpdateBoardUI();
                UpdateStatus();
            }
        }

        /// <summary>
        /// Перевіряє коректність позиції після завершення редагування дошки.
        /// Переконується, що на дошці є обидва королі та немає взаємного шаху.
        /// </summary>
        private void ValidatePositionAfterEdit()
        {
            var board = boardModel.GetRawGrid();

            bool whiteKingExists = IsKingAlreadyOnBoard(true);
            bool blackKingExists = IsKingAlreadyOnBoard(false);

            if (!whiteKingExists || !blackKingExists)
            {
                string missing = (!whiteKingExists && !blackKingExists) ? "обох королів" :
                                 (!whiteKingExists) ? "білого короля" : "чорного короля";

                MessageBox.Show($"Неможливо вийти з редактора! На дошці не вистачає {missing}.",
                                "Помилка розстановки", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                chkEdit.Checked = true;
                return;
            }

            bool whiteInCheck = engine.IsInCheck(true, board);
            bool blackInCheck = engine.IsInCheck(false, board);

            if (whiteInCheck && blackInCheck)
            {
                MessageBox.Show("Обидва королі одночасно під шахом! Це неможлива позиція.");
                chkEdit.Checked = true;
            }
            else if (whiteInCheck)
            {
                if (!engine.IsWhiteTurn) engine.SwitchTurn();
            }
            else if (blackInCheck)
            {
                if (engine.IsWhiteTurn) engine.SwitchTurn();
            }
        }

        /// <summary>
        /// Виконує перетворення пішака, що дійшов до кінця дошки.
        /// </summary>
        /// <param name="isWhite">Колір пішака.</param>
        /// <returns>Нова фігура.</returns>
        /// <summary>
        /// Викликає діалогове вікно для вибору фігури при перетворенні пішака.
        /// </summary>
        private Piece PromotePawn(bool isWhite)
        {
            using (Form promotionForm = new Form())
            {
                promotionForm.Text = "Оберіть фігуру";
                promotionForm.Size = new Size(300, 130);
                promotionForm.StartPosition = FormStartPosition.CenterParent;
                promotionForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                promotionForm.MaximizeBox = false;
                promotionForm.MinimizeBox = false;
                promotionForm.ControlBox = false;

                Piece selectedPiece = null;
                int btnSize = 60;

                string[] types = { "Queen", "Rook", "Bishop", "Knight" };
                string[] symbols = isWhite ?
                    new[] { "♕", "♖", "♗", "♘" } :
                    new[] { "♛", "♜", "♝", "♞" };

                for (int i = 0; i < types.Length; i++)
                {
                    Button btn = new Button
                    {
                        Text = symbols[i],
                        Font = new Font("Segoe UI", 20),
                        Size = new Size(btnSize, btnSize),
                        Location = new Point(15 + i * (btnSize + 5), 15),
                        Tag = types[i]
                    };

                    btn.Click += (s, ev) =>
                    {
                        string type = ((Button)s).Tag.ToString();
                        selectedPiece = PieceFactory.Create(type, isWhite);
                        promotionForm.DialogResult = DialogResult.OK;
                        promotionForm.Close();
                    };

                    promotionForm.Controls.Add(btn);
                }

                if (promotionForm.ShowDialog() == DialogResult.OK)
                {
                    return selectedPiece;
                }

                return new Queen(isWhite);
            }
        }

        /// <summary>
        /// Перевіряє наявність короля вказаного кольору на ігровому полі.
        /// </summary>
        private bool IsKingAlreadyOnBoard(bool isWhite)
        {
            var grid = boardModel.GetRawGrid();
            for (int i = 0; i < 8; i++)
                for (int j = 0; j < 8; j++)
                    if (grid[i, j] is King && grid[i, j].IsWhite == isWhite)
                        return true;
            return false;
        }

        /// <summary>
        /// Запускає алгоритм пошуку та виконання ходу ШІ.
        /// </summary>
        private void MakeAiMove()
        {
            var bestMove = ai.GetBestMove(boardModel.GetRawGrid(), 2);
            if (bestMove != null)
            {
                moveHandler.ExecuteMove(bestMove.Start, bestMove.End, PromotePawn);
                UpdateBoardUI();
                UpdateStatus();
            }
        }
    }
}