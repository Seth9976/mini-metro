using System;
using UnityEngine;

// Token: 0x02000339 RID: 825
public static class Vector2Extensions
{
	// Token: 0x060022BE RID: 8894 RVA: 0x000A6E4C File Offset: 0x000A504C
	public static Vector2 GetTangent(this Vector2 vector)
	{
		return new Vector2(vector.y, -vector.x);
	}

	// Token: 0x060022BF RID: 8895 RVA: 0x000DD764 File Offset: 0x000DB964
	public static void Rotate(this Vector2 vector, float angle)
	{
		float num = Mathf.Cos(angle);
		float num2 = Mathf.Sin(angle);
		float num3 = vector.x * num - vector.y * num2;
		float num4 = vector.x * num2 + vector.y * num;
		vector.x = num3;
		vector.y = num4;
	}

	// Token: 0x060022C0 RID: 8896 RVA: 0x000DD7B4 File Offset: 0x000DB9B4
	public static Vector2 GetRotatedVector(this Vector2 vector, float angle)
	{
		angle *= 0.017453292f;
		float num = Mathf.Cos(angle);
		float num2 = Mathf.Sin(angle);
		return new Vector2(vector.x * num - vector.y * num2, vector.x * num2 + vector.y * num);
	}

	// Token: 0x060022C1 RID: 8897 RVA: 0x000DD7FF File Offset: 0x000DB9FF
	public static float Cross(this Vector2 lhs, Vector2 rhs)
	{
		return lhs.x * rhs.y - lhs.y * rhs.x;
	}
}
