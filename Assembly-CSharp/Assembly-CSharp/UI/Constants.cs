using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003A8 RID: 936
	public static class Constants
	{
		// Token: 0x04001A07 RID: 6663
		public static CircadianColor WHITE = new CircadianColor(new Color32(243, 243, 243, byte.MaxValue), new Color32(54, 50, 55, byte.MaxValue));

		// Token: 0x04001A08 RID: 6664
		public static CircadianColor PERSISTENT_WHITE = new CircadianColor(new Color32(243, 243, 243, byte.MaxValue), false);

		// Token: 0x04001A09 RID: 6665
		public static CircadianColor BLACK = new CircadianColor(new Color32(54, 50, 55, byte.MaxValue), new Color32(243, 243, 243, byte.MaxValue));

		// Token: 0x04001A0A RID: 6666
		public static CircadianColor PERSISTENT_BLACK = new CircadianColor(new Color32(54, 50, 55, byte.MaxValue), false);

		// Token: 0x04001A0B RID: 6667
		public static CircadianColor BLUE = new CircadianColor(new Color32(82, 140, 189, byte.MaxValue), false);

		// Token: 0x04001A0C RID: 6668
		public static CircadianColor GREEN = new CircadianColor(new Color32(118, 186, 109, byte.MaxValue), false);

		// Token: 0x04001A0D RID: 6669
		public static CircadianColor GREEN_ARROW = new CircadianColor(new Color32(37, 213, 84, byte.MaxValue), false);

		// Token: 0x04001A0E RID: 6670
		public static CircadianColor LIGHT_GREY = new CircadianColor(new Color32(230, 227, 224, byte.MaxValue), true);

		// Token: 0x04001A0F RID: 6671
		public static CircadianColor PERSISTENT_LIGHT_GREY = new CircadianColor(new Color32(230, 227, 224, byte.MaxValue), false);

		// Token: 0x04001A10 RID: 6672
		public static CircadianColor SCRUBBER_TRACK_GREY = new CircadianColor(new Color32(186, 186, 186, byte.MaxValue), true);

		// Token: 0x04001A11 RID: 6673
		public static CircadianColor GREY = new CircadianColor(new Color32(163, 160, 157, byte.MaxValue), true);

		// Token: 0x04001A12 RID: 6674
		public static CircadianColor DIM_GREY = new CircadianColor(new Color32(132, 132, 130, byte.MaxValue), true);

		// Token: 0x04001A13 RID: 6675
		public static CircadianColor DARK_GREY = new CircadianColor(new Color32(97, 97, 89, byte.MaxValue), true);

		// Token: 0x04001A14 RID: 6676
		public static CircadianColor ERROR_GREY = new CircadianColor(new Color32(65, 48, 48, 128), true);

		// Token: 0x04001A15 RID: 6677
		public static CircadianColor TIP_BACKGROUND_GREY = new CircadianColor(new Color32(65, 48, 48, 196), new Color32(190, 207, 207, 196));

		// Token: 0x04001A16 RID: 6678
		public static CircadianColor ERROR_RED = new CircadianColor(new Color32(178, 100, 101, byte.MaxValue), new Color32(178, 100, 101, byte.MaxValue));

		// Token: 0x04001A17 RID: 6679
		public static CircadianColor DPC_RED = new CircadianColor(new Color32(217, 45, 57, byte.MaxValue), false);

		// Token: 0x04001A18 RID: 6680
		public static CircadianColor SANDBOX_MODE_GRID_COLOR = new CircadianColor(new Color32(230, 184, 184, 76), new Color32(230, 184, 184, 38));

		// Token: 0x04001A19 RID: 6681
		public static CircadianColor SANDBOX_MODE_RADIAL_COLOR = new CircadianColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 210), false);

		// Token: 0x04001A1A RID: 6682
		public static CircadianColor LIGHT_BEIGE = new CircadianColor(new Color32(230, 227, 223, byte.MaxValue), true);

		// Token: 0x04001A1B RID: 6683
		public static CircadianColor CITY_BACKGROUND = new CircadianColor(new Color32(222, 221, 217, byte.MaxValue), new Color32(41, 37, 42, byte.MaxValue));

		// Token: 0x04001A1C RID: 6684
		public static CircadianColor ALTERNATE_CITY_BACKGROUND = new CircadianColor(new Color32(29, 32, 39, byte.MaxValue), new Color32(204, 197, 184, byte.MaxValue));

		// Token: 0x04001A1D RID: 6685
		public static CircadianColor ALTERNATE_CITY_WHITE = new CircadianColor(new Color32(200, 200, 200, byte.MaxValue), true);

		// Token: 0x04001A1E RID: 6686
		public static CircadianColor CLOCK_HANDS = new CircadianColor(new Color32(195, 195, 195, byte.MaxValue), new Color32(70, 50, 50, byte.MaxValue));

		// Token: 0x04001A1F RID: 6687
		public static CircadianColor ACHIEVEMENT_GREEN = new CircadianColor(new Color32(118, 186, 109, byte.MaxValue), new Color32(118, 186, 109, byte.MaxValue));

		// Token: 0x04001A20 RID: 6688
		public static CircadianColor ACHIEVEMENT_COLORBLIND_GREEN = new CircadianColor(new Color32(25, 158, 105, byte.MaxValue), new Color32(25, 158, 105, byte.MaxValue));

		// Token: 0x04001A21 RID: 6689
		public static CircadianColor ACHIEVEMENT_YELLOW = new CircadianColor(new Color32(231, 180, 22, byte.MaxValue), new Color32(231, 180, 22, byte.MaxValue));

		// Token: 0x04001A22 RID: 6690
		public static CircadianColor ACHIEVEMENT_COLORBLIND_YELLOW = new CircadianColor(new Color32(221, 209, 1, byte.MaxValue), new Color32(221, 209, 1, byte.MaxValue));

		// Token: 0x04001A23 RID: 6691
		public static CircadianColor ACHIEVEMENT_BLUE = new CircadianColor(new Color32(88, 180, 233, byte.MaxValue), false);

		// Token: 0x04001A24 RID: 6692
		public static CircadianColor COLORBLIND_ERROR_RED = new CircadianColor(new Color32(163, 35, 36, byte.MaxValue), new Color32(163, 35, 36, byte.MaxValue));

		// Token: 0x04001A25 RID: 6693
		public static CircadianColor UGC_LOCAL_RED = new CircadianColor(new Color32(212, 46, 57, byte.MaxValue), new Color32(212, 46, 57, byte.MaxValue));

		// Token: 0x04001A26 RID: 6694
		public static CircadianColor MOTORWAYS_YELLOW = new CircadianColor(new Color32(243, 193, 108, byte.MaxValue), new Color32(243, 193, 108, byte.MaxValue));

		// Token: 0x04001A27 RID: 6695
		public static CircadianColor[] PROFILE_COLORS = new CircadianColor[]
		{
			new CircadianColor(new Color32(94, 122, 163, byte.MaxValue), false),
			new CircadianColor(new Color32(77, 177, 122, byte.MaxValue), false),
			new CircadianColor(new Color32(220, 144, 91, byte.MaxValue), false),
			new CircadianColor(new Color32(97, 186, 194, byte.MaxValue), false),
			new CircadianColor(new Color32(225, 195, 100, byte.MaxValue), false),
			new CircadianColor(new Color32(218, 91, 108, byte.MaxValue), false)
		};

		// Token: 0x04001A28 RID: 6696
		public static float[] STACKED_ASSET_ALPHA = new float[] { 1f, 0.8f, 0.6f, 0.4f };

		// Token: 0x04001A29 RID: 6697
		public const float HITBOX_PADDING = 10f;

		// Token: 0x04001A2A RID: 6698
		public static int LOWEST_TOUCH_PRIORITY = 0;

		// Token: 0x04001A2B RID: 6699
		public static int LOW_TOUCH_PRIORITY = 1;

		// Token: 0x04001A2C RID: 6700
		public static int HIGH_TOUCH_PRIORITY = 1000;
	}
}
