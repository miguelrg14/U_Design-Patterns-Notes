using System.Collections.Generic;

namespace DesignPatterns.D07_AbstractFactory
{
    public static class RoomRules
    {
        public const int PieceCount = 3;

        /// <summary>Pieces that do not share the biome of the first one.</summary>
        public static int OutOfFamily(IReadOnlyList<IRoomPiece> pieces)
        {
            int strangers = 0;
            foreach (IRoomPiece piece in pieces)
                if (piece.Biome != pieces[0].Biome) strangers++;
            return strangers;
        }
    }
}
