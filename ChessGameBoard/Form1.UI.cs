using ChessGameBoard.Models;
using System.Drawing;
using System.Windows.Forms;

namespace ChessGameBoard
{
    public partial class Form1
    {
        private CheckBox chkEdit;
        private CheckBox chkAI;

        public void CreateBoard()
        {
            this.Size = new Size(850, 600);
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    var btn = new Button
                    {
                        Size = new Size(60, 60),
                        Location = new Point(j * 60 + 20, i * 60 + 20),
                        Font = new Font("Arial", 24),
                        BackColor = (i + j) % 2 == 0 ? Color.White : Color.Pink,
                        FlatStyle = FlatStyle.Flat,
                        Tag = new Point(i, j)
                    };
                    btn.FlatAppearance.BorderSize = 0; 
                    btn.TabStop = false;
                    btn.Click += Square_Click;
                    squares[i, j] = btn;
                    this.Controls.Add(btn);
                }
            }
        }

        // Додай ці змінні в початок класу Form1 у файлі Form1.cs або Form1.UI.cs
        private Panel editorPanel;

        public void CreateControlPanel()
        {
            // 1. Режим редактора
            chkEdit = new CheckBox { Text = "Режим редактора", Location = new Point(550, 100), AutoSize = true };

            // 2. Гра проти ШІ
            chkAI = new CheckBox { Text = "Грати проти ШІ", Location = new Point(550, 130), Checked = true, AutoSize = true };

            // 3. Кнопка скидання (до стандартної позиції)
            Button btnReset = new Button { Text = "Скинути дошку", Location = new Point(550, 20), Size = new Size(120, 40) };
            btnReset.Click += (s, e) => StartNewGame();

            // 4. Налаштування подій для chkEdit
            chkEdit.CheckedChanged += (s, e) => {
                editorPanel.Visible = chkEdit.Checked; // Показуємо/ховаємо панель фігур

                if (chkEdit.Checked)
                {
                    chkAI.Checked = false;
                    chkAI.Enabled = false;
                    firstClick = null;
                }
                else
                {
                    chkAI.Enabled = true;
                    if (engine != null) engine.EnPassantSquare = null;
                    ValidatePositionAfterEdit();
                    UpdateBoardUI();
                    UpdateStatus();
                }
            };

            // Додаємо основні елементи на форму
            this.Controls.Add(chkEdit);
            this.Controls.Add(chkAI);
            this.Controls.Add(btnReset);

            // --- ПАНЕЛЬ РЕДАКТОРА ---
            editorPanel = new Panel { Location = new Point(550, 160), Size = new Size(250, 400), Visible = false };
            this.Controls.Add(editorPanel);

            // Кнопки фігур
            string[] whitePieces = { "♙", "♖", "♘", "♗", "♕", "♔" };
            string[] blackPieces = { "♟", "♜", "♞", "♝", "♛", "♚" };
            CreateEditorButtons(whitePieces, 0);
            CreateEditorButtons(blackPieces, 50);

            // Кнопка видалення (хрестик)
            Button btnDelete = new Button
            {
                Text = "❌ Видалити",
                Size = new Size(100, 40),
                Location = new Point(0, 100),
                Font = new Font("Arial", 10)
            };
            btnDelete.Click += (s, e) => selectedPieceSymbol = "";
            editorPanel.Controls.Add(btnDelete);

            // --- КНОПКА ОЧИЩЕННЯ (тепер вона всередині editorPanel) ---
            Button btnClear = new Button
            {
                Text = "Очистити все",
                Size = new Size(100, 40),
                Location = new Point(110, 100), // Поруч із хрестиком
                BackColor = Color.LightCoral,
                FlatStyle = FlatStyle.Flat
            };
            btnClear.Click += btnClearBoard_Click;
            editorPanel.Controls.Add(btnClear); // Додаємо на ПАНЕЛЬ, а не на форму
        }

        private void CreateEditorButtons(string[] symbols, int yOffset)
        {
            for (int i = 0; i < symbols.Length; i++)
            {
                Button btn = new Button
                {
                    Text = symbols[i],
                    Size = new Size(40, 40),
                    Location = new Point(i * 42, yOffset),
                    Font = new Font("Arial", 18),
                    Tag = symbols[i]
                };
                btn.Click += (s, e) => {
                    selectedPieceSymbol = (string)((Button)s).Tag;
                    // Візуально підсвічуємо обрану фігуру (опціонально)
                };
                editorPanel.Controls.Add(btn);
            }
        }


        private void UpdateBoardUI()
        {
            var grid = boardModel.GetRawGrid();
            foreach (Control control in this.Controls) // Або в панелі дошки
            {
                if (control is Button btn && btn.Tag is Point pos)
                {
                    Piece p = grid[pos.X, pos.Y];
                    btn.Text = p != null ? p.Symbol : ""; // Тільки оновлюємо текст

                    // Скидаємо колір фону до стандартного (щоб прибрати підсвічування ходів)
                    btn.BackColor = (pos.X + pos.Y) % 2 == 0 ? Color.White : Color.Pink;
                }
            }
        }

        private void UpdateStatus()
        {
            // 1. Отримуємо актуальну сітку фігур
            var grid = boardModel.GetRawGrid();

            // 2. Перевірка для режиму редактора: якщо немає королів, не мучимо двигун розрахунками
            if (chkEdit.Checked)
            {
                bool whiteKing = IsKingAlreadyOnBoard(true);
                bool blackKing = IsKingAlreadyOnBoard(false);

                if (!whiteKing || !blackKing)
                {
                    this.Text = "Режим редагування: встановіть обох королів";
                    return;
                }
            }

            // 3. Якщо королі на місці, запитуємо у двигуна статус (Чий хід, Шах, Мат чи Пат)
            // engine.GetGameStatus повертає рядок, який ми виводимо у заголовок вікна
            string status = engine.GetGameStatus(grid);

            this.Text = "Шахи - " + status;

            // 4. Додатково можна виводити статус у Label, якщо він у тебе є на формі:
            // lblStatus.Text = status;
        }
    }
}