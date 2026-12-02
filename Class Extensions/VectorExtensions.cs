using UnityEngine;

namespace DeadTag.ScriptWorks
{
    public static class VectorExtensions
    {
        public static Vector3Int[] GetAdjacentCoordinates(this Vector3Int coordinate)
        {
            return new[]
            {
                coordinate + Vector3Int.left,
                coordinate + Vector3Int.right,
                coordinate + Vector3Int.up,
                coordinate + Vector3Int.down,
                coordinate + Vector3Int.forward,
                coordinate + Vector3Int.back
            };
        }
    }
}
