using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000C RID: 12
	[UsedByNativeCode]
	public struct UIVertex
	{
		// Token: 0x04000045 RID: 69
		public Vector3 position;

		// Token: 0x04000046 RID: 70
		public Vector3 normal;

		// Token: 0x04000047 RID: 71
		public Vector4 tangent;

		// Token: 0x04000048 RID: 72
		public Color32 color;

		// Token: 0x04000049 RID: 73
		public Vector4 uv0;

		// Token: 0x0400004A RID: 74
		public Vector4 uv1;

		// Token: 0x0400004B RID: 75
		public Vector4 uv2;

		// Token: 0x0400004C RID: 76
		public Vector4 uv3;

		// Token: 0x0400004D RID: 77
		private static readonly Color32 s_DefaultColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400004E RID: 78
		private static readonly Vector4 s_DefaultTangent = new Vector4(1f, 0f, 0f, -1f);

		// Token: 0x0400004F RID: 79
		public static UIVertex simpleVert = new UIVertex
		{
			position = Vector3.zero,
			normal = Vector3.back,
			tangent = UIVertex.s_DefaultTangent,
			color = UIVertex.s_DefaultColor,
			uv0 = Vector4.zero,
			uv1 = Vector4.zero,
			uv2 = Vector4.zero,
			uv3 = Vector4.zero
		};
	}
}
