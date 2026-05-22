using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000250 RID: 592
	[Serializable]
	public class SetObjectInfo : PlayFabBaseModel
	{
		// Token: 0x04000BD0 RID: 3024
		public string ObjectName;

		// Token: 0x04000BD1 RID: 3025
		public string OperationReason;

		// Token: 0x04000BD2 RID: 3026
		public OperationTypes? SetResult;
	}
}
