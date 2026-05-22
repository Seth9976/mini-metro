using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000295 RID: 661
	internal struct RareData : IStyleDataGroup<RareData>, IEquatable<RareData>
	{
		// Token: 0x06001308 RID: 4872 RVA: 0x00054BF4 File Offset: 0x00052DF4
		public RareData Copy()
		{
			return this;
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00054C0C File Offset: 0x00052E0C
		public void CopyFrom(ref RareData other)
		{
			this = other;
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00054C1C File Offset: 0x00052E1C
		public static bool operator ==(RareData lhs, RareData rhs)
		{
			return lhs.cursor == rhs.cursor && lhs.textOverflow == rhs.textOverflow && lhs.unityBackgroundImageTintColor == rhs.unityBackgroundImageTintColor && lhs.unityOverflowClipBox == rhs.unityOverflowClipBox && lhs.unitySliceBottom == rhs.unitySliceBottom && lhs.unitySliceLeft == rhs.unitySliceLeft && lhs.unitySliceRight == rhs.unitySliceRight && lhs.unitySliceScale == rhs.unitySliceScale && lhs.unitySliceTop == rhs.unitySliceTop && lhs.unityTextOverflowPosition == rhs.unityTextOverflowPosition;
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x00054CCC File Offset: 0x00052ECC
		public bool Equals(RareData other)
		{
			return other == this;
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00054CEC File Offset: 0x00052EEC
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is RareData && this.Equals((RareData)obj);
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00054D24 File Offset: 0x00052F24
		public override int GetHashCode()
		{
			int num = this.cursor.GetHashCode();
			num = (num * 397) ^ (int)this.textOverflow;
			num = (num * 397) ^ this.unityBackgroundImageTintColor.GetHashCode();
			num = (num * 397) ^ (int)this.unityOverflowClipBox;
			num = (num * 397) ^ this.unitySliceBottom;
			num = (num * 397) ^ this.unitySliceLeft;
			num = (num * 397) ^ this.unitySliceRight;
			num = (num * 397) ^ this.unitySliceScale.GetHashCode();
			num = (num * 397) ^ this.unitySliceTop;
			return (num * 397) ^ (int)this.unityTextOverflowPosition;
		}

		// Token: 0x04000960 RID: 2400
		public Cursor cursor;

		// Token: 0x04000961 RID: 2401
		public TextOverflow textOverflow;

		// Token: 0x04000962 RID: 2402
		public Color unityBackgroundImageTintColor;

		// Token: 0x04000963 RID: 2403
		public OverflowClipBox unityOverflowClipBox;

		// Token: 0x04000964 RID: 2404
		public int unitySliceBottom;

		// Token: 0x04000965 RID: 2405
		public int unitySliceLeft;

		// Token: 0x04000966 RID: 2406
		public int unitySliceRight;

		// Token: 0x04000967 RID: 2407
		public float unitySliceScale;

		// Token: 0x04000968 RID: 2408
		public int unitySliceTop;

		// Token: 0x04000969 RID: 2409
		public TextOverflowPosition unityTextOverflowPosition;
	}
}
