using System;
using System.Text;
using UnityEngine;

// Token: 0x02000047 RID: 71
public static class RXDebug
{
	// Token: 0x06000289 RID: 649 RVA: 0x0000D764 File Offset: 0x0000B964
	public static void Log(params object[] objects)
	{
		string text;
		if (objects.Length == 1)
		{
			text = objects[0].ToString();
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = objects.Length;
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append(objects[i].ToString());
				if (i < num - 1)
				{
					stringBuilder.Append(',');
				}
			}
			text = stringBuilder.ToString();
		}
		Debug.Log(text);
	}
}
