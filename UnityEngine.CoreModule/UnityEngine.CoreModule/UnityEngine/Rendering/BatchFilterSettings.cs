using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000267 RID: 615
	public struct BatchFilterSettings
	{
		// Token: 0x040006C4 RID: 1732
		public uint renderingLayerMask;

		// Token: 0x040006C5 RID: 1733
		public byte layer;

		// Token: 0x040006C6 RID: 1734
		private byte m_motionMode;

		// Token: 0x040006C7 RID: 1735
		private byte m_shadowMode;

		// Token: 0x040006C8 RID: 1736
		private byte m_receiveShadows;

		// Token: 0x040006C9 RID: 1737
		private byte m_staticShadowCaster;

		// Token: 0x040006CA RID: 1738
		private byte m_allDepthSorted;
	}
}
