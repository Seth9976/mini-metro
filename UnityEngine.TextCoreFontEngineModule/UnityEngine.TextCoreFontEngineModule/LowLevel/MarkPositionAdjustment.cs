using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000014 RID: 20
	[UsedByNativeCode]
	[Serializable]
	internal struct MarkPositionAdjustment
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002F6C File Offset: 0x0000116C
		public float xPositionAdjustment
		{
			get
			{
				return this.m_XPositionAdjustment;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002F84 File Offset: 0x00001184
		public float yPositionAdjustment
		{
			get
			{
				return this.m_YPositionAdjustment;
			}
		}

		// Token: 0x0400007C RID: 124
		[NativeName("xCoordinate")]
		[SerializeField]
		private float m_XPositionAdjustment;

		// Token: 0x0400007D RID: 125
		[SerializeField]
		[NativeName("yCoordinate")]
		private float m_YPositionAdjustment;
	}
}
