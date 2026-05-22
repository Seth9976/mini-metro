using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000013 RID: 19
	[UsedByNativeCode]
	[Serializable]
	internal struct GlyphAnchorPoint
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002F3C File Offset: 0x0000113C
		public float xCoordinate
		{
			get
			{
				return this.m_XCoordinate;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002F54 File Offset: 0x00001154
		public float yCoordinate
		{
			get
			{
				return this.m_YCoordinate;
			}
		}

		// Token: 0x0400007A RID: 122
		[SerializeField]
		[NativeName("xPositionAdjustment")]
		private float m_XCoordinate;

		// Token: 0x0400007B RID: 123
		[NativeName("yPositionAdjustment")]
		[SerializeField]
		private float m_YCoordinate;
	}
}
