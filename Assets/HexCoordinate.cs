using UnityEngine;

[System.Serializable]
public struct HexCoordinate
{
    public int q, r, s; // Cube coordinates (q + r + s = 0)

    public HexCoordinate(int q, int r)
    {
        this.q = q;
        this.r = r;
        this.s = -q - r; // Ensures q + r + s = 0
    }

    public HexCoordinate(int q, int r, int s)
    {
        this.q = q;
        this.r = r;
        this.s = s;
    }

    // Convert hex coordinates to world position
    public Vector3 ToWorldPosition(float hexSize = 1f)
    {
        float x = hexSize * (3f / 2f * q);
        float z = hexSize * (Mathf.Sqrt(3f) / 2f * q + Mathf.Sqrt(3f) * r);
        return new Vector3(x, 0, z);
    }

    // Convert world position to hex coordinates
    public static HexCoordinate FromWorldPosition(Vector3 worldPos, float hexSize = 1f)
    {
        float q = (2f / 3f * worldPos.x) / hexSize;
        float r = (-1f / 3f * worldPos.x + Mathf.Sqrt(3f) / 3f * worldPos.z) / hexSize;
        return HexRound(q, r);
    }

    // Round fractional hex coordinates to nearest hex
    public static HexCoordinate HexRound(float q, float r)
    {
        float s = -q - r;

        int rq = Mathf.RoundToInt(q);
        int rr = Mathf.RoundToInt(r);
        int rs = Mathf.RoundToInt(s);

        float q_diff = Mathf.Abs(rq - q);
        float r_diff = Mathf.Abs(rr - r);
        float s_diff = Mathf.Abs(rs - s);

        if (q_diff > r_diff && q_diff > s_diff)
        {
            rq = -rr - rs;
        }
        else if (r_diff > s_diff)
        {
            rr = -rq - rs;
        }

        return new HexCoordinate(rq, rr);
    }

    public override string ToString()
    {
        return $"({q}, {r}, {s})";
    }

    public override bool Equals(object obj)
    {
        if (obj is HexCoordinate other)
        {
            return q == other.q && r == other.r && s == other.s;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return q.GetHashCode() ^ (r.GetHashCode() << 2) ^ (s.GetHashCode() >> 2);
    }

    public static bool operator ==(HexCoordinate a, HexCoordinate b)
    {
        return a.q == b.q && a.r == b.r && a.s == b.s;
    }

    public static bool operator !=(HexCoordinate a, HexCoordinate b)
    {
        return !(a == b);
    }
}