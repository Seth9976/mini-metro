using System;

namespace UnityEngine.UI
{
	// Token: 0x02000035 RID: 53
	[AddComponentMenu("Layout/Grid Layout Group", 152)]
	public class GridLayoutGroup : LayoutGroup
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000C82F File Offset: 0x0000AA2F
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000C837 File Offset: 0x0000AA37
		public GridLayoutGroup.Corner startCorner
		{
			get
			{
				return this.m_StartCorner;
			}
			set
			{
				base.SetProperty<GridLayoutGroup.Corner>(ref this.m_StartCorner, value);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000C846 File Offset: 0x0000AA46
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000C84E File Offset: 0x0000AA4E
		public GridLayoutGroup.Axis startAxis
		{
			get
			{
				return this.m_StartAxis;
			}
			set
			{
				base.SetProperty<GridLayoutGroup.Axis>(ref this.m_StartAxis, value);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000C85D File Offset: 0x0000AA5D
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000C865 File Offset: 0x0000AA65
		public Vector2 cellSize
		{
			get
			{
				return this.m_CellSize;
			}
			set
			{
				base.SetProperty<Vector2>(ref this.m_CellSize, value);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000C874 File Offset: 0x0000AA74
		// (set) Token: 0x0600025C RID: 604 RVA: 0x0000C87C File Offset: 0x0000AA7C
		public Vector2 spacing
		{
			get
			{
				return this.m_Spacing;
			}
			set
			{
				base.SetProperty<Vector2>(ref this.m_Spacing, value);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000C88B File Offset: 0x0000AA8B
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000C893 File Offset: 0x0000AA93
		public GridLayoutGroup.Constraint constraint
		{
			get
			{
				return this.m_Constraint;
			}
			set
			{
				base.SetProperty<GridLayoutGroup.Constraint>(ref this.m_Constraint, value);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000C8A2 File Offset: 0x0000AAA2
		// (set) Token: 0x06000260 RID: 608 RVA: 0x0000C8AA File Offset: 0x0000AAAA
		public int constraintCount
		{
			get
			{
				return this.m_ConstraintCount;
			}
			set
			{
				base.SetProperty<int>(ref this.m_ConstraintCount, Mathf.Max(1, value));
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000C8BF File Offset: 0x0000AABF
		protected GridLayoutGroup()
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000C8F0 File Offset: 0x0000AAF0
		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			int num2;
			int num;
			if (this.m_Constraint == GridLayoutGroup.Constraint.FixedColumnCount)
			{
				num = (num2 = this.m_ConstraintCount);
			}
			else if (this.m_Constraint == GridLayoutGroup.Constraint.FixedRowCount)
			{
				num = (num2 = Mathf.CeilToInt((float)base.rectChildren.Count / (float)this.m_ConstraintCount - 0.001f));
			}
			else
			{
				num2 = 1;
				num = Mathf.CeilToInt(Mathf.Sqrt((float)base.rectChildren.Count));
			}
			base.SetLayoutInputForAxis((float)base.padding.horizontal + (this.cellSize.x + this.spacing.x) * (float)num2 - this.spacing.x, (float)base.padding.horizontal + (this.cellSize.x + this.spacing.x) * (float)num - this.spacing.x, -1f, 0);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000C9D4 File Offset: 0x0000ABD4
		public override void CalculateLayoutInputVertical()
		{
			int num;
			if (this.m_Constraint == GridLayoutGroup.Constraint.FixedColumnCount)
			{
				num = Mathf.CeilToInt((float)base.rectChildren.Count / (float)this.m_ConstraintCount - 0.001f);
			}
			else if (this.m_Constraint == GridLayoutGroup.Constraint.FixedRowCount)
			{
				num = this.m_ConstraintCount;
			}
			else
			{
				float width = base.rectTransform.rect.width;
				int num2 = Mathf.Max(1, Mathf.FloorToInt((width - (float)base.padding.horizontal + this.spacing.x + 0.001f) / (this.cellSize.x + this.spacing.x)));
				num = Mathf.CeilToInt((float)base.rectChildren.Count / (float)num2);
			}
			float num3 = (float)base.padding.vertical + (this.cellSize.y + this.spacing.y) * (float)num - this.spacing.y;
			base.SetLayoutInputForAxis(num3, num3, -1f, 1);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000CAD3 File Offset: 0x0000ACD3
		public override void SetLayoutHorizontal()
		{
			this.SetCellsAlongAxis(0);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000CADC File Offset: 0x0000ACDC
		public override void SetLayoutVertical()
		{
			this.SetCellsAlongAxis(1);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000CAE8 File Offset: 0x0000ACE8
		private void SetCellsAlongAxis(int axis)
		{
			int count = base.rectChildren.Count;
			if (axis == 0)
			{
				for (int i = 0; i < count; i++)
				{
					RectTransform rectTransform = base.rectChildren[i];
					this.m_Tracker.Add(this, rectTransform, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.SizeDeltaX | DrivenTransformProperties.SizeDeltaY);
					rectTransform.anchorMin = Vector2.up;
					rectTransform.anchorMax = Vector2.up;
					rectTransform.sizeDelta = this.cellSize;
				}
				return;
			}
			float x = base.rectTransform.rect.size.x;
			float y = base.rectTransform.rect.size.y;
			int num = 1;
			int num2 = 1;
			if (this.m_Constraint == GridLayoutGroup.Constraint.FixedColumnCount)
			{
				num = this.m_ConstraintCount;
				if (count > num)
				{
					num2 = count / num + ((count % num > 0) ? 1 : 0);
				}
			}
			else if (this.m_Constraint == GridLayoutGroup.Constraint.FixedRowCount)
			{
				num2 = this.m_ConstraintCount;
				if (count > num2)
				{
					num = count / num2 + ((count % num2 > 0) ? 1 : 0);
				}
			}
			else
			{
				if (this.cellSize.x + this.spacing.x <= 0f)
				{
					num = int.MaxValue;
				}
				else
				{
					num = Mathf.Max(1, Mathf.FloorToInt((x - (float)base.padding.horizontal + this.spacing.x + 0.001f) / (this.cellSize.x + this.spacing.x)));
				}
				if (this.cellSize.y + this.spacing.y <= 0f)
				{
					num2 = int.MaxValue;
				}
				else
				{
					num2 = Mathf.Max(1, Mathf.FloorToInt((y - (float)base.padding.vertical + this.spacing.y + 0.001f) / (this.cellSize.y + this.spacing.y)));
				}
			}
			int num3 = (int)(this.startCorner % GridLayoutGroup.Corner.LowerLeft);
			int num4 = (int)(this.startCorner / GridLayoutGroup.Corner.LowerLeft);
			int num5;
			int num6;
			int num7;
			if (this.startAxis == GridLayoutGroup.Axis.Horizontal)
			{
				num5 = num;
				num6 = Mathf.Clamp(num, 1, count);
				if (this.m_Constraint == GridLayoutGroup.Constraint.FixedRowCount)
				{
					num7 = Mathf.Min(num2, count);
				}
				else
				{
					num7 = Mathf.Clamp(num2, 1, Mathf.CeilToInt((float)count / (float)num5));
				}
			}
			else
			{
				num5 = num2;
				num7 = Mathf.Clamp(num2, 1, count);
				if (this.m_Constraint == GridLayoutGroup.Constraint.FixedColumnCount)
				{
					num6 = Mathf.Min(num, count);
				}
				else
				{
					num6 = Mathf.Clamp(num, 1, Mathf.CeilToInt((float)count / (float)num5));
				}
			}
			Vector2 vector = new Vector2((float)num6 * this.cellSize.x + (float)(num6 - 1) * this.spacing.x, (float)num7 * this.cellSize.y + (float)(num7 - 1) * this.spacing.y);
			Vector2 vector2 = new Vector2(base.GetStartOffset(0, vector.x), base.GetStartOffset(1, vector.y));
			int num8 = 0;
			if (count > this.m_ConstraintCount && Mathf.CeilToInt((float)count / (float)num5) < this.m_ConstraintCount)
			{
				num8 = this.m_ConstraintCount - Mathf.CeilToInt((float)count / (float)num5);
				num8 += Mathf.FloorToInt((float)num8 / ((float)num5 - 1f));
				if (count % num5 == 1)
				{
					num8++;
				}
			}
			for (int j = 0; j < count; j++)
			{
				int num9;
				int num10;
				if (this.startAxis == GridLayoutGroup.Axis.Horizontal)
				{
					if (this.m_Constraint == GridLayoutGroup.Constraint.FixedRowCount && count - j <= num8)
					{
						num9 = 0;
						num10 = this.m_ConstraintCount - (count - j);
					}
					else
					{
						num9 = j % num5;
						num10 = j / num5;
					}
				}
				else if (this.m_Constraint == GridLayoutGroup.Constraint.FixedColumnCount && count - j <= num8)
				{
					num9 = this.m_ConstraintCount - (count - j);
					num10 = 0;
				}
				else
				{
					num9 = j / num5;
					num10 = j % num5;
				}
				if (num3 == 1)
				{
					num9 = num6 - 1 - num9;
				}
				if (num4 == 1)
				{
					num10 = num7 - 1 - num10;
				}
				base.SetChildAlongAxis(base.rectChildren[j], 0, vector2.x + (this.cellSize[0] + this.spacing[0]) * (float)num9, this.cellSize[0]);
				base.SetChildAlongAxis(base.rectChildren[j], 1, vector2.y + (this.cellSize[1] + this.spacing[1]) * (float)num10, this.cellSize[1]);
			}
		}

		// Token: 0x0400012A RID: 298
		[SerializeField]
		protected GridLayoutGroup.Corner m_StartCorner;

		// Token: 0x0400012B RID: 299
		[SerializeField]
		protected GridLayoutGroup.Axis m_StartAxis;

		// Token: 0x0400012C RID: 300
		[SerializeField]
		protected Vector2 m_CellSize = new Vector2(100f, 100f);

		// Token: 0x0400012D RID: 301
		[SerializeField]
		protected Vector2 m_Spacing = Vector2.zero;

		// Token: 0x0400012E RID: 302
		[SerializeField]
		protected GridLayoutGroup.Constraint m_Constraint;

		// Token: 0x0400012F RID: 303
		[SerializeField]
		protected int m_ConstraintCount = 2;

		// Token: 0x02000036 RID: 54
		public enum Corner
		{
			// Token: 0x04000131 RID: 305
			UpperLeft,
			// Token: 0x04000132 RID: 306
			UpperRight,
			// Token: 0x04000133 RID: 307
			LowerLeft,
			// Token: 0x04000134 RID: 308
			LowerRight
		}

		// Token: 0x02000037 RID: 55
		public enum Axis
		{
			// Token: 0x04000136 RID: 310
			Horizontal,
			// Token: 0x04000137 RID: 311
			Vertical
		}

		// Token: 0x02000038 RID: 56
		public enum Constraint
		{
			// Token: 0x04000139 RID: 313
			Flexible,
			// Token: 0x0400013A RID: 314
			FixedColumnCount,
			// Token: 0x0400013B RID: 315
			FixedRowCount
		}
	}
}
