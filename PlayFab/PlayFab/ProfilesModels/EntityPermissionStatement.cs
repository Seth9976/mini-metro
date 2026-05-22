using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000053 RID: 83
	[Serializable]
	public class EntityPermissionStatement : PlayFabBaseModel
	{
		// Token: 0x04000383 RID: 899
		public string Action;

		// Token: 0x04000384 RID: 900
		public string Comment;

		// Token: 0x04000385 RID: 901
		public object Condition;

		// Token: 0x04000386 RID: 902
		public EffectType Effect;

		// Token: 0x04000387 RID: 903
		public object Principal;

		// Token: 0x04000388 RID: 904
		public string Resource;
	}
}
