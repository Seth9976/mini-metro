using System;

namespace UnityEngine
{
	// Token: 0x02000074 RID: 116
	public enum RuntimePlatform
	{
		// Token: 0x040000FB RID: 251
		OSXEditor,
		// Token: 0x040000FC RID: 252
		OSXPlayer,
		// Token: 0x040000FD RID: 253
		WindowsPlayer,
		// Token: 0x040000FE RID: 254
		[Obsolete("WebPlayer export is no longer supported in Unity 5.4+.", true)]
		OSXWebPlayer,
		// Token: 0x040000FF RID: 255
		[Obsolete("Dashboard widget on Mac OS X export is no longer supported in Unity 5.4+.", true)]
		OSXDashboardPlayer,
		// Token: 0x04000100 RID: 256
		[Obsolete("WebPlayer export is no longer supported in Unity 5.4+.", true)]
		WindowsWebPlayer,
		// Token: 0x04000101 RID: 257
		WindowsEditor = 7,
		// Token: 0x04000102 RID: 258
		IPhonePlayer,
		// Token: 0x04000103 RID: 259
		[Obsolete("Xbox360 export is no longer supported in Unity 5.5+.")]
		XBOX360 = 10,
		// Token: 0x04000104 RID: 260
		[Obsolete("PS3 export is no longer supported in Unity >=5.5.")]
		PS3 = 9,
		// Token: 0x04000105 RID: 261
		Android = 11,
		// Token: 0x04000106 RID: 262
		[Obsolete("NaCl export is no longer supported in Unity 5.0+.")]
		NaCl,
		// Token: 0x04000107 RID: 263
		[Obsolete("FlashPlayer export is no longer supported in Unity 5.0+.")]
		FlashPlayer = 15,
		// Token: 0x04000108 RID: 264
		LinuxPlayer = 13,
		// Token: 0x04000109 RID: 265
		LinuxEditor = 16,
		// Token: 0x0400010A RID: 266
		WebGLPlayer,
		// Token: 0x0400010B RID: 267
		[Obsolete("Use WSAPlayerX86 instead")]
		MetroPlayerX86,
		// Token: 0x0400010C RID: 268
		WSAPlayerX86 = 18,
		// Token: 0x0400010D RID: 269
		[Obsolete("Use WSAPlayerX64 instead")]
		MetroPlayerX64,
		// Token: 0x0400010E RID: 270
		WSAPlayerX64 = 19,
		// Token: 0x0400010F RID: 271
		[Obsolete("Use WSAPlayerARM instead")]
		MetroPlayerARM,
		// Token: 0x04000110 RID: 272
		WSAPlayerARM = 20,
		// Token: 0x04000111 RID: 273
		[Obsolete("Windows Phone 8 was removed in 5.3")]
		WP8Player,
		// Token: 0x04000112 RID: 274
		[Obsolete("BlackBerryPlayer export is no longer supported in Unity 5.4+.")]
		BlackBerryPlayer,
		// Token: 0x04000113 RID: 275
		[Obsolete("TizenPlayer export is no longer supported in Unity 2017.3+.")]
		TizenPlayer,
		// Token: 0x04000114 RID: 276
		[Obsolete("PSP2 is no longer supported as of Unity 2018.3")]
		PSP2,
		// Token: 0x04000115 RID: 277
		PS4,
		// Token: 0x04000116 RID: 278
		[Obsolete("PSM export is no longer supported in Unity >= 5.3")]
		PSM,
		// Token: 0x04000117 RID: 279
		XboxOne,
		// Token: 0x04000118 RID: 280
		[Obsolete("SamsungTVPlayer export is no longer supported in Unity 2017.3+.")]
		SamsungTVPlayer,
		// Token: 0x04000119 RID: 281
		[Obsolete("Wii U is no longer supported in Unity 2018.1+.")]
		WiiU = 30,
		// Token: 0x0400011A RID: 282
		tvOS,
		// Token: 0x0400011B RID: 283
		Switch,
		// Token: 0x0400011C RID: 284
		[Obsolete("Lumin is no longer supported in Unity 2022.2")]
		Lumin,
		// Token: 0x0400011D RID: 285
		Stadia,
		// Token: 0x0400011E RID: 286
		[Obsolete("Use LinuxPlayer instead")]
		CloudRendering,
		// Token: 0x0400011F RID: 287
		[Obsolete("GameCoreScarlett is deprecated, please use GameCoreXboxSeries (UnityUpgradable) -> GameCoreXboxSeries", false)]
		GameCoreScarlett = -1,
		// Token: 0x04000120 RID: 288
		GameCoreXboxSeries = 36,
		// Token: 0x04000121 RID: 289
		GameCoreXboxOne,
		// Token: 0x04000122 RID: 290
		PS5,
		// Token: 0x04000123 RID: 291
		EmbeddedLinuxArm64,
		// Token: 0x04000124 RID: 292
		EmbeddedLinuxArm32,
		// Token: 0x04000125 RID: 293
		EmbeddedLinuxX64,
		// Token: 0x04000126 RID: 294
		EmbeddedLinuxX86,
		// Token: 0x04000127 RID: 295
		LinuxServer,
		// Token: 0x04000128 RID: 296
		WindowsServer,
		// Token: 0x04000129 RID: 297
		OSXServer,
		// Token: 0x0400012A RID: 298
		QNXArm32,
		// Token: 0x0400012B RID: 299
		QNXArm64,
		// Token: 0x0400012C RID: 300
		QNXX64,
		// Token: 0x0400012D RID: 301
		QNXX86,
		// Token: 0x0400012E RID: 302
		VisionOS
	}
}
