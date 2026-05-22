using System;

namespace UnityEngine.Playables
{
	// Token: 0x0200027C RID: 636
	public struct FrameData
	{
		// Token: 0x0400074C RID: 1868
		internal ulong m_FrameID;

		// Token: 0x0400074D RID: 1869
		internal double m_DeltaTime;

		// Token: 0x0400074E RID: 1870
		internal float m_Weight;

		// Token: 0x0400074F RID: 1871
		internal float m_EffectiveWeight;

		// Token: 0x04000750 RID: 1872
		internal double m_EffectiveParentDelay;

		// Token: 0x04000751 RID: 1873
		internal float m_EffectiveParentSpeed;

		// Token: 0x04000752 RID: 1874
		internal float m_EffectiveSpeed;

		// Token: 0x04000753 RID: 1875
		internal FrameData.Flags m_Flags;

		// Token: 0x04000754 RID: 1876
		internal PlayableOutput m_Output;

		// Token: 0x0200027D RID: 637
		[Flags]
		internal enum Flags
		{
			// Token: 0x04000756 RID: 1878
			Evaluate = 1,
			// Token: 0x04000757 RID: 1879
			SeekOccured = 2,
			// Token: 0x04000758 RID: 1880
			Loop = 4,
			// Token: 0x04000759 RID: 1881
			Hold = 8,
			// Token: 0x0400075A RID: 1882
			EffectivePlayStateDelayed = 16,
			// Token: 0x0400075B RID: 1883
			EffectivePlayStatePlaying = 32
		}
	}
}
