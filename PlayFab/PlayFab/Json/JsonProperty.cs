using System;

namespace PlayFab.Json
{
	// Token: 0x0200003D RID: 61
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class JsonProperty : Attribute
	{
		// Token: 0x0400034C RID: 844
		public string PropertyName;

		// Token: 0x0400034D RID: 845
		public NullValueHandling NullValueHandling;
	}
}
