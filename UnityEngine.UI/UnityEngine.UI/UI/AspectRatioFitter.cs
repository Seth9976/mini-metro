using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200002D RID: 45
	[AddComponentMenu("Layout/Aspect Ratio Fitter", 142)]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	[ExecuteAlways]
	public class AspectRatioFitter : UIBehaviour, ILayoutSelfController, ILayoutController
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000BE65 File Offset: 0x0000A065
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000BE6D File Offset: 0x0000A06D
		public AspectRatioFitter.AspectMode aspectMode
		{
			get
			{
				return this.m_AspectMode;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<AspectRatioFitter.AspectMode>(ref this.m_AspectMode, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000BE83 File Offset: 0x0000A083
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000BE8B File Offset: 0x0000A08B
		public float aspectRatio
		{
			get
			{
				return this.m_AspectRatio;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_AspectRatio, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000BEA1 File Offset: 0x0000A0A1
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

		// Token: 0x06000219 RID: 537 RVA: 0x0000BEC3 File Offset: 0x0000A0C3
		protected AspectRatioFitter()
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000BED6 File Offset: 0x0000A0D6
		protected override void OnEnable()
		{
			base.OnEnable();
			this.m_DoesParentExist = this.rectTransform.parent;
			this.SetDirty();
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000BF00 File Offset: 0x0000A100
		protected override void Start()
		{
			base.Start();
			if (!this.IsComponentValidOnObject() || !this.IsAspectModeValid())
			{
				base.enabled = false;
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000BF1F File Offset: 0x0000A11F
		protected override void OnDisable()
		{
			this.m_Tracker.Clear();
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
			base.OnDisable();
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000BF3D File Offset: 0x0000A13D
		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			this.m_DoesParentExist = this.rectTransform.parent;
			this.SetDirty();
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000BF67 File Offset: 0x0000A167
		protected virtual void Update()
		{
			if (this.m_DelayedSetDirty)
			{
				this.m_DelayedSetDirty = false;
				this.SetDirty();
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000BF7E File Offset: 0x0000A17E
		protected override void OnRectTransformDimensionsChange()
		{
			this.UpdateRect();
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000BF88 File Offset: 0x0000A188
		private void UpdateRect()
		{
			if (!this.IsActive() || !this.IsComponentValidOnObject())
			{
				return;
			}
			this.m_Tracker.Clear();
			switch (this.m_AspectMode)
			{
			case AspectRatioFitter.AspectMode.WidthControlsHeight:
				this.m_Tracker.Add(this, this.rectTransform, DrivenTransformProperties.SizeDeltaY);
				this.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this.rectTransform.rect.width / this.m_AspectRatio);
				return;
			case AspectRatioFitter.AspectMode.HeightControlsWidth:
				this.m_Tracker.Add(this, this.rectTransform, DrivenTransformProperties.SizeDeltaX);
				this.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this.rectTransform.rect.height * this.m_AspectRatio);
				return;
			case AspectRatioFitter.AspectMode.FitInParent:
			case AspectRatioFitter.AspectMode.EnvelopeParent:
				if (this.DoesParentExists())
				{
					this.m_Tracker.Add(this, this.rectTransform, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.SizeDeltaX | DrivenTransformProperties.SizeDeltaY);
					this.rectTransform.anchorMin = Vector2.zero;
					this.rectTransform.anchorMax = Vector2.one;
					this.rectTransform.anchoredPosition = Vector2.zero;
					Vector2 zero = Vector2.zero;
					Vector2 parentSize = this.GetParentSize();
					if ((parentSize.y * this.aspectRatio < parentSize.x) ^ (this.m_AspectMode == AspectRatioFitter.AspectMode.FitInParent))
					{
						zero.y = this.GetSizeDeltaToProduceSize(parentSize.x / this.aspectRatio, 1);
					}
					else
					{
						zero.x = this.GetSizeDeltaToProduceSize(parentSize.y * this.aspectRatio, 0);
					}
					this.rectTransform.sizeDelta = zero;
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000C114 File Offset: 0x0000A314
		private float GetSizeDeltaToProduceSize(float size, int axis)
		{
			return size - this.GetParentSize()[axis] * (this.rectTransform.anchorMax[axis] - this.rectTransform.anchorMin[axis]);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000C15C File Offset: 0x0000A35C
		private Vector2 GetParentSize()
		{
			RectTransform rectTransform = this.rectTransform.parent as RectTransform;
			if (rectTransform)
			{
				return rectTransform.rect.size;
			}
			return Vector2.zero;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void SetLayoutHorizontal()
		{
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void SetLayoutVertical()
		{
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000BF7E File Offset: 0x0000A17E
		protected void SetDirty()
		{
			this.UpdateRect();
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000C198 File Offset: 0x0000A398
		public bool IsComponentValidOnObject()
		{
			Canvas component = base.gameObject.GetComponent<Canvas>();
			return !component || !component.isRootCanvas || component.renderMode == RenderMode.WorldSpace;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000C1CD File Offset: 0x0000A3CD
		public bool IsAspectModeValid()
		{
			return this.DoesParentExists() || (this.aspectMode != AspectRatioFitter.AspectMode.EnvelopeParent && this.aspectMode != AspectRatioFitter.AspectMode.FitInParent);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000C1EC File Offset: 0x0000A3EC
		private bool DoesParentExists()
		{
			return this.m_DoesParentExist;
		}

		// Token: 0x040000F9 RID: 249
		[SerializeField]
		private AspectRatioFitter.AspectMode m_AspectMode;

		// Token: 0x040000FA RID: 250
		[SerializeField]
		private float m_AspectRatio = 1f;

		// Token: 0x040000FB RID: 251
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x040000FC RID: 252
		private bool m_DelayedSetDirty;

		// Token: 0x040000FD RID: 253
		private bool m_DoesParentExist;

		// Token: 0x040000FE RID: 254
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x0200002E RID: 46
		public enum AspectMode
		{
			// Token: 0x04000100 RID: 256
			None,
			// Token: 0x04000101 RID: 257
			WidthControlsHeight,
			// Token: 0x04000102 RID: 258
			HeightControlsWidth,
			// Token: 0x04000103 RID: 259
			FitInParent,
			// Token: 0x04000104 RID: 260
			EnvelopeParent
		}
	}
}
