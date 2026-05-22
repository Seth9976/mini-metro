using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Pool;

namespace UnityEngine.UI
{
	// Token: 0x02000041 RID: 65
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public abstract class LayoutGroup : UIBehaviour, ILayoutElement, ILayoutGroup, ILayoutController
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000D70B File Offset: 0x0000B90B
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000D713 File Offset: 0x0000B913
		public RectOffset padding
		{
			get
			{
				return this.m_Padding;
			}
			set
			{
				this.SetProperty<RectOffset>(ref this.m_Padding, value);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000D722 File Offset: 0x0000B922
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000D72A File Offset: 0x0000B92A
		public TextAnchor childAlignment
		{
			get
			{
				return this.m_ChildAlignment;
			}
			set
			{
				this.SetProperty<TextAnchor>(ref this.m_ChildAlignment, value);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000D739 File Offset: 0x0000B939
		protected RectTransform rectTransform
		{
			get
			{
				if (this.m_Rect == null)
				{
					this.m_Rect = base.GetComponent<RectTransform>();
				}
				return this.m_Rect;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000D75B File Offset: 0x0000B95B
		protected List<RectTransform> rectChildren
		{
			get
			{
				return this.m_RectChildren;
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000D764 File Offset: 0x0000B964
		public virtual void CalculateLayoutInputHorizontal()
		{
			this.m_RectChildren.Clear();
			List<Component> list = CollectionPool<List<Component>, Component>.Get();
			for (int i = 0; i < this.rectTransform.childCount; i++)
			{
				RectTransform rectTransform = this.rectTransform.GetChild(i) as RectTransform;
				if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy)
				{
					rectTransform.GetComponents(typeof(ILayoutIgnorer), list);
					if (list.Count == 0)
					{
						this.m_RectChildren.Add(rectTransform);
					}
					else
					{
						for (int j = 0; j < list.Count; j++)
						{
							if (!((ILayoutIgnorer)list[j]).ignoreLayout)
							{
								this.m_RectChildren.Add(rectTransform);
								break;
							}
						}
					}
				}
			}
			CollectionPool<List<Component>, Component>.Release(list);
			this.m_Tracker.Clear();
		}

		// Token: 0x060002AC RID: 684
		public abstract void CalculateLayoutInputVertical();

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000D830 File Offset: 0x0000BA30
		public virtual float minWidth
		{
			get
			{
				return this.GetTotalMinSize(0);
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000D839 File Offset: 0x0000BA39
		public virtual float preferredWidth
		{
			get
			{
				return this.GetTotalPreferredSize(0);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000D842 File Offset: 0x0000BA42
		public virtual float flexibleWidth
		{
			get
			{
				return this.GetTotalFlexibleSize(0);
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000D84B File Offset: 0x0000BA4B
		public virtual float minHeight
		{
			get
			{
				return this.GetTotalMinSize(1);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000D854 File Offset: 0x0000BA54
		public virtual float preferredHeight
		{
			get
			{
				return this.GetTotalPreferredSize(1);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000D85D File Offset: 0x0000BA5D
		public virtual float flexibleHeight
		{
			get
			{
				return this.GetTotalFlexibleSize(1);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00007E76 File Offset: 0x00006076
		public virtual int layoutPriority
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060002B4 RID: 692
		public abstract void SetLayoutHorizontal();

		// Token: 0x060002B5 RID: 693
		public abstract void SetLayoutVertical();

		// Token: 0x060002B6 RID: 694 RVA: 0x0000D868 File Offset: 0x0000BA68
		protected LayoutGroup()
		{
			if (this.m_Padding == null)
			{
				this.m_Padding = new RectOffset();
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000D8C5 File Offset: 0x0000BAC5
		protected override void OnEnable()
		{
			base.OnEnable();
			this.SetDirty();
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000D8D3 File Offset: 0x0000BAD3
		protected override void OnDisable()
		{
			this.m_Tracker.Clear();
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
			base.OnDisable();
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000D8F1 File Offset: 0x0000BAF1
		protected override void OnDidApplyAnimationProperties()
		{
			this.SetDirty();
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000D8F9 File Offset: 0x0000BAF9
		protected float GetTotalMinSize(int axis)
		{
			return this.m_TotalMinSize[axis];
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000D907 File Offset: 0x0000BB07
		protected float GetTotalPreferredSize(int axis)
		{
			return this.m_TotalPreferredSize[axis];
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000D915 File Offset: 0x0000BB15
		protected float GetTotalFlexibleSize(int axis)
		{
			return this.m_TotalFlexibleSize[axis];
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000D924 File Offset: 0x0000BB24
		protected float GetStartOffset(int axis, float requiredSpaceWithoutPadding)
		{
			float num = requiredSpaceWithoutPadding + (float)((axis == 0) ? this.padding.horizontal : this.padding.vertical);
			float num2 = this.rectTransform.rect.size[axis] - num;
			float alignmentOnAxis = this.GetAlignmentOnAxis(axis);
			return (float)((axis == 0) ? this.padding.left : this.padding.top) + num2 * alignmentOnAxis;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000D998 File Offset: 0x0000BB98
		protected float GetAlignmentOnAxis(int axis)
		{
			if (axis == 0)
			{
				return (float)(this.childAlignment % TextAnchor.MiddleLeft) * 0.5f;
			}
			return (float)(this.childAlignment / TextAnchor.MiddleLeft) * 0.5f;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000D9BC File Offset: 0x0000BBBC
		protected void SetLayoutInputForAxis(float totalMin, float totalPreferred, float totalFlexible, int axis)
		{
			this.m_TotalMinSize[axis] = totalMin;
			this.m_TotalPreferredSize[axis] = totalPreferred;
			this.m_TotalFlexibleSize[axis] = totalFlexible;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000D9E8 File Offset: 0x0000BBE8
		protected void SetChildAlongAxis(RectTransform rect, int axis, float pos)
		{
			if (rect == null)
			{
				return;
			}
			this.SetChildAlongAxisWithScale(rect, axis, pos, 1f);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000DA04 File Offset: 0x0000BC04
		protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float scaleFactor)
		{
			if (rect == null)
			{
				return;
			}
			this.m_Tracker.Add(this, rect, DrivenTransformProperties.Anchors | ((axis == 0) ? DrivenTransformProperties.AnchoredPositionX : DrivenTransformProperties.AnchoredPositionY));
			rect.anchorMin = Vector2.up;
			rect.anchorMax = Vector2.up;
			Vector2 anchoredPosition = rect.anchoredPosition;
			anchoredPosition[axis] = ((axis == 0) ? (pos + rect.sizeDelta[axis] * rect.pivot[axis] * scaleFactor) : (-pos - rect.sizeDelta[axis] * (1f - rect.pivot[axis]) * scaleFactor));
			rect.anchoredPosition = anchoredPosition;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000DAB5 File Offset: 0x0000BCB5
		protected void SetChildAlongAxis(RectTransform rect, int axis, float pos, float size)
		{
			if (rect == null)
			{
				return;
			}
			this.SetChildAlongAxisWithScale(rect, axis, pos, size, 1f);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000DAD4 File Offset: 0x0000BCD4
		protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float size, float scaleFactor)
		{
			if (rect == null)
			{
				return;
			}
			this.m_Tracker.Add(this, rect, DrivenTransformProperties.Anchors | ((axis == 0) ? (DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.SizeDeltaX) : (DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.SizeDeltaY)));
			rect.anchorMin = Vector2.up;
			rect.anchorMax = Vector2.up;
			Vector2 sizeDelta = rect.sizeDelta;
			sizeDelta[axis] = size;
			rect.sizeDelta = sizeDelta;
			Vector2 anchoredPosition = rect.anchoredPosition;
			anchoredPosition[axis] = ((axis == 0) ? (pos + size * rect.pivot[axis] * scaleFactor) : (-pos - size * (1f - rect.pivot[axis]) * scaleFactor));
			rect.anchoredPosition = anchoredPosition;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000DB8B File Offset: 0x0000BD8B
		private bool isRootLayoutGroup
		{
			get
			{
				return base.transform.parent == null || base.transform.parent.GetComponent(typeof(ILayoutGroup)) == null;
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000DBC2 File Offset: 0x0000BDC2
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			if (this.isRootLayoutGroup)
			{
				this.SetDirty();
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000D8F1 File Offset: 0x0000BAF1
		protected virtual void OnTransformChildrenChanged()
		{
			this.SetDirty();
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000DBD8 File Offset: 0x0000BDD8
		protected void SetProperty<T>(ref T currentValue, T newValue)
		{
			if ((currentValue == null && newValue == null) || (currentValue != null && currentValue.Equals(newValue)))
			{
				return;
			}
			currentValue = newValue;
			this.SetDirty();
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000DC29 File Offset: 0x0000BE29
		protected void SetDirty()
		{
			if (!this.IsActive())
			{
				return;
			}
			if (!CanvasUpdateRegistry.IsRebuildingLayout())
			{
				LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
				return;
			}
			base.StartCoroutine(this.DelayedSetDirty(this.rectTransform));
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000DC5A File Offset: 0x0000BE5A
		private IEnumerator DelayedSetDirty(RectTransform rectTransform)
		{
			yield return null;
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			yield break;
		}

		// Token: 0x0400014C RID: 332
		[SerializeField]
		protected RectOffset m_Padding = new RectOffset();

		// Token: 0x0400014D RID: 333
		[SerializeField]
		protected TextAnchor m_ChildAlignment;

		// Token: 0x0400014E RID: 334
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x0400014F RID: 335
		protected DrivenRectTransformTracker m_Tracker;

		// Token: 0x04000150 RID: 336
		private Vector2 m_TotalMinSize = Vector2.zero;

		// Token: 0x04000151 RID: 337
		private Vector2 m_TotalPreferredSize = Vector2.zero;

		// Token: 0x04000152 RID: 338
		private Vector2 m_TotalFlexibleSize = Vector2.zero;

		// Token: 0x04000153 RID: 339
		[NonSerialized]
		private List<RectTransform> m_RectChildren = new List<RectTransform>();
	}
}
