using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001B7 RID: 439
	[Serializable]
	public class CatalogItem : PlayFabBaseModel
	{
		// Token: 0x040008F4 RID: 2292
		public List<CatalogAlternateId> AlternateIds;

		// Token: 0x040008F5 RID: 2293
		public List<Content> Contents;

		// Token: 0x040008F6 RID: 2294
		public string ContentType;

		// Token: 0x040008F7 RID: 2295
		public DateTime? CreationDate;

		// Token: 0x040008F8 RID: 2296
		public EntityKey CreatorEntity;

		// Token: 0x040008F9 RID: 2297
		public List<DeepLink> DeepLinks;

		// Token: 0x040008FA RID: 2298
		public Dictionary<string, string> Description;

		// Token: 0x040008FB RID: 2299
		public object DisplayProperties;

		// Token: 0x040008FC RID: 2300
		public string DisplayVersion;

		// Token: 0x040008FD RID: 2301
		public DateTime? EndDate;

		// Token: 0x040008FE RID: 2302
		public string ETag;

		// Token: 0x040008FF RID: 2303
		public string Id;

		// Token: 0x04000900 RID: 2304
		public List<Image> Images;

		// Token: 0x04000901 RID: 2305
		public bool? IsHidden;

		// Token: 0x04000902 RID: 2306
		public List<CatalogItemReference> ItemReferences;

		// Token: 0x04000903 RID: 2307
		public Dictionary<string, KeywordSet> Keywords;

		// Token: 0x04000904 RID: 2308
		public DateTime? LastModifiedDate;

		// Token: 0x04000905 RID: 2309
		public ModerationState Moderation;

		// Token: 0x04000906 RID: 2310
		public List<string> Platforms;

		// Token: 0x04000907 RID: 2311
		public CatalogPriceOptions PriceOptions;

		// Token: 0x04000908 RID: 2312
		public Rating Rating;

		// Token: 0x04000909 RID: 2313
		public DateTime? StartDate;

		// Token: 0x0400090A RID: 2314
		public StoreDetails StoreDetails;

		// Token: 0x0400090B RID: 2315
		public List<string> Tags;

		// Token: 0x0400090C RID: 2316
		public Dictionary<string, string> Title;

		// Token: 0x0400090D RID: 2317
		public string Type;
	}
}
