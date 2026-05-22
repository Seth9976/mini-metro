using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200012D RID: 301
	[Serializable]
	public class Statistics : PlayFabBaseModel
	{
		// Token: 0x04000716 RID: 1814
		public double Average;

		// Token: 0x04000717 RID: 1815
		public double Percentile50;

		// Token: 0x04000718 RID: 1816
		public double Percentile90;

		// Token: 0x04000719 RID: 1817
		public double Percentile99;
	}
}
