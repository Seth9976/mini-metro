using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000294 RID: 660
	internal struct LayoutData : IStyleDataGroup<LayoutData>, IEquatable<LayoutData>
	{
		// Token: 0x06001302 RID: 4866 RVA: 0x000545F8 File Offset: 0x000527F8
		public LayoutData Copy()
		{
			return this;
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00054610 File Offset: 0x00052810
		public void CopyFrom(ref LayoutData other)
		{
			this = other;
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00054620 File Offset: 0x00052820
		public static bool operator ==(LayoutData lhs, LayoutData rhs)
		{
			return lhs.alignContent == rhs.alignContent && lhs.alignItems == rhs.alignItems && lhs.alignSelf == rhs.alignSelf && lhs.borderBottomWidth == rhs.borderBottomWidth && lhs.borderLeftWidth == rhs.borderLeftWidth && lhs.borderRightWidth == rhs.borderRightWidth && lhs.borderTopWidth == rhs.borderTopWidth && lhs.bottom == rhs.bottom && lhs.display == rhs.display && lhs.flexBasis == rhs.flexBasis && lhs.flexDirection == rhs.flexDirection && lhs.flexGrow == rhs.flexGrow && lhs.flexShrink == rhs.flexShrink && lhs.flexWrap == rhs.flexWrap && lhs.height == rhs.height && lhs.justifyContent == rhs.justifyContent && lhs.left == rhs.left && lhs.marginBottom == rhs.marginBottom && lhs.marginLeft == rhs.marginLeft && lhs.marginRight == rhs.marginRight && lhs.marginTop == rhs.marginTop && lhs.maxHeight == rhs.maxHeight && lhs.maxWidth == rhs.maxWidth && lhs.minHeight == rhs.minHeight && lhs.minWidth == rhs.minWidth && lhs.paddingBottom == rhs.paddingBottom && lhs.paddingLeft == rhs.paddingLeft && lhs.paddingRight == rhs.paddingRight && lhs.paddingTop == rhs.paddingTop && lhs.position == rhs.position && lhs.right == rhs.right && lhs.top == rhs.top && lhs.width == rhs.width;
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x000548B0 File Offset: 0x00052AB0
		public bool Equals(LayoutData other)
		{
			return other == this;
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x000548D0 File Offset: 0x00052AD0
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is LayoutData && this.Equals((LayoutData)obj);
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00054908 File Offset: 0x00052B08
		public override int GetHashCode()
		{
			int num = (int)this.alignContent;
			num = (num * 397) ^ (int)this.alignItems;
			num = (num * 397) ^ (int)this.alignSelf;
			num = (num * 397) ^ this.borderBottomWidth.GetHashCode();
			num = (num * 397) ^ this.borderLeftWidth.GetHashCode();
			num = (num * 397) ^ this.borderRightWidth.GetHashCode();
			num = (num * 397) ^ this.borderTopWidth.GetHashCode();
			num = (num * 397) ^ this.bottom.GetHashCode();
			num = (num * 397) ^ (int)this.display;
			num = (num * 397) ^ this.flexBasis.GetHashCode();
			num = (num * 397) ^ (int)this.flexDirection;
			num = (num * 397) ^ this.flexGrow.GetHashCode();
			num = (num * 397) ^ this.flexShrink.GetHashCode();
			num = (num * 397) ^ (int)this.flexWrap;
			num = (num * 397) ^ this.height.GetHashCode();
			num = (num * 397) ^ (int)this.justifyContent;
			num = (num * 397) ^ this.left.GetHashCode();
			num = (num * 397) ^ this.marginBottom.GetHashCode();
			num = (num * 397) ^ this.marginLeft.GetHashCode();
			num = (num * 397) ^ this.marginRight.GetHashCode();
			num = (num * 397) ^ this.marginTop.GetHashCode();
			num = (num * 397) ^ this.maxHeight.GetHashCode();
			num = (num * 397) ^ this.maxWidth.GetHashCode();
			num = (num * 397) ^ this.minHeight.GetHashCode();
			num = (num * 397) ^ this.minWidth.GetHashCode();
			num = (num * 397) ^ this.paddingBottom.GetHashCode();
			num = (num * 397) ^ this.paddingLeft.GetHashCode();
			num = (num * 397) ^ this.paddingRight.GetHashCode();
			num = (num * 397) ^ this.paddingTop.GetHashCode();
			num = (num * 397) ^ (int)this.position;
			num = (num * 397) ^ this.right.GetHashCode();
			num = (num * 397) ^ this.top.GetHashCode();
			return (num * 397) ^ this.width.GetHashCode();
		}

		// Token: 0x0400093F RID: 2367
		public Align alignContent;

		// Token: 0x04000940 RID: 2368
		public Align alignItems;

		// Token: 0x04000941 RID: 2369
		public Align alignSelf;

		// Token: 0x04000942 RID: 2370
		public float borderBottomWidth;

		// Token: 0x04000943 RID: 2371
		public float borderLeftWidth;

		// Token: 0x04000944 RID: 2372
		public float borderRightWidth;

		// Token: 0x04000945 RID: 2373
		public float borderTopWidth;

		// Token: 0x04000946 RID: 2374
		public Length bottom;

		// Token: 0x04000947 RID: 2375
		public DisplayStyle display;

		// Token: 0x04000948 RID: 2376
		public Length flexBasis;

		// Token: 0x04000949 RID: 2377
		public FlexDirection flexDirection;

		// Token: 0x0400094A RID: 2378
		public float flexGrow;

		// Token: 0x0400094B RID: 2379
		public float flexShrink;

		// Token: 0x0400094C RID: 2380
		public Wrap flexWrap;

		// Token: 0x0400094D RID: 2381
		public Length height;

		// Token: 0x0400094E RID: 2382
		public Justify justifyContent;

		// Token: 0x0400094F RID: 2383
		public Length left;

		// Token: 0x04000950 RID: 2384
		public Length marginBottom;

		// Token: 0x04000951 RID: 2385
		public Length marginLeft;

		// Token: 0x04000952 RID: 2386
		public Length marginRight;

		// Token: 0x04000953 RID: 2387
		public Length marginTop;

		// Token: 0x04000954 RID: 2388
		public Length maxHeight;

		// Token: 0x04000955 RID: 2389
		public Length maxWidth;

		// Token: 0x04000956 RID: 2390
		public Length minHeight;

		// Token: 0x04000957 RID: 2391
		public Length minWidth;

		// Token: 0x04000958 RID: 2392
		public Length paddingBottom;

		// Token: 0x04000959 RID: 2393
		public Length paddingLeft;

		// Token: 0x0400095A RID: 2394
		public Length paddingRight;

		// Token: 0x0400095B RID: 2395
		public Length paddingTop;

		// Token: 0x0400095C RID: 2396
		public Position position;

		// Token: 0x0400095D RID: 2397
		public Length right;

		// Token: 0x0400095E RID: 2398
		public Length top;

		// Token: 0x0400095F RID: 2399
		public Length width;
	}
}
