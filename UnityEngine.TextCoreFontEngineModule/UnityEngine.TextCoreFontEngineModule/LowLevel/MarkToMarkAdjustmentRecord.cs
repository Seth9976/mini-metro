using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000016 RID: 22
	[UsedByNativeCode]
	[Serializable]
	internal struct MarkToMarkAdjustmentRecord
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002FFC File Offset: 0x000011FC
		public uint baseMarkGlyphID
		{
			get
			{
				return this.m_BaseMarkGlyphID;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003014 File Offset: 0x00001214
		public GlyphAnchorPoint baseMarkGlyphAnchorPoint
		{
			get
			{
				return this.m_BaseMarkGlyphAnchorPoint;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000070 RID: 112 RVA: 0x0000302C File Offset: 0x0000122C
		public uint combiningMarkGlyphID
		{
			get
			{
				return this.m_CombiningMarkGlyphID;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003044 File Offset: 0x00001244
		public MarkPositionAdjustment combiningMarkPositionAdjustment
		{
			get
			{
				return this.m_CombiningMarkPositionAdjustment;
			}
		}

		// Token: 0x04000082 RID: 130
		[NativeName("baseMarkGlyphID")]
		[SerializeField]
		private uint m_BaseMarkGlyphID;

		// Token: 0x04000083 RID: 131
		[SerializeField]
		[NativeName("baseMarkAnchor")]
		private GlyphAnchorPoint m_BaseMarkGlyphAnchorPoint;

		// Token: 0x04000084 RID: 132
		[NativeName("combiningMarkGlyphID")]
		[SerializeField]
		private uint m_CombiningMarkGlyphID;

		// Token: 0x04000085 RID: 133
		[NativeName("combiningMarkPositionAdjustment")]
		[SerializeField]
		private MarkPositionAdjustment m_CombiningMarkPositionAdjustment;
	}
}
