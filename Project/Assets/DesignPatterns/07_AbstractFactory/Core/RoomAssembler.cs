using System.Collections.Generic;

namespace DesignPatterns.D07_AbstractFactory
{
    /// <summary>Client: gets one kit for its whole life, so it cannot mix families.</summary>
    public sealed class RoomAssembler
    {
        private readonly IRoomKit kit;
        private readonly List<IRoomPiece> pieces = new List<IRoomPiece>();

        public RoomAssembler(IRoomKit kit) => this.kit = kit;

        public IReadOnlyList<IRoomPiece> Pieces => pieces;
        public bool IsStable => RoomRules.OutOfFamily(pieces) == 0;

        /// <summary>Wall, door, guardian. Null when the room is complete.</summary>
        public IRoomPiece PlaceNext()
        {
            if (pieces.Count >= RoomRules.PieceCount) return null;
            IRoomPiece piece = pieces.Count == 0 ? kit.CreateWall()
                : pieces.Count == 1 ? (IRoomPiece)kit.CreateDoor()
                : kit.CreateGuardian();
            pieces.Add(piece);
            return piece;
        }
    }
}
