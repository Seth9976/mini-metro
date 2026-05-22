using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000040 RID: 64
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("Layout/Layout Element", 140)]
	public class LayoutElement : UIBehaviour, ILayoutElement, ILayoutIgnorer
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000D580 File Offset: 0x0000B780
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0000D588 File Offset: 0x0000B788
		public virtual bool ignoreLayout
		{
			get
			{
				return this.m_IgnoreLayout;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<bool>(ref this.m_IgnoreLayout, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000D59E File Offset: 0x0000B79E
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000D5A6 File Offset: 0x0000B7A6
		public virtual float minWidth
		{
			get
			{
				return this.m_MinWidth;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_MinWidth, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		public virtual float minHeight
		{
			get
			{
				return this.m_MinHeight;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_MinHeight, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000D5DA File Offset: 0x0000B7DA
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000D5E2 File Offset: 0x0000B7E2
		public virtual float preferredWidth
		{
			get
			{
				return this.m_PreferredWidth;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_PreferredWidth, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0000D600 File Offset: 0x0000B800
		public virtual float preferredHeight
		{
			get
			{
				return this.m_PreferredHeight;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_PreferredHeight, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000D616 File Offset: 0x0000B816
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0000D61E File Offset: 0x0000B81E
		public virtual float flexibleWidth
		{
			get
			{
				return this.m_FlexibleWidth;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_FlexibleWidth, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000D634 File Offset: 0x0000B834
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000D63C File Offset: 0x0000B83C
		public virtual float flexibleHeight
		{
			get
			{
				return this.m_FlexibleHeight;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_FlexibleHeight, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000D652 File Offset: 0x0000B852
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000D65A File Offset: 0x0000B85A
		public virtual int layoutPriority
		{
			get
			{
				return this.m_LayoutPriority;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<int>(ref this.m_LayoutPriority, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000D670 File Offset: 0x0000B870
		protected LayoutElement()
		{
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000D6CC File Offset: 0x0000B8CC
		protected override void OnEnable()
		{
			base.OnEnable();
			this.SetDirty();
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000D6DA File Offset: 0x0000B8DA
		protected override void OnTransformParentChanged()
		{
			this.SetDirty();
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000D6E2 File Offset: 0x0000B8E2
		protected override void OnDisable()
		{
			this.SetDirty();
			base.OnDisable();
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000D6DA File Offset: 0x0000B8DA
		protected override void OnDidApplyAnimationProperties()
		{
			this.SetDirty();
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000D6DA File Offset: 0x0000B8DA
		protected override void OnBeforeTransformParentChanged()
		{
			this.SetDirty();
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000D6F0 File Offset: 0x0000B8F0
		protected void SetDirty()
		{
			if (!this.IsActive())
			{
				return;
			}
			LayoutRebuilder.MarkLayoutForRebuild(base.transform as RectTransform);
		}

		// Token: 0x04000144 RID: 324
		[SerializeField]
		private bool m_IgnoreLayout;

		// Token: 0x04000145 RID: 325
		[SerializeField]
		private float m_MinWidth = -1f;

		// Token: 0x04000146 RID: 326
		[SerializeField]
		private float m_MinHeight = -1f;

		// Token: 0x04000147 RID: 327
		[SerializeField]
		private float m_PreferredWidth = -1f;

		// Token: 0x04000148 RID: 328
		[SerializeField]
		private float m_PreferredHeight = -1f;

		// Token: 0x04000149 RID: 329
		[SerializeField]
		private float m_FlexibleWidth = -1f;

		// Token: 0x0400014A RID: 330
		[SerializeField]
		private float m_FlexibleHeight = -1f;

		// Token: 0x0400014B RID: 331
		[SerializeField]
		private int m_LayoutPriority = 1;
	}
}
