using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000210 RID: 528
	public abstract class Focusable : CallbackEventHandler
	{
		// Token: 0x06000D02 RID: 3330 RVA: 0x00034DD5 File Offset: 0x00032FD5
		protected Focusable()
		{
			this.focusable = true;
			this.tabIndex = 0;
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000D03 RID: 3331
		public abstract FocusController focusController { get; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00034DEF File Offset: 0x00032FEF
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x00034DF7 File Offset: 0x00032FF7
		public bool focusable { get; set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00034E00 File Offset: 0x00033000
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x00034E08 File Offset: 0x00033008
		public int tabIndex { get; set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x00034E14 File Offset: 0x00033014
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x00034E2C File Offset: 0x0003302C
		public bool delegatesFocus
		{
			get
			{
				return this.m_DelegatesFocus;
			}
			set
			{
				this.m_DelegatesFocus = value;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x00034E38 File Offset: 0x00033038
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x00034E50 File Offset: 0x00033050
		internal bool excludeFromFocusRing
		{
			get
			{
				return this.m_ExcludeFromFocusRing;
			}
			set
			{
				bool flag = !((VisualElement)this).isCompositeRoot;
				if (flag)
				{
					throw new InvalidOperationException("excludeFromFocusRing should only be set on composite roots.");
				}
				this.m_ExcludeFromFocusRing = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x00034E83 File Offset: 0x00033083
		public virtual bool canGrabFocus
		{
			get
			{
				return this.focusable;
			}
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00034E8C File Offset: 0x0003308C
		public virtual void Focus()
		{
			bool flag = this.focusController != null;
			if (flag)
			{
				bool canGrabFocus = this.canGrabFocus;
				if (canGrabFocus)
				{
					Focusable focusDelegate = this.GetFocusDelegate();
					this.focusController.SwitchFocus(focusDelegate, this != focusDelegate, DispatchMode.Default);
				}
				else
				{
					this.focusController.SwitchFocus(null, false, DispatchMode.Default);
				}
			}
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00034EE4 File Offset: 0x000330E4
		public virtual void Blur()
		{
			FocusController focusController = this.focusController;
			if (focusController != null)
			{
				focusController.Blur(this, false, DispatchMode.Default);
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x00034EFC File Offset: 0x000330FC
		internal void BlurImmediately()
		{
			FocusController focusController = this.focusController;
			if (focusController != null)
			{
				focusController.Blur(this, false, DispatchMode.Immediate);
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00034F14 File Offset: 0x00033114
		private Focusable GetFocusDelegate()
		{
			Focusable focusable = this;
			while (focusable != null && focusable.delegatesFocus)
			{
				focusable = Focusable.GetFirstFocusableChild(focusable as VisualElement);
			}
			return focusable;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00034F4C File Offset: 0x0003314C
		private static Focusable GetFirstFocusableChild(VisualElement ve)
		{
			int childCount = ve.hierarchy.childCount;
			int i = 0;
			while (i < childCount)
			{
				VisualElement visualElement = ve.hierarchy[i];
				bool flag = visualElement.canGrabFocus && visualElement.tabIndex >= 0;
				if (!flag)
				{
					bool flag2 = visualElement.hierarchy.parent != null && visualElement == visualElement.hierarchy.parent.contentContainer;
					bool flag3 = !visualElement.isCompositeRoot && !flag2;
					if (flag3)
					{
						Focusable firstFocusableChild = Focusable.GetFirstFocusableChild(visualElement);
						bool flag4 = firstFocusableChild != null;
						if (flag4)
						{
							return firstFocusableChild;
						}
					}
					i++;
					continue;
				}
				return visualElement;
			}
			return null;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0003501A File Offset: 0x0003321A
		[EventInterest(new Type[]
		{
			typeof(PointerDownEvent),
			typeof(NavigationMoveEvent)
		})]
		protected override void ExecuteDefaultAction(EventBase evt)
		{
			base.ExecuteDefaultAction(evt);
			this.ProcessEvent(evt);
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0003502D File Offset: 0x0003322D
		[EventInterest(new Type[]
		{
			typeof(PointerDownEvent),
			typeof(NavigationMoveEvent)
		})]
		internal override void ExecuteDefaultActionDisabled(EventBase evt)
		{
			base.ExecuteDefaultActionDisabled(evt);
			this.ProcessEvent(evt);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00035040 File Offset: 0x00033240
		private void ProcessEvent(EventBase evt)
		{
			bool flag = evt != null && evt.target == evt.leafTarget;
			if (flag)
			{
				FocusController focusController = this.focusController;
				if (focusController != null)
				{
					focusController.SwitchFocusOnEvent(evt);
				}
			}
		}

		// Token: 0x04000672 RID: 1650
		private bool m_DelegatesFocus;

		// Token: 0x04000673 RID: 1651
		private bool m_ExcludeFromFocusRing;
	}
}
