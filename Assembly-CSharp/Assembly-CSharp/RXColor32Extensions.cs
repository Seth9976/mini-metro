using System;
using UnityEngine;

// Token: 0x02000048 RID: 72
public static class RXColor32Extensions
{
	// Token: 0x0600028A RID: 650 RVA: 0x0000D7C3 File Offset: 0x0000B9C3
	public static bool Equals(this Color32 lhs, Color32 rhs)
	{
		return lhs.r == rhs.r && lhs.g == rhs.g && lhs.b == rhs.b && lhs.a == rhs.a;
	}
}
