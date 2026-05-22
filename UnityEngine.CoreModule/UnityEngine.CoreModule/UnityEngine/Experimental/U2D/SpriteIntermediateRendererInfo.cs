using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.U2D
{
	// Token: 0x0200028B RID: 651
	[NativeHeader("Runtime/2D/Renderer/SpriteRendererGroup.h")]
	[RequiredByNativeCode]
	internal struct SpriteIntermediateRendererInfo
	{
		// Token: 0x0400076F RID: 1903
		public int SpriteID;

		// Token: 0x04000770 RID: 1904
		public int TextureID;

		// Token: 0x04000771 RID: 1905
		public int MaterialID;

		// Token: 0x04000772 RID: 1906
		public Color Color;

		// Token: 0x04000773 RID: 1907
		public Matrix4x4 Transform;

		// Token: 0x04000774 RID: 1908
		public Bounds Bounds;

		// Token: 0x04000775 RID: 1909
		public int Layer;

		// Token: 0x04000776 RID: 1910
		public int SortingLayer;

		// Token: 0x04000777 RID: 1911
		public int SortingOrder;

		// Token: 0x04000778 RID: 1912
		public ulong SceneCullingMask;

		// Token: 0x04000779 RID: 1913
		public IntPtr IndexData;

		// Token: 0x0400077A RID: 1914
		public IntPtr VertexData;

		// Token: 0x0400077B RID: 1915
		public int IndexCount;

		// Token: 0x0400077C RID: 1916
		public int VertexCount;

		// Token: 0x0400077D RID: 1917
		public int ShaderChannelMask;
	}
}
