using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000053 RID: 83
public static class RXRandom
{
	// Token: 0x060002C7 RID: 711 RVA: 0x0000E68E File Offset: 0x0000C88E
	public static float Float()
	{
		return (float)RXRandom._randomSource.NextDouble();
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0000E69B File Offset: 0x0000C89B
	public static float Float(int seed)
	{
		return (float)new global::System.Random(seed).NextDouble();
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x0000E6A9 File Offset: 0x0000C8A9
	public static double Double()
	{
		return RXRandom._randomSource.NextDouble();
	}

	// Token: 0x060002CA RID: 714 RVA: 0x0000E6B5 File Offset: 0x0000C8B5
	public static float Float(float max)
	{
		return (float)RXRandom._randomSource.NextDouble() * max;
	}

	// Token: 0x060002CB RID: 715 RVA: 0x0000E6C4 File Offset: 0x0000C8C4
	public static int Int()
	{
		return RXRandom._randomSource.Next();
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
	public static int Int(int max)
	{
		if (max == 0)
		{
			return 0;
		}
		return RXRandom._randomSource.Next() % max;
	}

	// Token: 0x060002CD RID: 717 RVA: 0x0000E6E3 File Offset: 0x0000C8E3
	public static float Range(float low, float high)
	{
		return low + (high - low) * (float)RXRandom._randomSource.NextDouble();
	}

	// Token: 0x060002CE RID: 718 RVA: 0x0000E6F8 File Offset: 0x0000C8F8
	public static int Range(int low, int high)
	{
		int num = high - low;
		if (num == 0)
		{
			return 0;
		}
		return low + RXRandom._randomSource.Next() % num;
	}

	// Token: 0x060002CF RID: 719 RVA: 0x0000E71C File Offset: 0x0000C91C
	public static bool Bool()
	{
		return RXRandom._randomSource.NextDouble() < 0.5;
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x0000E733 File Offset: 0x0000C933
	public static object Select(params object[] objects)
	{
		return objects[RXRandom._randomSource.Next() % objects.Length];
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x0000E748 File Offset: 0x0000C948
	public static T AnyItem<T>(T[] items)
	{
		if (items.Length == 0)
		{
			return default(T);
		}
		return items[RXRandom._randomSource.Next() % items.Length];
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x0000E778 File Offset: 0x0000C978
	public static T AnyItem<T>(IReadOnlyList<T> items)
	{
		if (items.Count == 0)
		{
			return default(T);
		}
		return items[RXRandom._randomSource.Next() % items.Count];
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x0000E7B0 File Offset: 0x0000C9B0
	public static Vector2 Vector2Normalized()
	{
		return new Vector2(RXRandom.Range(-1f, 1f), RXRandom.Range(-1f, 1f)).normalized;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x0000E7E8 File Offset: 0x0000C9E8
	public static Vector3 Vector3Normalized()
	{
		return new Vector3(RXRandom.Range(-1f, 1f), RXRandom.Range(-1f, 1f), RXRandom.Range(-1f, 1f)).normalized;
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x0000E82F File Offset: 0x0000CA2F
	public static void ShuffleList<T>(List<T> list)
	{
		list.Shuffle<T>();
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x0000E838 File Offset: 0x0000CA38
	public static void Shuffle<T>(this List<T> list)
	{
		int i = list.Count;
		while (i > 1)
		{
			i--;
			int num = RXRandom._randomSource.Next(i + 1);
			T t = list[num];
			list[num] = list[i];
			list[i] = t;
		}
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x0000E882 File Offset: 0x0000CA82
	private static int RandomComparison<T>(T a, T b)
	{
		if (RXRandom._randomSource.Next() % 2 == 0)
		{
			return -1;
		}
		return 1;
	}

	// Token: 0x04000196 RID: 406
	private static global::System.Random _randomSource = new global::System.Random();
}
