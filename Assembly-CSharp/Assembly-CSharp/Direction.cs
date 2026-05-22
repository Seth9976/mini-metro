using System;
using UnityEngine;

// Token: 0x02000107 RID: 263
public static class Direction
{
	// Token: 0x06000A90 RID: 2704 RVA: 0x0003EDBC File Offset: 0x0003CFBC
	public static CardinalDirection FromVector(Vector2 vector)
	{
		if (vector.SqrMagnitude() != 1f)
		{
			vector.Normalize();
		}
		if (vector.y > 0f)
		{
			float num = Vector2.Dot(Vector2.up, vector);
			if (num >= Direction.cosPiByEight)
			{
				return CardinalDirection.NORTH;
			}
			if (num >= Direction.cosThreePiByEight)
			{
				if (vector.x <= 0f)
				{
					return CardinalDirection.NORTHWEST;
				}
				return CardinalDirection.NORTHEAST;
			}
			else
			{
				if (vector.x <= 0f)
				{
					return CardinalDirection.WEST;
				}
				return CardinalDirection.EAST;
			}
		}
		else
		{
			float num2 = Vector2.Dot(-Vector2.up, vector);
			if (num2 >= Direction.cosPiByEight)
			{
				return CardinalDirection.SOUTH;
			}
			if (num2 >= Direction.cosThreePiByEight)
			{
				if (vector.x <= 0f)
				{
					return CardinalDirection.SOUTHWEST;
				}
				return CardinalDirection.SOUTHEAST;
			}
			else
			{
				if (vector.x <= 0f)
				{
					return CardinalDirection.WEST;
				}
				return CardinalDirection.EAST;
			}
		}
	}

	// Token: 0x06000A91 RID: 2705 RVA: 0x0003EE70 File Offset: 0x0003D070
	public static Vector2 ToVector(CardinalDirection direction)
	{
		switch (direction)
		{
		case CardinalDirection.NORTH:
			return new Vector2(0f, 1f);
		case CardinalDirection.NORTHEAST:
			return new Vector2(Direction.cosPiByFour, Direction.cosPiByFour);
		case CardinalDirection.EAST:
			return new Vector2(1f, 0f);
		case CardinalDirection.SOUTHEAST:
			return new Vector2(Direction.cosPiByFour, -Direction.cosPiByFour);
		case CardinalDirection.SOUTH:
			return new Vector2(0f, -1f);
		case CardinalDirection.SOUTHWEST:
			return new Vector2(-Direction.cosPiByFour, -Direction.cosPiByFour);
		case CardinalDirection.WEST:
			return new Vector2(-1f, 0f);
		case CardinalDirection.NORTHWEST:
			return new Vector2(-Direction.cosPiByFour, Direction.cosPiByFour);
		default:
			return new Vector2(0f, 0f);
		}
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x0003EF3B File Offset: 0x0003D13B
	public static float ToRadians(CardinalDirection direction)
	{
		return 0.7853982f * (float)(((CardinalDirection)8 - (int)Direction.Rotate(direction, -2)) % (CardinalDirection)8);
	}

	// Token: 0x06000A93 RID: 2707 RVA: 0x0003EF50 File Offset: 0x0003D150
	public static float ToDegrees(CardinalDirection direction)
	{
		return 360f * ((float)Direction.Rotate(direction, -2) / 8f);
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x0003EF68 File Offset: 0x0003D168
	public static int Difference(CardinalDirection a, CardinalDirection b)
	{
		int num = (a + 8 - b) % 8;
		if (num > 4)
		{
			num = 8 - num;
		}
		return num;
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x0003EF86 File Offset: 0x0003D186
	public static CardinalDirection Average(CardinalDirection a, CardinalDirection b)
	{
		if (Math.Abs(a - b) <= 4)
		{
			return (a + (int)b) / CardinalDirection.EAST;
		}
		return (a + (int)b + 8) / CardinalDirection.EAST % (CardinalDirection)8;
	}

	// Token: 0x06000A96 RID: 2710 RVA: 0x0003EFA2 File Offset: 0x0003D1A2
	public static CardinalDirection Opposite(CardinalDirection direction)
	{
		if (direction == CardinalDirection.NONE)
		{
			return direction;
		}
		return Direction.Rotate(direction, 4);
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x0003EFB1 File Offset: 0x0003D1B1
	public static CardinalDirection Rotate(CardinalDirection direction, int steps)
	{
		return (direction + steps + 8) % (CardinalDirection)8;
	}

	// Token: 0x06000A98 RID: 2712 RVA: 0x0003EFBC File Offset: 0x0003D1BC
	public static CardinalDirection Reflect(CardinalDirection direction, CardinalDirection normal)
	{
		int num = (normal - direction + 8) % 8;
		return Direction.Rotate(normal, num);
	}

	// Token: 0x04000607 RID: 1543
	private static float cosPiByEight = Mathf.Cos(0.3926991f);

	// Token: 0x04000608 RID: 1544
	private static float cosThreePiByEight = Mathf.Cos(1.1780972f);

	// Token: 0x04000609 RID: 1545
	private static float cosPiByFour = Mathf.Cos(0.7853982f);
}
