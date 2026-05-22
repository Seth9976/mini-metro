using System;
using System.Text;
using UnityEngine;

// Token: 0x0200004C RID: 76
public static class RXArrayExtensions
{
	// Token: 0x0600029D RID: 669 RVA: 0x0000DC40 File Offset: 0x0000BE40
	public static void RemoveItem<T>(this T[] items, T itemToRemove, ref int count) where T : class
	{
		bool flag = false;
		for (int i = 0; i < count; i++)
		{
			if (flag)
			{
				T t = items[i];
				items[i - 1] = t;
			}
			else if (items[i] == itemToRemove)
			{
				flag = true;
			}
		}
		if (flag)
		{
			count--;
		}
	}

	// Token: 0x0600029E RID: 670 RVA: 0x0000DC92 File Offset: 0x0000BE92
	public static void Log<T>(this T[] items)
	{
		items.Log("");
	}

	// Token: 0x0600029F RID: 671 RVA: 0x0000DCA0 File Offset: 0x0000BEA0
	public static void Log<T>(this T[] items, string name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (name != "")
		{
			stringBuilder.Append(name);
			stringBuilder.Append(": ");
		}
		stringBuilder.Append('[');
		int num = items.Length;
		for (int i = 0; i < num; i++)
		{
			stringBuilder.Append(items[i].ToString());
			if (i < num - 1)
			{
				stringBuilder.Append(',');
			}
		}
		stringBuilder.Append(']');
		Debug.Log(stringBuilder.ToString());
	}
}
