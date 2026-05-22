using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000127 RID: 295
	[Serializable]
	public class ServerResourceConstraintParams : PlayFabBaseModel
	{
		// Token: 0x04000704 RID: 1796
		public double CpuLimit;

		// Token: 0x04000705 RID: 1797
		public double MemoryLimitGB;
	}
}
