using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000015 RID: 21
	[UsedByNativeCode]
	[Serializable]
	internal struct MarkToBaseAdjustmentRecord
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002F9C File Offset: 0x0000119C
		public uint baseGlyphID
		{
			get
			{
				return this.m_BaseGlyphID;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002FB4 File Offset: 0x000011B4
		public GlyphAnchorPoint baseGlyphAnchorPoint
		{
			get
			{
				return this.m_BaseGlyphAnchorPoint;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002FCC File Offset: 0x000011CC
		public uint markGlyphID
		{
			get
			{
				return this.m_MarkGlyphID;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002FE4 File Offset: 0x000011E4
		public MarkPositionAdjustment markPositionAdjustment
		{
			get
			{
				return this.m_MarkPositionAdjustment;
			}
		}

		// Token: 0x0400007E RID: 126
		[NativeName("baseGlyphID")]
		[SerializeField]
		private uint m_BaseGlyphID;

		// Token: 0x0400007F RID: 127
		[SerializeField]
		[NativeName("baseAnchor")]
		private GlyphAnchorPoint m_BaseGlyphAnchorPoint;

		// Token: 0x04000080 RID: 128
		[SerializeField]
		[NativeName("markGlyphID")]
		private uint m_MarkGlyphID;

		// Token: 0x04000081 RID: 129
		[SerializeField]
		[NativeName("markPositionAdjustment")]
		private MarkPositionAdjustment m_MarkPositionAdjustment;
	}
}
