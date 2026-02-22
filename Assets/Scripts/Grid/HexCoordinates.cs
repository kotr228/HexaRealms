using System;
using UnityEngine;

namespace HexaRealms.Grid
{
    /// <summary>
    /// Cube coordinate system for hexagonal grids.
    /// Constraint: q + r + s == 0.
    /// Supports conversion to/from offset coordinates and world positions.
    /// </summary>
    [Serializable]
    public struct HexCoordinates : IEquatable<HexCoordinates>
    {
        public int Q; // column
        public int R; // row
        public int S; // derived: -Q - R

        public HexCoordinates(int q, int r)
        {
            Q = q;
            R = r;
            S = -q - r;
        }

        // ── Neighbours ───────────────────────────────────────────────────────
        private static readonly HexCoordinates[] Directions =
        {
            new( 1,  0), new( 1, -1), new( 0, -1),
            new(-1,  0), new(-1,  1), new( 0,  1)
        };

        public HexCoordinates Neighbour(int direction) =>
            this + Directions[direction % 6];

        public HexCoordinates[] AllNeighbours()
        {
            var result = new HexCoordinates[6];
            for (int i = 0; i < 6; i++) result[i] = Neighbour(i);
            return result;
        }

        // ── Distance ─────────────────────────────────────────────────────────
        public int DistanceTo(HexCoordinates other)
        {
            return (Math.Abs(Q - other.Q) + Math.Abs(R - other.R) + Math.Abs(S - other.S)) / 2;
        }

        // ── Arithmetic ───────────────────────────────────────────────────────
        public static HexCoordinates operator +(HexCoordinates a, HexCoordinates b) => new(a.Q + b.Q, a.R + b.R);
        public static HexCoordinates operator -(HexCoordinates a, HexCoordinates b) => new(a.Q - b.Q, a.R - b.R);

        // ── Coordinate Conversion ─────────────────────────────────────────────
        /// <summary>Convert flat-top hex to world position (xz plane).</summary>
        public Vector3 ToWorldPosition(float hexSize = 1f)
        {
            float x = hexSize * (3f / 2f * Q);
            float z = hexSize * (Mathf.Sqrt(3f) / 2f * Q + Mathf.Sqrt(3f) * R);
            return new Vector3(x, 0f, z);
        }

        /// <summary>Convert world position to nearest hex cube coordinates.</summary>
        public static HexCoordinates FromWorldPosition(Vector3 worldPos, float hexSize = 1f)
        {
            float q = (2f / 3f * worldPos.x) / hexSize;
            float r = (-1f / 3f * worldPos.x + Mathf.Sqrt(3f) / 3f * worldPos.z) / hexSize;
            return RoundCube(q, r);
        }

        private static HexCoordinates RoundCube(float q, float r)
        {
            float s = -q - r;
            int rQ = Mathf.RoundToInt(q);
            int rR = Mathf.RoundToInt(r);
            int rS = Mathf.RoundToInt(s);

            float dQ = Mathf.Abs(rQ - q);
            float dR = Mathf.Abs(rR - r);
            float dS = Mathf.Abs(rS - s);

            if (dQ > dR && dQ > dS)      rQ = -rR - rS;
            else if (dR > dS)             rR = -rQ - rS;

            return new HexCoordinates(rQ, rR);
        }

        // ── Offset Coordinate Conversion (odd-r) ─────────────────────────────
        public static HexCoordinates FromOffsetCoordinates(int col, int row)
        {
            int q = col - (row - (row & 1)) / 2;
            int r = row;
            return new HexCoordinates(q, r);
        }

        public Vector2Int ToOffsetCoordinates()
        {
            int col = Q + (R - (R & 1)) / 2;
            int row = R;
            return new Vector2Int(col, row);
        }

        // ── Line of Sight (Bresenham) ─────────────────────────────────────────
        public static HexCoordinates[] LineBetween(HexCoordinates a, HexCoordinates b)
        {
            int dist = a.DistanceTo(b);
            if (dist == 0) return new[] { a };
            var result = new HexCoordinates[dist + 1];
            for (int i = 0; i <= dist; i++)
            {
                float t = (float)i / dist;
                result[i] = RoundCube(
                    Mathf.Lerp(a.Q, b.Q, t),
                    Mathf.Lerp(a.R, b.R, t));
            }
            return result;
        }

        // ── Ring / Range ──────────────────────────────────────────────────────
        public static HexCoordinates[] Ring(HexCoordinates center, int radius)
        {
            if (radius == 0) return new[] { center };
            var results = new System.Collections.Generic.List<HexCoordinates>();
            var current = center + new HexCoordinates(-radius, radius); // start at 6th direction * radius
            for (int i = 0; i < 6; i++)
                for (int j = 0; j < radius; j++)
                {
                    results.Add(current);
                    current = current.Neighbour(i);
                }
            return results.ToArray();
        }

        // ── Equality ──────────────────────────────────────────────────────────
        public bool Equals(HexCoordinates other) => Q == other.Q && R == other.R;
        public override bool Equals(object obj) => obj is HexCoordinates h && Equals(h);
        public override int  GetHashCode()       => HashCode.Combine(Q, R);
        public static bool operator ==(HexCoordinates a, HexCoordinates b) => a.Equals(b);
        public static bool operator !=(HexCoordinates a, HexCoordinates b) => !a.Equals(b);
        public override string ToString() => $"Hex({Q},{R},{S})";
    }
}
