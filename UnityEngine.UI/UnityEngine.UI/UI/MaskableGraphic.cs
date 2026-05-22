using System;
using System.ComponentModel;
using UnityEngine.Events;
using UnityEngine.Rendering;

namespace UnityEngine.UI
{
	// Token: 0x02000049 RID: 73
	public abstract class MaskableGraphic : Graphic, IClippable, IMaskable, IMaterialModifier
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0000E87B File Offset: 0x0000CA7B
		// (set) Token: 0x06000313 RID: 787 RVA: 0x0000E883 File Offset: 0x0000CA83
		public MaskableGraphic.CullStateChangedEvent onCullStateChanged
		{
			get
			{
				return this.m_OnCullStateChanged;
			}
			set
			{
				this.m_OnCullStateChanged = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000E88C File Offset: 0x0000CA8C
		// (set) Token: 0x06000315 RID: 789 RVA: 0x0000E894 File Offset: 0x0000CA94
		public bool maskable
		{
			get
			{
				return this.m_Maskable;
			}
			set
			{
				if (value == this.m_Maskable)
				{
					return;
				}
				this.m_Maskable = value;
				this.m_ShouldRecalculateStencil = true;
				this.SetMaterialDirty();
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0000E8B4 File Offset: 0x0000CAB4
		// (set) Token: 0x06000317 RID: 791 RVA: 0x0000E8BC File Offset: 0x0000CABC
		public bool isMaskingGraphic
		{
			get
			{
				return this.m_IsMaskingGraphic;
			}
			set
			{
				if (value == this.m_IsMaskingGraphic)
				{
					return;
				}
				this.m_IsMaskingGraphic = value;
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000E8D0 File Offset: 0x0000CAD0
		public virtual Material GetModifiedMaterial(Material baseMaterial)
		{
			Material material = baseMaterial;
			if (this.m_ShouldRecalculateStencil)
			{
				if (this.maskable)
				{
					Transform transform = MaskUtilities.FindRootSortOverrideCanvas(base.transform);
					this.m_StencilValue = MaskUtilities.GetStencilDepth(base.transform, transform);
				}
				else
				{
					this.m_StencilValue = 0;
				}
				this.m_ShouldRecalculateStencil = false;
			}
			if (this.m_StencilValue > 0 && !this.isMaskingGraphic)
			{
				Material material2 = StencilMaterial.Add(material, (1 << this.m_StencilValue) - 1, StencilOp.Keep, CompareFunction.Equal, ColorWriteMask.All, (1 << this.m_StencilValue) - 1, 0);
				StencilMaterial.Remove(this.m_MaskMaterial);
				this.m_MaskMaterial = material2;
				material = this.m_MaskMaterial;
			}
			return material;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000E970 File Offset: 0x0000CB70
		public virtual void Cull(Rect clipRect, bool validRect)
		{
			bool flag = !validRect || !clipRect.Overlaps(this.rootCanvasRect, true);
			this.UpdateCull(flag);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000E99C File Offset: 0x0000CB9C
		private void UpdateCull(bool cull)
		{
			if (base.canvasRenderer.cull != cull)
			{
				base.canvasRenderer.cull = cull;
				UISystemProfilerApi.AddMarker("MaskableGraphic.cullingChanged", this);
				this.m_OnCullStateChanged.Invoke(cull);
				this.OnCullingChanged();
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000E9D5 File Offset: 0x0000CBD5
		public virtual void SetClipRect(Rect clipRect, bool validRect)
		{
			if (validRect)
			{
				base.canvasRenderer.EnableRectClipping(clipRect);
				return;
			}
			base.canvasRenderer.DisableRectClipping();
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000E9F2 File Offset: 0x0000CBF2
		public virtual void SetClipSoftness(Vector2 clipSoftness)
		{
			base.canvasRenderer.clippingSoftness = clipSoftness;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000EA00 File Offset: 0x0000CC00
		protected override void OnEnable()
		{
			base.OnEnable();
			this.m_ShouldRecalculateStencil = true;
			this.UpdateClipParent();
			this.SetMaterialDirty();
			if (this.isMaskingGraphic)
			{
				MaskUtilities.NotifyStencilStateChanged(this);
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000EA29 File Offset: 0x0000CC29
		protected override void OnDisable()
		{
			base.OnDisable();
			this.m_ShouldRecalculateStencil = true;
			this.SetMaterialDirty();
			this.UpdateClipParent();
			StencilMaterial.Remove(this.m_MaskMaterial);
			this.m_MaskMaterial = null;
			if (this.isMaskingGraphic)
			{
				MaskUtilities.NotifyStencilStateChanged(this);
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000EA64 File Offset: 0x0000CC64
		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			this.m_ShouldRecalculateStencil = true;
			this.UpdateClipParent();
			this.SetMaterialDirty();
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00002169 File Offset: 0x00000369
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Not used anymore.", true)]
		public virtual void ParentMaskStateChanged()
		{
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000EA88 File Offset: 0x0000CC88
		protected override void OnCanvasHierarchyChanged()
		{
			base.OnCanvasHierarchyChanged();
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			this.m_ShouldRecalculateStencil = true;
			this.UpdateClipParent();
			this.SetMaterialDirty();
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0000EAAC File Offset: 0x0000CCAC
		private Rect rootCanvasRect
		{
			get
			{
				base.rectTransform.GetWorldCorners(this.m_Corners);
				if (base.canvas)
				{
					Matrix4x4 worldToLocalMatrix = base.canvas.rootCanvas.transform.worldToLocalMatrix;
					for (int i = 0; i < 4; i++)
					{
						this.m_Corners[i] = worldToLocalMatrix.MultiplyPoint(this.m_Corners[i]);
					}
				}
				Vector2 vector = this.m_Corners[0];
				Vector2 vector2 = this.m_Corners[0];
				for (int j = 1; j < 4; j++)
				{
					vector.x = Mathf.Min(this.m_Corners[j].x, vector.x);
					vector.y = Mathf.Min(this.m_Corners[j].y, vector.y);
					vector2.x = Mathf.Max(this.m_Corners[j].x, vector2.x);
					vector2.y = Mathf.Max(this.m_Corners[j].y, vector2.y);
				}
				return new Rect(vector, vector2 - vector);
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000EBF0 File Offset: 0x0000CDF0
		private void UpdateClipParent()
		{
			RectMask2D rectMask2D = ((this.maskable && this.IsActive()) ? MaskUtilities.GetRectMaskForClippable(this) : null);
			if (this.m_ParentMask != null && (rectMask2D != this.m_ParentMask || !rectMask2D.IsActive()))
			{
				this.m_ParentMask.RemoveClippable(this);
				this.UpdateCull(false);
			}
			if (rectMask2D != null && rectMask2D.IsActive())
			{
				rectMask2D.AddClippable(this);
			}
			this.m_ParentMask = rectMask2D;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000EC6D File Offset: 0x0000CE6D
		public virtual void RecalculateClipping()
		{
			this.UpdateClipParent();
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000EC75 File Offset: 0x0000CE75
		public virtual void RecalculateMasking()
		{
			StencilMaterial.Remove(this.m_MaskMaterial);
			this.m_MaskMaterial = null;
			this.m_ShouldRecalculateStencil = true;
			this.SetMaterialDirty();
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000ECCA File Offset: 0x0000CECA
		GameObject IClippable.get_gameObject()
		{
			return base.gameObject;
		}

		// Token: 0x0400016E RID: 366
		[NonSerialized]
		protected bool m_ShouldRecalculateStencil = true;

		// Token: 0x0400016F RID: 367
		[NonSerialized]
		protected Material m_MaskMaterial;

		// Token: 0x04000170 RID: 368
		[NonSerialized]
		private RectMask2D m_ParentMask;

		// Token: 0x04000171 RID: 369
		[SerializeField]
		private bool m_Maskable = true;

		// Token: 0x04000172 RID: 370
		private bool m_IsMaskingGraphic;

		// Token: 0x04000173 RID: 371
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Not used anymore.", true)]
		[NonSerialized]
		protected bool m_IncludeForMasking;

		// Token: 0x04000174 RID: 372
		[SerializeField]
		private MaskableGraphic.CullStateChangedEvent m_OnCullStateChanged = new MaskableGraphic.CullStateChangedEvent();

		// Token: 0x04000175 RID: 373
		[Obsolete("Not used anymore", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[NonSerialized]
		protected bool m_ShouldRecalculate = true;

		// Token: 0x04000176 RID: 374
		[NonSerialized]
		protected int m_StencilValue;

		// Token: 0x04000177 RID: 375
		private readonly Vector3[] m_Corners = new Vector3[4];

		// Token: 0x0200004A RID: 74
		[Serializable]
		public class CullStateChangedEvent : UnityEvent<bool>
		{
		}
	}
}
