using System;
using UnityEngine;

// Token: 0x0200004F RID: 79
public static class RXUtils
{
	// Token: 0x060002AB RID: 683 RVA: 0x0000DF04 File Offset: 0x0000C104
	public static float GetAngle(this Vector2 vector)
	{
		return Mathf.Atan2(-vector.y, vector.x) * 57.295776f;
	}

	// Token: 0x060002AC RID: 684 RVA: 0x0000DF1E File Offset: 0x0000C11E
	public static float GetRadians(this Vector2 vector)
	{
		return Mathf.Atan2(-vector.y, vector.x);
	}

	// Token: 0x060002AD RID: 685 RVA: 0x0000DF32 File Offset: 0x0000C132
	public static Rect ExpandRect(Rect rect, float paddingX, float paddingY)
	{
		return new Rect(rect.x - paddingX, rect.y - paddingY, rect.width + paddingX * 2f, rect.height + paddingY * 2f);
	}

	// Token: 0x060002AE RID: 686 RVA: 0x0000DF6C File Offset: 0x0000C16C
	public static void LogRect(string name, Rect rect)
	{
		Debug.Log(string.Concat(new string[]
		{
			name,
			": (",
			rect.x.ToString(),
			",",
			rect.y.ToString(),
			",",
			rect.width.ToString(),
			",",
			rect.height.ToString(),
			")"
		}));
	}

	// Token: 0x060002AF RID: 687 RVA: 0x0000E000 File Offset: 0x0000C200
	public static void LogVectors(string name, params Vector2[] args)
	{
		string text = string.Concat(new string[]
		{
			name,
			": ",
			args.Length.ToString(),
			" Vector2 ",
			args[0].ToString()
		});
		for (int i = 1; i < args.Length; i++)
		{
			Vector2 vector = args[i];
			text = text + ", " + vector.ToString();
		}
		Debug.Log(text);
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x0000E088 File Offset: 0x0000C288
	public static void LogVectors(string name, params Vector3[] args)
	{
		string text = string.Concat(new string[]
		{
			name,
			": ",
			args.Length.ToString(),
			" Vector3 ",
			args[0].ToString()
		});
		for (int i = 1; i < args.Length; i++)
		{
			Vector3 vector = args[i];
			text = text + ", " + vector.ToString();
		}
		Debug.Log(text);
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0000E110 File Offset: 0x0000C310
	public static void LogVectorsDetailed(string name, params Vector2[] args)
	{
		string text = string.Concat(new string[]
		{
			name,
			": ",
			args.Length.ToString(),
			" Vector2 ",
			RXUtils.VectorDetailedToString(args[0])
		});
		for (int i = 1; i < args.Length; i++)
		{
			Vector2 vector = args[i];
			text = text + ", " + RXUtils.VectorDetailedToString(vector);
		}
		Debug.Log(text);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x0000E188 File Offset: 0x0000C388
	public static string VectorDetailedToString(Vector2 vector)
	{
		return string.Concat(new string[]
		{
			"(",
			vector.x.ToString(),
			",",
			vector.y.ToString(),
			")"
		});
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
	public static Color GetColorFromHex(uint hex)
	{
		uint num = hex >> 16;
		uint num2 = hex - (num << 16);
		uint num3 = num2 >> 8;
		uint num4 = num2 - (num3 << 8);
		return new Color(num / 255f, num3 / 255f, num4 / 255f);
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x0000E219 File Offset: 0x0000C419
	public static Color GetColorFromHex(string hexString)
	{
		return RXUtils.GetColorFromHex(Convert.ToUInt32(hexString, 16));
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x0000E228 File Offset: 0x0000C428
	public static Vector2 GetVector2FromString(string input)
	{
		string[] array = input.Split(new char[] { ',' });
		return new Vector2(float.Parse(array[0]), float.Parse(array[1]));
	}
}
