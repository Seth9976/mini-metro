using System;
using System.ComponentModel;

namespace UnityEngine
{
	// Token: 0x020000B8 RID: 184
	public enum TextureFormat
	{
		// Token: 0x04000225 RID: 549
		Alpha8 = 1,
		// Token: 0x04000226 RID: 550
		ARGB4444,
		// Token: 0x04000227 RID: 551
		RGB24,
		// Token: 0x04000228 RID: 552
		RGBA32,
		// Token: 0x04000229 RID: 553
		ARGB32,
		// Token: 0x0400022A RID: 554
		RGB565 = 7,
		// Token: 0x0400022B RID: 555
		R16 = 9,
		// Token: 0x0400022C RID: 556
		DXT1,
		// Token: 0x0400022D RID: 557
		DXT5 = 12,
		// Token: 0x0400022E RID: 558
		RGBA4444,
		// Token: 0x0400022F RID: 559
		BGRA32,
		// Token: 0x04000230 RID: 560
		RHalf,
		// Token: 0x04000231 RID: 561
		RGHalf,
		// Token: 0x04000232 RID: 562
		RGBAHalf,
		// Token: 0x04000233 RID: 563
		RFloat,
		// Token: 0x04000234 RID: 564
		RGFloat,
		// Token: 0x04000235 RID: 565
		RGBAFloat,
		// Token: 0x04000236 RID: 566
		YUY2,
		// Token: 0x04000237 RID: 567
		RGB9e5Float,
		// Token: 0x04000238 RID: 568
		BC4 = 26,
		// Token: 0x04000239 RID: 569
		BC5,
		// Token: 0x0400023A RID: 570
		BC6H = 24,
		// Token: 0x0400023B RID: 571
		BC7,
		// Token: 0x0400023C RID: 572
		DXT1Crunched = 28,
		// Token: 0x0400023D RID: 573
		DXT5Crunched,
		// Token: 0x0400023E RID: 574
		PVRTC_RGB2,
		// Token: 0x0400023F RID: 575
		PVRTC_RGBA2,
		// Token: 0x04000240 RID: 576
		PVRTC_RGB4,
		// Token: 0x04000241 RID: 577
		PVRTC_RGBA4,
		// Token: 0x04000242 RID: 578
		ETC_RGB4,
		// Token: 0x04000243 RID: 579
		EAC_R = 41,
		// Token: 0x04000244 RID: 580
		EAC_R_SIGNED,
		// Token: 0x04000245 RID: 581
		EAC_RG,
		// Token: 0x04000246 RID: 582
		EAC_RG_SIGNED,
		// Token: 0x04000247 RID: 583
		ETC2_RGB,
		// Token: 0x04000248 RID: 584
		ETC2_RGBA1,
		// Token: 0x04000249 RID: 585
		ETC2_RGBA8,
		// Token: 0x0400024A RID: 586
		ASTC_4x4,
		// Token: 0x0400024B RID: 587
		ASTC_5x5,
		// Token: 0x0400024C RID: 588
		ASTC_6x6,
		// Token: 0x0400024D RID: 589
		ASTC_8x8,
		// Token: 0x0400024E RID: 590
		ASTC_10x10,
		// Token: 0x0400024F RID: 591
		ASTC_12x12,
		// Token: 0x04000250 RID: 592
		[Obsolete("Nintendo 3DS is no longer supported.")]
		ETC_RGB4_3DS = 60,
		// Token: 0x04000251 RID: 593
		[Obsolete("Nintendo 3DS is no longer supported.")]
		ETC_RGBA8_3DS,
		// Token: 0x04000252 RID: 594
		RG16,
		// Token: 0x04000253 RID: 595
		R8,
		// Token: 0x04000254 RID: 596
		ETC_RGB4Crunched,
		// Token: 0x04000255 RID: 597
		ETC2_RGBA8Crunched,
		// Token: 0x04000256 RID: 598
		ASTC_HDR_4x4,
		// Token: 0x04000257 RID: 599
		ASTC_HDR_5x5,
		// Token: 0x04000258 RID: 600
		ASTC_HDR_6x6,
		// Token: 0x04000259 RID: 601
		ASTC_HDR_8x8,
		// Token: 0x0400025A RID: 602
		ASTC_HDR_10x10,
		// Token: 0x0400025B RID: 603
		ASTC_HDR_12x12,
		// Token: 0x0400025C RID: 604
		RG32,
		// Token: 0x0400025D RID: 605
		RGB48,
		// Token: 0x0400025E RID: 606
		RGBA64,
		// Token: 0x0400025F RID: 607
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Enum member TextureFormat.ASTC_RGB_4x4 has been deprecated. Use ASTC_4x4 instead (UnityUpgradable) -> ASTC_4x4")]
		ASTC_RGB_4x4 = 48,
		// Token: 0x04000260 RID: 608
		[Obsolete("Enum member TextureFormat.ASTC_RGB_5x5 has been deprecated. Use ASTC_5x5 instead (UnityUpgradable) -> ASTC_5x5")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGB_5x5,
		// Token: 0x04000261 RID: 609
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Enum member TextureFormat.ASTC_RGB_6x6 has been deprecated. Use ASTC_6x6 instead (UnityUpgradable) -> ASTC_6x6")]
		ASTC_RGB_6x6,
		// Token: 0x04000262 RID: 610
		[Obsolete("Enum member TextureFormat.ASTC_RGB_8x8 has been deprecated. Use ASTC_8x8 instead (UnityUpgradable) -> ASTC_8x8")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGB_8x8,
		// Token: 0x04000263 RID: 611
		[Obsolete("Enum member TextureFormat.ASTC_RGB_10x10 has been deprecated. Use ASTC_10x10 instead (UnityUpgradable) -> ASTC_10x10")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGB_10x10,
		// Token: 0x04000264 RID: 612
		[Obsolete("Enum member TextureFormat.ASTC_RGB_12x12 has been deprecated. Use ASTC_12x12 instead (UnityUpgradable) -> ASTC_12x12")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGB_12x12,
		// Token: 0x04000265 RID: 613
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_4x4 has been deprecated. Use ASTC_4x4 instead (UnityUpgradable) -> ASTC_4x4")]
		ASTC_RGBA_4x4,
		// Token: 0x04000266 RID: 614
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_5x5 has been deprecated. Use ASTC_5x5 instead (UnityUpgradable) -> ASTC_5x5")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_5x5,
		// Token: 0x04000267 RID: 615
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_6x6 has been deprecated. Use ASTC_6x6 instead (UnityUpgradable) -> ASTC_6x6")]
		ASTC_RGBA_6x6,
		// Token: 0x04000268 RID: 616
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_8x8 has been deprecated. Use ASTC_8x8 instead (UnityUpgradable) -> ASTC_8x8")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_8x8,
		// Token: 0x04000269 RID: 617
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_10x10 has been deprecated. Use ASTC_10x10 instead (UnityUpgradable) -> ASTC_10x10")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_10x10,
		// Token: 0x0400026A RID: 618
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_12x12 has been deprecated. Use ASTC_12x12 instead (UnityUpgradable) -> ASTC_12x12")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_12x12
	}
}
