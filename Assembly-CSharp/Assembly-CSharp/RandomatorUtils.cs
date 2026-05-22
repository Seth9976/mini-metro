using System;
using System.Collections.Generic;

// Token: 0x02000315 RID: 789
public static class RandomatorUtils
{
	// Token: 0x06002164 RID: 8548 RVA: 0x000D7CCC File Offset: 0x000D5ECC
	public static void Shuffle<T>(this List<T> list, Randomator random)
	{
		int i = list.Count;
		while (i > 1)
		{
			i--;
			int num = random.Range(i + 1);
			T t = list[num];
			list[num] = list[i];
			list[i] = t;
		}
	}
}
