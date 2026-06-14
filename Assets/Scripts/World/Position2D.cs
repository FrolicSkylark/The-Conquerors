using System.Numerics;
using UnityEngine;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.World
{
    public class Position2D
    {
        public float x { get; set; } = 0;
        public float y { get; set; } = 0;
        public static Position2D ZERO = new Position2D(0, 0);

        public Position2D(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public UnityEngine.Vector3 ToUnityVector()
        {
            return new UnityEngine.Vector3(x, y, 0);
        }

        public static Position2D FromUnityVector(UnityEngine.Vector3 pos)
        {
            return new Position2D(pos.x, pos.y);
        }

        public Shared.Network.Vector2 ToProtoVector()
        {
            return new Shared.Network.Vector2
            {
                X = x,
                Y = y
            };
        }

        public static Position2D FromProtoVector(Shared.Network.Vector2 pos)
        {
            return new Position2D(pos.X, pos.Y);
        }

        public static float Distance(Position2D a, Position2D b)
        {
            return (float)Mathf.Sqrt(Mathf.Pow(a.x - b.x, 2) + Mathf.Pow(a.y - b.y, 2));
        }
    }
}