using System;
using UnityEngine;

// Token: 0x020000C9 RID: 201
public static class Audio
{
	// Token: 0x060006BB RID: 1723 RVA: 0x0002C025 File Offset: 0x0002A225
	public static bool Odds(this float chance)
	{
		return chance > 0f && (chance >= 1f || RXRandom.Range(0f, 1f) < chance);
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x0002C050 File Offset: 0x0002A250
	public static int[] Shuffle(int[] array)
	{
		for (int i = array.Length; i > 1; i--)
		{
			int num = RXRandom.Range(0, i);
			int num2 = array[num];
			array[num] = array[i - 1];
			array[i - 1] = num2;
		}
		return array;
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x0002C088 File Offset: 0x0002A288
	public static int[] ShuffleToArray(this int numbers, int lowestInt = 0)
	{
		int[] array = new int[numbers];
		for (int i = 0; i < numbers; i++)
		{
			array[i] = i + lowestInt;
		}
		return Audio.Shuffle(array);
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x0002C0B4 File Offset: 0x0002A2B4
	public static string[] Shuffle(this string[] array)
	{
		int i = array.Length;
		string[] array2 = new string[i];
		array.CopyTo(array2, 0);
		while (i > 1)
		{
			int num = RXRandom.Range(0, i);
			string text = array2[num];
			array2[num] = array2[i - 1];
			array2[i - 1] = text;
			i--;
		}
		return array2;
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x0002C0FC File Offset: 0x0002A2FC
	public static int[] ToPalindrome(this int[] array)
	{
		if (array.Length < 3)
		{
			return array;
		}
		int num = array.Length;
		int[] array2 = new int[num * 2 - 2];
		array.CopyTo(array2, 0);
		for (int i = 0; i < array2.Length - num; i++)
		{
			array2[i + num] = array[num - i - 2];
		}
		return array2;
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x0002C145 File Offset: 0x0002A345
	public static T PickOne<T>(this T[] arr, global::System.Random RandObject = null)
	{
		if (RandObject != null)
		{
			return arr[RandObject.Next(arr.Length)];
		}
		return arr[Audio.D20.Next(arr.Length)];
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x0002C16D File Offset: 0x0002A36D
	public static T PickFrom<T>(params T[] options)
	{
		return options[Audio.D20.Next(options.Length)];
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x0002C182 File Offset: 0x0002A382
	public static int GetRandomIndex<T>(this T[] options)
	{
		return RXRandom.Range(0, options.Length - 1);
	}

	// Token: 0x060006C3 RID: 1731 RVA: 0x0002C18F File Offset: 0x0002A38F
	public static bool IsWithin(this int i, int min, int max)
	{
		return i >= min && i <= max;
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0002C19C File Offset: 0x0002A39C
	public static AudioEnvironment Environment
	{
		get
		{
			return AudioEnvironment.Instance;
		}
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0002C1A3 File Offset: 0x0002A3A3
	public static AudioLoadout Loadout
	{
		get
		{
			return Audio.Environment.loadout;
		}
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0002C1AF File Offset: 0x0002A3AF
	public static City City
	{
		get
		{
			return Audio.Environment.City;
		}
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x0002C1BC File Offset: 0x0002A3BC
	public static float GetLineEfficiency(int lineIndex, bool max = false)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = float.MaxValue;
		for (int i = 0; i < Audio.City.LineCount; i++)
		{
			Line line = Audio.City.GetLine(i);
			float pendingLength = line.PendingLength;
			if (pendingLength > 0f)
			{
				int num4 = line.LiveLinkCount + (line.IsLooping ? 0 : 1);
				float num5 = 100f * (float)num4 / pendingLength;
				num2 = Mathf.Max(num2, num5);
				num3 = Mathf.Min(num3, num5);
				if (line.Index == lineIndex)
				{
					num = num5;
				}
			}
		}
		if (num2 < 0.001f || num < 0.001f || num3 < 0.001f)
		{
			return 0f;
		}
		if (max)
		{
			return num / num2;
		}
		return num3 / num;
	}

	// Token: 0x040003FD RID: 1021
	public const float SQRT_10 = 3.1623f;

	// Token: 0x040003FE RID: 1022
	public const float SQRT_10_INV = 0.31623f;

	// Token: 0x040003FF RID: 1023
	public const float SEMITONE_NEG = 0.9438743f;

	// Token: 0x04000400 RID: 1024
	public const float SEMITONE_POS = 1.059463f;

	// Token: 0x04000401 RID: 1025
	public const float LINE_SELECTED_GAIN_DURATION = 0.25f;

	// Token: 0x04000402 RID: 1026
	public const float LINE_SELECTED_GAIN_OTHER_LINES = 0.25f;

	// Token: 0x04000403 RID: 1027
	public const float LINE_EDITING_GAIN_OTHER_LINES = 0.35f;

	// Token: 0x04000404 RID: 1028
	public static global::System.Random D20 = new global::System.Random();
}
