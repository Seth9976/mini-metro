using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001B6 RID: 438
	[Serializable]
	public class CatalogConfig : PlayFabBaseModel
	{
		// Token: 0x040008EA RID: 2282
		public List<EntityKey> AdminEntities;

		// Token: 0x040008EB RID: 2283
		public CatalogSpecificConfig Catalog;

		// Token: 0x040008EC RID: 2284
		public List<DeepLinkFormat> DeepLinkFormats;

		// Token: 0x040008ED RID: 2285
		public List<DisplayPropertyIndexInfo> DisplayPropertyIndexInfos;

		// Token: 0x040008EE RID: 2286
		public FileConfig File;

		// Token: 0x040008EF RID: 2287
		public ImageConfig Image;

		// Token: 0x040008F0 RID: 2288
		public bool IsCatalogEnabled;

		// Token: 0x040008F1 RID: 2289
		public List<string> Platforms;

		// Token: 0x040008F2 RID: 2290
		public List<EntityKey> ReviewerEntities;

		// Token: 0x040008F3 RID: 2291
		public UserGeneratedContentSpecificConfig UserGeneratedContent;
	}
}
