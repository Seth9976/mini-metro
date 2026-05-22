using System;

namespace UnityEngine.UI
{
	// Token: 0x0200003A RID: 58
	[ExecuteAlways]
	public abstract class HorizontalOrVerticalLayoutGroup : LayoutGroup
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000CF8B File Offset: 0x0000B18B
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000CF93 File Offset: 0x0000B193
		public float spacing
		{
			get
			{
				return this.m_Spacing;
			}
			set
			{
				base.SetProperty<float>(ref this.m_Spacing, value);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000CFA2 File Offset: 0x0000B1A2
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000CFAA File Offset: 0x0000B1AA
		public bool childForceExpandWidth
		{
			get
			{
				return this.m_ChildForceExpandWidth;
			}
			set
			{
				base.SetProperty<bool>(ref this.m_ChildForceExpandWidth, value);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000CFB9 File Offset: 0x0000B1B9
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000CFC1 File Offset: 0x0000B1C1
		public bool childForceExpandHeight
		{
			get
			{
				return this.m_ChildForceExpandHeight;
			}
			set
			{
				base.SetProperty<bool>(ref this.m_ChildForceExpandHeight, value);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000CFD0 File Offset: 0x0000B1D0
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
		public bool childControlWidth
		{
			get
			{
				return this.m_ChildControlWidth;
			}
			set
			{
				base.SetProperty<bool>(ref this.m_ChildControlWidth, value);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000CFE7 File Offset: 0x0000B1E7
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000CFEF File Offset: 0x0000B1EF
		public bool childControlHeight
		{
			get
			{
				return this.m_ChildControlHeight;
			}
			set
			{
				base.SetProperty<bool>(ref this.m_ChildControlHeight, value);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000CFFE File Offset: 0x0000B1FE
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000D006 File Offset: 0x0000B206
		public bool childScaleWidth
		{
			get
			{
				return this.m_ChildScaleWidth;
			}
			set
			{
				base.SetProperty<bool>(ref this.m_ChildScaleWidth, value);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000D015 File Offset: 0x0000B215
		// (set) Token: 0x06000279 RID: 633 RVA: 0x0000D01D File Offset: 0x0000B21D
		public bool childScaleHeight
		{
			get
			{
				return this.m_ChildScaleHeight;
			}
			set
			{
				base.SetProperty<bool>(ref this.m_ChildScaleHeight, value);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000D02C File Offset: 0x0000B22C
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000D034 File Offset: 0x0000B234
		public bool reverseArrangement
		{
			get
			{
				return this.m_ReverseArrangement;
			}
			set
			{
				base.SetProperty<bool>(ref this.m_ReverseArrangement, value);
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000D044 File Offset: 0x0000B244
		protected void CalcAlongAxis(int axis, bool isVertical)
		{
			float num = (float)((axis == 0) ? base.padding.horizontal : base.padding.vertical);
			bool flag = ((axis == 0) ? this.m_ChildControlWidth : this.m_ChildControlHeight);
			bool flag2 = ((axis == 0) ? this.m_ChildScaleWidth : this.m_ChildScaleHeight);
			bool flag3 = ((axis == 0) ? this.m_ChildForceExpandWidth : this.m_ChildForceExpandHeight);
			float num2 = num;
			float num3 = num;
			float num4 = 0f;
			bool flag4 = isVertical ^ (axis == 1);
			int count = base.rectChildren.Count;
			for (int i = 0; i < count; i++)
			{
				RectTransform rectTransform = base.rectChildren[i];
				float num5;
				float num6;
				float num7;
				this.GetChildSizes(rectTransform, axis, flag, flag3, out num5, out num6, out num7);
				if (flag2)
				{
					float num8 = rectTransform.localScale[axis];
					num5 *= num8;
					num6 *= num8;
					num7 *= num8;
				}
				if (flag4)
				{
					num2 = Mathf.Max(num5 + num, num2);
					num3 = Mathf.Max(num6 + num, num3);
					num4 = Mathf.Max(num7, num4);
				}
				else
				{
					num2 += num5 + this.spacing;
					num3 += num6 + this.spacing;
					num4 += num7;
				}
			}
			if (!flag4 && base.rectChildren.Count > 0)
			{
				num2 -= this.spacing;
				num3 -= this.spacing;
			}
			num3 = Mathf.Max(num2, num3);
			base.SetLayoutInputForAxis(num2, num3, num4, axis);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000D1B8 File Offset: 0x0000B3B8
		protected void SetChildrenAlongAxis(int axis, bool isVertical)
		{
			float num = base.rectTransform.rect.size[axis];
			bool flag = ((axis == 0) ? this.m_ChildControlWidth : this.m_ChildControlHeight);
			bool flag2 = ((axis == 0) ? this.m_ChildScaleWidth : this.m_ChildScaleHeight);
			bool flag3 = ((axis == 0) ? this.m_ChildForceExpandWidth : this.m_ChildForceExpandHeight);
			float alignmentOnAxis = base.GetAlignmentOnAxis(axis);
			bool flag4 = isVertical ^ (axis == 1);
			int num2 = (this.m_ReverseArrangement ? (base.rectChildren.Count - 1) : 0);
			int num3 = (this.m_ReverseArrangement ? 0 : base.rectChildren.Count);
			int num4 = (this.m_ReverseArrangement ? (-1) : 1);
			if (flag4)
			{
				float num5 = num - (float)((axis == 0) ? base.padding.horizontal : base.padding.vertical);
				int num6 = num2;
				while (this.m_ReverseArrangement ? (num6 >= num3) : (num6 < num3))
				{
					RectTransform rectTransform = base.rectChildren[num6];
					float num7;
					float num8;
					float num9;
					this.GetChildSizes(rectTransform, axis, flag, flag3, out num7, out num8, out num9);
					float num10 = (flag2 ? rectTransform.localScale[axis] : 1f);
					float num11 = Mathf.Clamp(num5, num7, (num9 > 0f) ? num : num8);
					float startOffset = base.GetStartOffset(axis, num11 * num10);
					if (flag)
					{
						base.SetChildAlongAxisWithScale(rectTransform, axis, startOffset, num11, num10);
					}
					else
					{
						float num12 = (num11 - rectTransform.sizeDelta[axis]) * alignmentOnAxis;
						base.SetChildAlongAxisWithScale(rectTransform, axis, startOffset + num12, num10);
					}
					num6 += num4;
				}
				return;
			}
			float num13 = (float)((axis == 0) ? base.padding.left : base.padding.top);
			float num14 = 0f;
			float num15 = num - base.GetTotalPreferredSize(axis);
			if (num15 > 0f)
			{
				if (base.GetTotalFlexibleSize(axis) == 0f)
				{
					num13 = base.GetStartOffset(axis, base.GetTotalPreferredSize(axis) - (float)((axis == 0) ? base.padding.horizontal : base.padding.vertical));
				}
				else if (base.GetTotalFlexibleSize(axis) > 0f)
				{
					num14 = num15 / base.GetTotalFlexibleSize(axis);
				}
			}
			float num16 = 0f;
			if (base.GetTotalMinSize(axis) != base.GetTotalPreferredSize(axis))
			{
				num16 = Mathf.Clamp01((num - base.GetTotalMinSize(axis)) / (base.GetTotalPreferredSize(axis) - base.GetTotalMinSize(axis)));
			}
			int num17 = num2;
			while (this.m_ReverseArrangement ? (num17 >= num3) : (num17 < num3))
			{
				RectTransform rectTransform2 = base.rectChildren[num17];
				float num18;
				float num19;
				float num20;
				this.GetChildSizes(rectTransform2, axis, flag, flag3, out num18, out num19, out num20);
				float num21 = (flag2 ? rectTransform2.localScale[axis] : 1f);
				float num22 = Mathf.Lerp(num18, num19, num16);
				num22 += num20 * num14;
				if (flag)
				{
					base.SetChildAlongAxisWithScale(rectTransform2, axis, num13, num22, num21);
				}
				else
				{
					float num23 = (num22 - rectTransform2.sizeDelta[axis]) * alignmentOnAxis;
					base.SetChildAlongAxisWithScale(rectTransform2, axis, num13 + num23, num21);
				}
				num13 += num22 * num21 + this.spacing;
				num17 += num4;
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000D4F8 File Offset: 0x0000B6F8
		private void GetChildSizes(RectTransform child, int axis, bool controlSize, bool childForceExpand, out float min, out float preferred, out float flexible)
		{
			if (!controlSize)
			{
				min = child.sizeDelta[axis];
				preferred = min;
				flexible = 0f;
			}
			else
			{
				min = LayoutUtility.GetMinSize(child, axis);
				preferred = LayoutUtility.GetPreferredSize(child, axis);
				flexible = LayoutUtility.GetFlexibleSize(child, axis);
			}
			if (childForceExpand)
			{
				flexible = Mathf.Max(flexible, 1f);
			}
		}

		// Token: 0x0400013C RID: 316
		[SerializeField]
		protected float m_Spacing;

		// Token: 0x0400013D RID: 317
		[SerializeField]
		protected bool m_ChildForceExpandWidth = true;

		// Token: 0x0400013E RID: 318
		[SerializeField]
		protected bool m_ChildForceExpandHeight = true;

		// Token: 0x0400013F RID: 319
		[SerializeField]
		protected bool m_ChildControlWidth = true;

		// Token: 0x04000140 RID: 320
		[SerializeField]
		protected bool m_ChildControlHeight = true;

		// Token: 0x04000141 RID: 321
		[SerializeField]
		protected bool m_ChildScaleWidth;

		// Token: 0x04000142 RID: 322
		[SerializeField]
		protected bool m_ChildScaleHeight;

		// Token: 0x04000143 RID: 323
		[SerializeField]
		protected bool m_ReverseArrangement;
	}
}
