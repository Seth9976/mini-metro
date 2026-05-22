using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000033 RID: 51
	[AddComponentMenu("Layout/Content Size Fitter", 141)]
	[RequireComponent(typeof(RectTransform))]
	[ExecuteAlways]
	public class ContentSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000C6D4 File Offset: 0x0000A8D4
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		public ContentSizeFitter.FitMode horizontalFit
		{
			get
			{
				return this.m_HorizontalFit;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<ContentSizeFitter.FitMode>(ref this.m_HorizontalFit, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000C6F2 File Offset: 0x0000A8F2
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000C6FA File Offset: 0x0000A8FA
		public ContentSizeFitter.FitMode verticalFit
		{
			get
			{
				return this.m_VerticalFit;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<ContentSizeFitter.FitMode>(ref this.m_VerticalFit, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000C710 File Offset: 0x0000A910
		private RectTransform rectTransform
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

		// Token: 0x0600024D RID: 589 RVA: 0x0000C732 File Offset: 0x0000A932
		protected ContentSizeFitter()
		{
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000C73A File Offset: 0x0000A93A
		protected override void OnEnable()
		{
			base.OnEnable();
			this.SetDirty();
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000C748 File Offset: 0x0000A948
		protected override void OnDisable()
		{
			this.m_Tracker.Clear();
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
			base.OnDisable();
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000C766 File Offset: 0x0000A966
		protected override void OnRectTransformDimensionsChange()
		{
			this.SetDirty();
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000C770 File Offset: 0x0000A970
		private void HandleSelfFittingAlongAxis(int axis)
		{
			ContentSizeFitter.FitMode fitMode = ((axis == 0) ? this.horizontalFit : this.verticalFit);
			if (fitMode == ContentSizeFitter.FitMode.Unconstrained)
			{
				this.m_Tracker.Add(this, this.rectTransform, DrivenTransformProperties.None);
				return;
			}
			this.m_Tracker.Add(this, this.rectTransform, (axis == 0) ? DrivenTransformProperties.SizeDeltaX : DrivenTransformProperties.SizeDeltaY);
			if (fitMode == ContentSizeFitter.FitMode.MinSize)
			{
				this.rectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis)axis, LayoutUtility.GetMinSize(this.m_Rect, axis));
				return;
			}
			this.rectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis)axis, LayoutUtility.GetPreferredSize(this.m_Rect, axis));
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000C7FC File Offset: 0x0000A9FC
		public virtual void SetLayoutHorizontal()
		{
			this.m_Tracker.Clear();
			this.HandleSelfFittingAlongAxis(0);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000C810 File Offset: 0x0000AA10
		public virtual void SetLayoutVertical()
		{
			this.HandleSelfFittingAlongAxis(1);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000C819 File Offset: 0x0000AA19
		protected void SetDirty()
		{
			if (!this.IsActive())
			{
				return;
			}
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
		}

		// Token: 0x04000122 RID: 290
		[SerializeField]
		protected ContentSizeFitter.FitMode m_HorizontalFit;

		// Token: 0x04000123 RID: 291
		[SerializeField]
		protected ContentSizeFitter.FitMode m_VerticalFit;

		// Token: 0x04000124 RID: 292
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x04000125 RID: 293
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x02000034 RID: 52
		public enum FitMode
		{
			// Token: 0x04000127 RID: 295
			Unconstrained,
			// Token: 0x04000128 RID: 296
			MinSize,
			// Token: 0x04000129 RID: 297
			PreferredSize
		}
	}
}
