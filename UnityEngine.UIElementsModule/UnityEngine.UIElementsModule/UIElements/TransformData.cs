using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000296 RID: 662
	internal struct TransformData : IStyleDataGroup<TransformData>, IEquatable<TransformData>
	{
		// Token: 0x0600130E RID: 4878 RVA: 0x00054DE4 File Offset: 0x00052FE4
		public TransformData Copy()
		{
			return this;
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00054DFC File Offset: 0x00052FFC
		public void CopyFrom(ref TransformData other)
		{
			this = other;
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00054E0C File Offset: 0x0005300C
		public static bool operator ==(TransformData lhs, TransformData rhs)
		{
			return lhs.rotate == rhs.rotate && lhs.scale == rhs.scale && lhs.transformOrigin == rhs.transformOrigin && lhs.translate == rhs.translate;
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00054E6C File Offset: 0x0005306C
		public bool Equals(TransformData other)
		{
			return other == this;
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00054E8C File Offset: 0x0005308C
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is TransformData && this.Equals((TransformData)obj);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00054EC4 File Offset: 0x000530C4
		public override int GetHashCode()
		{
			int num = this.rotate.GetHashCode();
			num = (num * 397) ^ this.scale.GetHashCode();
			num = (num * 397) ^ this.transformOrigin.GetHashCode();
			return (num * 397) ^ this.translate.GetHashCode();
		}

		// Token: 0x0400096A RID: 2410
		public Rotate rotate;

		// Token: 0x0400096B RID: 2411
		public Scale scale;

		// Token: 0x0400096C RID: 2412
		public TransformOrigin transformOrigin;

		// Token: 0x0400096D RID: 2413
		public Translate translate;
	}
}
