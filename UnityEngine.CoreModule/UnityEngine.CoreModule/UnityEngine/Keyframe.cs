using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000069 RID: 105
	[RequiredByNativeCode]
	public struct Keyframe
	{
		// Token: 0x040000D4 RID: 212
		private float m_Time;

		// Token: 0x040000D5 RID: 213
		private float m_Value;

		// Token: 0x040000D6 RID: 214
		private float m_InTangent;

		// Token: 0x040000D7 RID: 215
		private float m_OutTangent;

		// Token: 0x040000D8 RID: 216
		private int m_WeightedMode;

		// Token: 0x040000D9 RID: 217
		private float m_InWeight;

		// Token: 0x040000DA RID: 218
		private float m_OutWeight;
	}
}
