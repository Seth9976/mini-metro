using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000298 RID: 664
	internal struct VisualData : IStyleDataGroup<VisualData>, IEquatable<VisualData>
	{
		// Token: 0x0600131A RID: 4890 RVA: 0x00055184 File Offset: 0x00053384
		public VisualData Copy()
		{
			return this;
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0005519C File Offset: 0x0005339C
		public void CopyFrom(ref VisualData other)
		{
			this = other;
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x000551AC File Offset: 0x000533AC
		public static bool operator ==(VisualData lhs, VisualData rhs)
		{
			return lhs.backgroundColor == rhs.backgroundColor && lhs.backgroundImage == rhs.backgroundImage && lhs.backgroundPositionX == rhs.backgroundPositionX && lhs.backgroundPositionY == rhs.backgroundPositionY && lhs.backgroundRepeat == rhs.backgroundRepeat && lhs.backgroundSize == rhs.backgroundSize && lhs.borderBottomColor == rhs.borderBottomColor && lhs.borderBottomLeftRadius == rhs.borderBottomLeftRadius && lhs.borderBottomRightRadius == rhs.borderBottomRightRadius && lhs.borderLeftColor == rhs.borderLeftColor && lhs.borderRightColor == rhs.borderRightColor && lhs.borderTopColor == rhs.borderTopColor && lhs.borderTopLeftRadius == rhs.borderTopLeftRadius && lhs.borderTopRightRadius == rhs.borderTopRightRadius && lhs.opacity == rhs.opacity && lhs.overflow == rhs.overflow;
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00055300 File Offset: 0x00053500
		public bool Equals(VisualData other)
		{
			return other == this;
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x00055320 File Offset: 0x00053520
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is VisualData && this.Equals((VisualData)obj);
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x00055358 File Offset: 0x00053558
		public override int GetHashCode()
		{
			int num = this.backgroundColor.GetHashCode();
			num = (num * 397) ^ this.backgroundImage.GetHashCode();
			num = (num * 397) ^ this.backgroundPositionX.GetHashCode();
			num = (num * 397) ^ this.backgroundPositionY.GetHashCode();
			num = (num * 397) ^ this.backgroundRepeat.GetHashCode();
			num = (num * 397) ^ this.backgroundSize.GetHashCode();
			num = (num * 397) ^ this.borderBottomColor.GetHashCode();
			num = (num * 397) ^ this.borderBottomLeftRadius.GetHashCode();
			num = (num * 397) ^ this.borderBottomRightRadius.GetHashCode();
			num = (num * 397) ^ this.borderLeftColor.GetHashCode();
			num = (num * 397) ^ this.borderRightColor.GetHashCode();
			num = (num * 397) ^ this.borderTopColor.GetHashCode();
			num = (num * 397) ^ this.borderTopLeftRadius.GetHashCode();
			num = (num * 397) ^ this.borderTopRightRadius.GetHashCode();
			num = (num * 397) ^ this.opacity.GetHashCode();
			return (num * 397) ^ (int)this.overflow;
		}

		// Token: 0x04000972 RID: 2418
		public Color backgroundColor;

		// Token: 0x04000973 RID: 2419
		public Background backgroundImage;

		// Token: 0x04000974 RID: 2420
		public BackgroundPosition backgroundPositionX;

		// Token: 0x04000975 RID: 2421
		public BackgroundPosition backgroundPositionY;

		// Token: 0x04000976 RID: 2422
		public BackgroundRepeat backgroundRepeat;

		// Token: 0x04000977 RID: 2423
		public BackgroundSize backgroundSize;

		// Token: 0x04000978 RID: 2424
		public Color borderBottomColor;

		// Token: 0x04000979 RID: 2425
		public Length borderBottomLeftRadius;

		// Token: 0x0400097A RID: 2426
		public Length borderBottomRightRadius;

		// Token: 0x0400097B RID: 2427
		public Color borderLeftColor;

		// Token: 0x0400097C RID: 2428
		public Color borderRightColor;

		// Token: 0x0400097D RID: 2429
		public Color borderTopColor;

		// Token: 0x0400097E RID: 2430
		public Length borderTopLeftRadius;

		// Token: 0x0400097F RID: 2431
		public Length borderTopRightRadius;

		// Token: 0x04000980 RID: 2432
		public float opacity;

		// Token: 0x04000981 RID: 2433
		public OverflowInternal overflow;
	}
}
