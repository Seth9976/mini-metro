using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x0200004D RID: 77
public static class RXListExtensions
{
	// Token: 0x060002A0 RID: 672 RVA: 0x0000DD2B File Offset: 0x0000BF2B
	public static void Log<T>(this List<T> list)
	{
		list.Log("");
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x0000DD38 File Offset: 0x0000BF38
	public static void Log<T>(this List<T> list, string name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (name != "")
		{
			stringBuilder.Append(name);
			stringBuilder.Append(": ");
		}
		stringBuilder.Append('[');
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			T t = list[i];
			stringBuilder2.Append(t.ToString());
			if (i < count - 1)
			{
				stringBuilder.Append(',');
			}
		}
		stringBuilder.Append(']');
		Debug.Log(stringBuilder.ToString());
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x0000DDC7 File Offset: 0x0000BFC7
	public static T Unshift<T>(this List<T> list)
	{
		T t = list[0];
		list.RemoveAt(0);
		return t;
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x0000DDD7 File Offset: 0x0000BFD7
	public static T Pop<T>(this List<T> list)
	{
		T t = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
		return t;
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x0000DDF5 File Offset: 0x0000BFF5
	public static T GetLastObject<T>(this List<T> list)
	{
		return list[list.Count - 1];
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x0000DE08 File Offset: 0x0000C008
	public static void InsertionSort<T>(this List<T> list, Comparison<T> comparison)
	{
		int count = list.Count;
		for (int i = 1; i < count; i++)
		{
			T t = list[i];
			int num = i - 1;
			while (num >= 0 && comparison(list[num], t) > 0)
			{
				list[num + 1] = list[num];
				num--;
			}
			list[num + 1] = t;
		}
	}
}
