using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200001B RID: 27
	[ExcludeFromPreset]
	[ExcludeFromObjectFactory]
	[Serializable]
	public class TextColorGradient : ScriptableObject
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00007CF4 File Offset: 0x00005EF4
		public TextColorGradient()
		{
			this.colorMode = ColorGradientMode.FourCornersGradient;
			this.topLeft = TextColorGradient.k_DefaultColor;
			this.topRight = TextColorGradient.k_DefaultColor;
			this.bottomLeft = TextColorGradient.k_DefaultColor;
			this.bottomRight = TextColorGradient.k_DefaultColor;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00007D43 File Offset: 0x00005F43
		public TextColorGradient(Color color)
		{
			this.colorMode = ColorGradientMode.FourCornersGradient;
			this.topLeft = color;
			this.topRight = color;
			this.bottomLeft = color;
			this.bottomRight = color;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00007D77 File Offset: 0x00005F77
		public TextColorGradient(Color color0, Color color1, Color color2, Color color3)
		{
			this.colorMode = ColorGradientMode.FourCornersGradient;
			this.topLeft = color0;
			this.topRight = color1;
			this.bottomLeft = color2;
			this.bottomRight = color3;
		}

		// Token: 0x040000CA RID: 202
		public ColorGradientMode colorMode = ColorGradientMode.FourCornersGradient;

		// Token: 0x040000CB RID: 203
		public Color topLeft;

		// Token: 0x040000CC RID: 204
		public Color topRight;

		// Token: 0x040000CD RID: 205
		public Color bottomLeft;

		// Token: 0x040000CE RID: 206
		public Color bottomRight;

		// Token: 0x040000CF RID: 207
		private const ColorGradientMode k_DefaultColorMode = ColorGradientMode.FourCornersGradient;

		// Token: 0x040000D0 RID: 208
		private static readonly Color k_DefaultColor = Color.white;
	}
}
