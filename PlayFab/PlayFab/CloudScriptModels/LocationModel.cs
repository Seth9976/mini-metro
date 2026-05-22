using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000269 RID: 617
	[Serializable]
	public class LocationModel : PlayFabBaseModel
	{
		// Token: 0x04000D1E RID: 3358
		public string City;

		// Token: 0x04000D1F RID: 3359
		public ContinentCode? ContinentCode;

		// Token: 0x04000D20 RID: 3360
		public CountryCode? CountryCode;

		// Token: 0x04000D21 RID: 3361
		public double? Latitude;

		// Token: 0x04000D22 RID: 3362
		public double? Longitude;
	}
}
