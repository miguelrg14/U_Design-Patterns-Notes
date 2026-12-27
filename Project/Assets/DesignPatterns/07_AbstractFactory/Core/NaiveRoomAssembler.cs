using System.Collections.Generic;

namespace DesignPatterns.D07_AbstractFactory
{
    /// <summary>Reads a mutable biome again for every piece.</summary>
    public sealed class NaiveRoomAssembler
    {
        private readonly List<IRoomPiece> pieces = new List<IRoomPiece>();

        public Biome CurrentBiome { get; set; }
        public IReadOnlyList<IRoomPiece> Pieces => pieces;
        public bool IsStable => RoomRules.OutOfFamily(pieces) == 0;

        public IRoomPiece PlaceNext()
        {
            if (pieces.Count >= RoomRules.PieceCount) return null;
            IRoomPiece piece = pieces.Count == 0 ? CreateWall()
                : pieces.Count == 1 ? CreateDoor()
                : CreateGuardian();
            pieces.Add(piece);
            return piece;
        }

        private IRoomPiece CreateWall()
        {
            switch (CurrentBiome)
            {
                case Biome.Lava: return new LavaWall();
                default: return new IceWall();
            }
        }

        private IRoomPiece CreateDoor()
        {
            switch (CurrentBiome)
            {
                case Biome.Lava: return new LavaDoor();
                default: return new IceDoor();
            }
        }

        private IRoomPiece CreateGuardian()
        {
            switch (CurrentBiome)
            {
                case Biome.Lava: return new LavaGuardian();
                default: return new IceGuardian();
            }
        }
    }
}
