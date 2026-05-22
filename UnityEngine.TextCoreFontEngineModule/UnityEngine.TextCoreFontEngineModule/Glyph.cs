using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.TextCore.LowLevel;

namespace UnityEngine.TextCore
{
	// Token: 0x02000006 RID: 6
	[UsedByNativeCode]
	[Serializable]
	[StructLayout(0)]
	public class Glyph
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002470 File Offset: 0x00000670
		public uint index
		{
			get
			{
				return this.m_Index;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002488 File Offset: 0x00000688
		public GlyphMetrics metrics
		{
			get
			{
				return this.m_Metrics;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000024A0 File Offset: 0x000006A0
		public GlyphRect glyphRect
		{
			get
			{
				return this.m_GlyphRect;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000024B8 File Offset: 0x000006B8
		public float scale
		{
			get
			{
				return this.m_Scale;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000024D0 File Offset: 0x000006D0
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000024E8 File Offset: 0x000006E8
		public int atlasIndex
		{
			get
			{
				return this.m_AtlasIndex;
			}
			set
			{
				this.m_AtlasIndex = value;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000024F2 File Offset: 0x000006F2
		public Glyph()
		{
			this.m_Index = 0U;
			this.m_Metrics = default(GlyphMetrics);
			this.m_GlyphRect = default(GlyphRect);
			this.m_Scale = 1f;
			this.m_AtlasIndex = 0;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002530 File Offset: 0x00000730
		internal Glyph(GlyphMarshallingStruct glyphStruct)
		{
			this.m_Index = glyphStruct.index;
			this.m_Metrics = glyphStruct.metrics;
			this.m_GlyphRect = glyphStruct.glyphRect;
			this.m_Scale = glyphStruct.scale;
			this.m_AtlasIndex = glyphStruct.atlasIndex;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002581 File Offset: 0x00000781
		public Glyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex)
		{
			this.m_Index = index;
			this.m_Metrics = metrics;
			this.m_GlyphRect = glyphRect;
			this.m_Scale = scale;
			this.m_AtlasIndex = atlasIndex;
		}

		// Token: 0x04000026 RID: 38
		[SerializeField]
		[NativeName("index")]
		private uint m_Index;

		// Token: 0x04000027 RID: 39
		[SerializeField]
		[NativeName("metrics")]
		private GlyphMetrics m_Metrics;

		// Token: 0x04000028 RID: 40
		[SerializeField]
		[NativeName("glyphRect")]
		private GlyphRect m_GlyphRect;

		// Token: 0x04000029 RID: 41
		[NativeName("scale")]
		[SerializeField]
		private float m_Scale;

		// Token: 0x0400002A RID: 42
		[NativeName("atlasIndex")]
		[SerializeField]
		private int m_AtlasIndex;

		// Token: 0x0400002B RID: 43
		[NativeName("type")]
		[SerializeField]
		private GlyphClassDefinitionType m_ClassDefinitionType;
	}
}
