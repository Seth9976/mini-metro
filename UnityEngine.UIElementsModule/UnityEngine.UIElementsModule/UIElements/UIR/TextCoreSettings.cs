using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003E4 RID: 996
	internal struct TextCoreSettings : IEquatable<TextCoreSettings>
	{
		// Token: 0x06001A33 RID: 6707 RVA: 0x000715B0 File Offset: 0x0006F7B0
		public override bool Equals(object obj)
		{
			return obj is TextCoreSettings && this.Equals((TextCoreSettings)obj);
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x000715DC File Offset: 0x0006F7DC
		public bool Equals(TextCoreSettings other)
		{
			return other.faceColor == this.faceColor && other.outlineColor == this.outlineColor && other.outlineWidth == this.outlineWidth && other.underlayColor == this.underlayColor && other.underlayOffset == this.underlayOffset && other.underlaySoftness == this.underlaySoftness;
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x0007165C File Offset: 0x0006F85C
		public override int GetHashCode()
		{
			int num = 75905159;
			num = num * -1521134295 + this.faceColor.GetHashCode();
			num = num * -1521134295 + this.outlineColor.GetHashCode();
			num = num * -1521134295 + this.outlineWidth.GetHashCode();
			num = num * -1521134295 + this.underlayColor.GetHashCode();
			num = num * -1521134295 + this.underlayOffset.x.GetHashCode();
			num = num * -1521134295 + this.underlayOffset.y.GetHashCode();
			return num * -1521134295 + this.underlaySoftness.GetHashCode();
		}

		// Token: 0x04000E61 RID: 3681
		public Color faceColor;

		// Token: 0x04000E62 RID: 3682
		public Color outlineColor;

		// Token: 0x04000E63 RID: 3683
		public float outlineWidth;

		// Token: 0x04000E64 RID: 3684
		public Color underlayColor;

		// Token: 0x04000E65 RID: 3685
		public Vector2 underlayOffset;

		// Token: 0x04000E66 RID: 3686
		public float underlaySoftness;
	}
}
