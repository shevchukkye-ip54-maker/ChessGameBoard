namespace ChessGameBoard.Logic
{
    /// <summary>
    /// Визначає категорії ходів у шахах. 
    /// Використовується для розмежування стандартного переміщення та спеціальних маневрів.
    /// </summary>
    public enum MoveType
    {
        /// <summary>
        /// Звичайний хід або взяття фігури.
        /// </summary>
        Normal,

        /// <summary>
        /// Рокірування — одночасний хід короля та тури.
        /// </summary>
        Castling,

        /// <summary>
        /// Взяття на проході (En Passant) — спеціальний хід пішака.
        /// </summary>
        EnPassant,

        /// <summary>
        /// Перетворення пішака при досягненні останньої горизонталі.
        /// </summary>
        Promotion
    }
}