using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore
{
	// Token: 0x02000005 RID: 5
	[UsedByNativeCode]
	[Serializable]
	public struct GlyphMetrics : IEquatable<GlyphMetrics>
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002360 File Offset: 0x00000560
		public float width
		{
			get
			{
				return this.m_Width;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002378 File Offset: 0x00000578
		public float height
		{
			get
			{
				return this.m_Height;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002390 File Offset: 0x00000590
		public float horizontalBearingX
		{
			get
			{
				return this.m_HorizontalBearingX;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000023A8 File Offset: 0x000005A8
		public float horizontalBearingY
		{
			get
			{
				return this.m_HorizontalBearingY;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000023C0 File Offset: 0x000005C0
		public float horizontalAdvance
		{
			get
			{
				return this.m_HorizontalAdvance;
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000023D8 File Offset: 0x000005D8
		public GlyphMetrics(float width, float height, float bearingX, float bearingY, float advance)
		{
			this.m_Width = width;
			this.m_Height = height;
			this.m_HorizontalBearingX = bearingX;
			this.m_HorizontalBearingY = bearingY;
			this.m_HorizontalAdvance = advance;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002400 File Offset: 0x00000600
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002424 File Offset: 0x00000624
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002448 File Offset: 0x00000648
		public bool Equals(GlyphMetrics other)
		{
			return base.Equals(other);
		}

		// Token: 0x04000021 RID: 33
		[SerializeField]
		[NativeName("width")]
		private float m_Width;

		// Token: 0x04000022 RID: 34
		[SerializeField]
		[NativeName("height")]
		private float m_Height;

		// Token: 0x04000023 RID: 35
		[NativeName("horizontalBearingX")]
		[SerializeField]
		private float m_HorizontalBearingX;

		// Token: 0x04000024 RID: 36
		[SerializeField]
		[NativeName("horizontalBearingY")]
		private float m_HorizontalBearingY;

		// Token: 0x04000025 RID: 37
		[NativeName("horizontalAdvance")]
		[SerializeField]
		private float m_HorizontalAdvance;
	}
}
