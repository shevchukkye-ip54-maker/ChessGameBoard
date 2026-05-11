using System;
using System.Windows.Forms;

namespace ChessGameBoard
{
    /// <summary>
    /// Головний клас додатка, що містить точку входу в програму.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Головна точка входу для додатка.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Увімкнення візуальних стилів для елементів керування Windows (Button, CheckBox тощо)
            Application.EnableVisualStyles();

            // Налаштування рендерингу тексту для сумісності з новішими версіями GDI+
            Application.SetCompatibleTextRenderingDefault(false);

            // Створення екземпляра головної форми та запуск ігрового циклу Windows Forms
            Application.Run(new Form1());
        }
    }
}