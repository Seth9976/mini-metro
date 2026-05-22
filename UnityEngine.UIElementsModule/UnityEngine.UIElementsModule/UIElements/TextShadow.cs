using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000310 RID: 784
	public struct TextShadow : IEquatable<TextShadow>
	{
		// Token: 0x06001671 RID: 5745 RVA: 0x00060440 File Offset: 0x0005E640
		public override bool Equals(object obj)
		{
			return obj is TextShadow && this.Equals((TextShadow)obj);
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x0006046C File Offset: 0x0005E66C
		public bool Equals(TextShadow other)
		{
			return other.offset == this.offset && other.blurRadius == this.blurRadius && other.color == this.color;
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x000604B4 File Offset: 0x0005E6B4
		public override int GetHashCode()
		{
			int num = 1500536833;
			num = num * -1521134295 + this.offset.GetHashCode();
			num = num * -1521134295 + this.blurRadius.GetHashCode();
			return num * -1521134295 + this.color.GetHashCode();
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x00060518 File Offset: 0x0005E718
		public static bool operator ==(TextShadow style1, TextShadow style2)
		{
			return style1.Equals(style2);
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x00060534 File Offset: 0x0005E734
		public static bool operator !=(TextShadow style1, TextShadow style2)
		{
			return !(style1 == style2);
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x00060550 File Offset: 0x0005E750
		public override string ToString()
		{
			return string.Format("offset={0}, blurRadius={1}, color={2}", this.offset, this.blurRadius, this.color);
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x00060590 File Offset: 0x0005E790
		internal static TextShadow LerpUnclamped(TextShadow a, TextShadow b, float t)
		{
			return new TextShadow
			{
				offset = Vector2.LerpUnclamped(a.offset, b.offset, t),
				blurRadius = Mathf.LerpUnclamped(a.blurRadius, b.blurRadius, t),
				color = Color.LerpUnclamped(a.color, b.color, t)
			};
		}

		// Token: 0x04000B18 RID: 2840
		public Vector2 offset;

		// Token: 0x04000B19 RID: 2841
		public float blurRadius;

		// Token: 0x04000B1A RID: 2842
		public Color color;
	}
}
