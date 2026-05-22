using System;

namespace Steamworks
{
	// Token: 0x02000145 RID: 325
	[Flags]
	public enum EAppType
	{
		// Token: 0x04000892 RID: 2194
		k_EAppType_Invalid = 0,
		// Token: 0x04000893 RID: 2195
		k_EAppType_Game = 1,
		// Token: 0x04000894 RID: 2196
		k_EAppType_Application = 2,
		// Token: 0x04000895 RID: 2197
		k_EAppType_Tool = 4,
		// Token: 0x04000896 RID: 2198
		k_EAppType_Demo = 8,
		// Token: 0x04000897 RID: 2199
		k_EAppType_Media_DEPRECATED = 16,
		// Token: 0x04000898 RID: 2200
		k_EAppType_DLC = 32,
		// Token: 0x04000899 RID: 2201
		k_EAppType_Guide = 64,
		// Token: 0x0400089A RID: 2202
		k_EAppType_Driver = 128,
		// Token: 0x0400089B RID: 2203
		k_EAppType_Config = 256,
		// Token: 0x0400089C RID: 2204
		k_EAppType_Hardware = 512,
		// Token: 0x0400089D RID: 2205
		k_EAppType_Franchise = 1024,
		// Token: 0x0400089E RID: 2206
		k_EAppType_Video = 2048,
		// Token: 0x0400089F RID: 2207
		k_EAppType_Plugin = 4096,
		// Token: 0x040008A0 RID: 2208
		k_EAppType_MusicAlbum = 8192,
		// Token: 0x040008A1 RID: 2209
		k_EAppType_Series = 16384,
		// Token: 0x040008A2 RID: 2210
		k_EAppType_Comic_UNUSED = 32768,
		// Token: 0x040008A3 RID: 2211
		k_EAppType_Beta = 65536,
		// Token: 0x040008A4 RID: 2212
		k_EAppType_Shortcut = 1073741824,
		// Token: 0x040008A5 RID: 2213
		k_EAppType_DepotOnly = -2147483647
	}
}
