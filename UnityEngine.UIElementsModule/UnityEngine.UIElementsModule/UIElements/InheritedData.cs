using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000293 RID: 659
	internal struct InheritedData : IStyleDataGroup<InheritedData>, IEquatable<InheritedData>
	{
		// Token: 0x060012FC RID: 4860 RVA: 0x00054310 File Offset: 0x00052510
		public InheritedData Copy()
		{
			return this;
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x00054328 File Offset: 0x00052528
		public void CopyFrom(ref InheritedData other)
		{
			this = other;
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00054338 File Offset: 0x00052538
		public static bool operator ==(InheritedData lhs, InheritedData rhs)
		{
			return lhs.color == rhs.color && lhs.fontSize == rhs.fontSize && lhs.letterSpacing == rhs.letterSpacing && lhs.textShadow == rhs.textShadow && lhs.unityFont == rhs.unityFont && lhs.unityFontDefinition == rhs.unityFontDefinition && lhs.unityFontStyleAndWeight == rhs.unityFontStyleAndWeight && lhs.unityParagraphSpacing == rhs.unityParagraphSpacing && lhs.unityTextAlign == rhs.unityTextAlign && lhs.unityTextOutlineColor == rhs.unityTextOutlineColor && lhs.unityTextOutlineWidth == rhs.unityTextOutlineWidth && lhs.visibility == rhs.visibility && lhs.whiteSpace == rhs.whiteSpace && lhs.wordSpacing == rhs.wordSpacing;
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0005444C File Offset: 0x0005264C
		public bool Equals(InheritedData other)
		{
			return other == this;
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0005446C File Offset: 0x0005266C
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is InheritedData && this.Equals((InheritedData)obj);
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x000544A4 File Offset: 0x000526A4
		public override int GetHashCode()
		{
			int num = this.color.GetHashCode();
			num = (num * 397) ^ this.fontSize.GetHashCode();
			num = (num * 397) ^ this.letterSpacing.GetHashCode();
			num = (num * 397) ^ this.textShadow.GetHashCode();
			num = (num * 397) ^ ((this.unityFont == null) ? 0 : this.unityFont.GetHashCode());
			num = (num * 397) ^ this.unityFontDefinition.GetHashCode();
			num = (num * 397) ^ (int)this.unityFontStyleAndWeight;
			num = (num * 397) ^ this.unityParagraphSpacing.GetHashCode();
			num = (num * 397) ^ (int)this.unityTextAlign;
			num = (num * 397) ^ this.unityTextOutlineColor.GetHashCode();
			num = (num * 397) ^ this.unityTextOutlineWidth.GetHashCode();
			num = (num * 397) ^ (int)this.visibility;
			num = (num * 397) ^ (int)this.whiteSpace;
			return (num * 397) ^ this.wordSpacing.GetHashCode();
		}

		// Token: 0x04000931 RID: 2353
		public Color color;

		// Token: 0x04000932 RID: 2354
		public Length fontSize;

		// Token: 0x04000933 RID: 2355
		public Length letterSpacing;

		// Token: 0x04000934 RID: 2356
		public TextShadow textShadow;

		// Token: 0x04000935 RID: 2357
		public Font unityFont;

		// Token: 0x04000936 RID: 2358
		public FontDefinition unityFontDefinition;

		// Token: 0x04000937 RID: 2359
		public FontStyle unityFontStyleAndWeight;

		// Token: 0x04000938 RID: 2360
		public Length unityParagraphSpacing;

		// Token: 0x04000939 RID: 2361
		public TextAnchor unityTextAlign;

		// Token: 0x0400093A RID: 2362
		public Color unityTextOutlineColor;

		// Token: 0x0400093B RID: 2363
		public float unityTextOutlineWidth;

		// Token: 0x0400093C RID: 2364
		public Visibility visibility;

		// Token: 0x0400093D RID: 2365
		public WhiteSpace whiteSpace;

		// Token: 0x0400093E RID: 2366
		public Length wordSpacing;
	}
}
