using Microsoft.Xna.Framework;

namespace Chess2D
{
    public partial class Game1
    {
        void SetupBoard()
        {
            for (int x = 0; x < 8; x++)
            {
                board[x, 1] = new Piece { Type = PieceType.Pawn, Color = PieceColor.Black };
                board[x, 6] = new Piece { Type = PieceType.Pawn, Color = PieceColor.White };
            }

            board[0, 0] = board[7, 0] = new Piece { Type = PieceType.Rook, Color = PieceColor.Black };
            board[0, 7] = board[7, 7] = new Piece { Type = PieceType.Rook, Color = PieceColor.White };

            board[1, 0] = board[6, 0] = new Piece { Type = PieceType.Knight, Color = PieceColor.Black };
            board[1, 7] = board[6, 7] = new Piece { Type = PieceType.Knight, Color = PieceColor.White };

            board[2, 0] = board[5, 0] = new Piece { Type = PieceType.Bishop, Color = PieceColor.Black };
            board[2, 7] = board[5, 7] = new Piece { Type = PieceType.Bishop, Color = PieceColor.White };

            board[3, 0] = new Piece { Type = PieceType.Queen, Color = PieceColor.Black };
            board[3, 7] = new Piece { Type = PieceType.Queen, Color = PieceColor.White };

            board[4, 0] = new Piece { Type = PieceType.King, Color = PieceColor.Black };
            board[4, 7] = new Piece { Type = PieceType.King, Color = PieceColor.White };
        }
    }
}