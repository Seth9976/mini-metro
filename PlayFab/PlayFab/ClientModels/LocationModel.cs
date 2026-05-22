using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200036D RID: 877
	[Serializable]
	public class LocationModel : PlayFabBaseModel
	{
		// Token: 0x040011D3 RID: 4563
		public string City;

		// Token: 0x040011D4 RID: 4564
		public ContinentCode? ContinentCode;

		// Token: 0x040011D5 RID: 4565
		public CountryCode? CountryCode;

		// Token: 0x040011D6 RID: 4566
		public double? Latitude;

		// Token: 0x040011D7 RID: 4567
		public double? Longitude;
	}
}
