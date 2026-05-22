using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Yoga;

namespace UnityEngine.UIElements
{
	// Token: 0x0200024B RID: 587
	internal abstract class BaseVisualElementPanel : IPanel, IDisposable, IGroupBox
	{
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000E52 RID: 3666
		// (set) Token: 0x06000E53 RID: 3667
		public abstract EventInterests IMGUIEventInterests { get; set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000E54 RID: 3668
		// (set) Token: 0x06000E55 RID: 3669
		public abstract ScriptableObject ownerObject { get; protected set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000E56 RID: 3670
		public abstract SavePersistentViewData saveViewData { get; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000E57 RID: 3671
		public abstract GetViewDataDictionary getViewDataDictionary { get; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000E58 RID: 3672
		// (set) Token: 0x06000E59 RID: 3673
		public abstract int IMGUIContainersCount { get; set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000E5A RID: 3674
		// (set) Token: 0x06000E5B RID: 3675
		public abstract FocusController focusController { get; set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000E5C RID: 3676
		public abstract IMGUIContainer rootIMGUIContainer { get; }

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000E5D RID: 3677 RVA: 0x00039AB4 File Offset: 0x00037CB4
		// (remove) Token: 0x06000E5E RID: 3678 RVA: 0x00039AEC File Offset: 0x00037CEC
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<BaseVisualElementPanel> panelDisposed;

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00039B24 File Offset: 0x00037D24
		internal UIElementsBridge uiElementsBridge
		{
			get
			{
				bool flag = this.m_UIElementsBridge != null;
				if (flag)
				{
					return this.m_UIElementsBridge;
				}
				throw new Exception("Panel has no UIElementsBridge.");
			}
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00039B54 File Offset: 0x00037D54
		protected BaseVisualElementPanel()
		{
			this.yogaConfig = new YogaConfig();
			this.yogaConfig.UseWebDefaults = YogaConfig.Default.UseWebDefaults;
			this.m_UIElementsBridge = new RuntimeUIElementsBridge();
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x00039BEC File Offset: 0x00037DEC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x00039C00 File Offset: 0x00037E00
		protected virtual void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					bool flag = this.ownerObject != null;
					if (flag)
					{
						UIElementsUtility.RemoveCachedPanel(this.ownerObject.GetInstanceID());
					}
					PointerDeviceState.RemovePanelData(this);
				}
				Action<BaseVisualElementPanel> action = this.panelDisposed;
				if (action != null)
				{
					action(this);
				}
				this.yogaConfig = null;
				this.disposed = true;
			}
		}

		// Token: 0x06000E63 RID: 3683
		public abstract void Repaint(Event e);

		// Token: 0x06000E64 RID: 3684
		public abstract void ValidateFocus();

		// Token: 0x06000E65 RID: 3685
		public abstract void ValidateLayout();

		// Token: 0x06000E66 RID: 3686
		public abstract void UpdateAnimations();

		// Token: 0x06000E67 RID: 3687
		public abstract void UpdateBindings();

		// Token: 0x06000E68 RID: 3688
		public abstract void ApplyStyles();

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00039C70 File Offset: 0x00037E70
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x00039C88 File Offset: 0x00037E88
		internal float scale
		{
			get
			{
				return this.m_Scale;
			}
			set
			{
				bool flag = !Mathf.Approximately(this.m_Scale, value);
				if (flag)
				{
					this.m_Scale = value;
					this.visualTree.IncrementVersion(VersionChangeType.Layout);
					this.yogaConfig.PointScaleFactor = this.scaledPixelsPerPoint;
					this.visualTree.IncrementVersion(VersionChangeType.StyleSheet);
				}
			}
		}

		// Token: 0x170002F2 RID: 754
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x00039CE0 File Offset: 0x00037EE0
		internal float pixelsPerPoint
		{
			set
			{
				bool flag = !Mathf.Approximately(this.m_PixelsPerPoint, value);
				if (flag)
				{
					this.m_PixelsPerPoint = value;
					this.visualTree.IncrementVersion(VersionChangeType.Layout);
					this.yogaConfig.PointScaleFactor = this.scaledPixelsPerPoint;
					this.visualTree.IncrementVersion(VersionChangeType.StyleSheet);
				}
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00039D38 File Offset: 0x00037F38
		public float scaledPixelsPerPoint
		{
			get
			{
				return this.m_PixelsPerPoint * this.m_Scale;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00039D57 File Offset: 0x00037F57
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00039D5F File Offset: 0x00037F5F
		public float referenceSpritePixelsPerUnit { get; set; } = 100f;

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00039D68 File Offset: 0x00037F68
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00039D70 File Offset: 0x00037F70
		internal PanelClearSettings clearSettings { get; set; } = new PanelClearSettings
		{
			clearDepthStencil = true,
			clearColor = true,
			color = Color.clear
		};

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00039D79 File Offset: 0x00037F79
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x00039D81 File Offset: 0x00037F81
		internal bool duringLayoutPhase { get; set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000E73 RID: 3699
		internal abstract uint version { get; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000E74 RID: 3700
		internal abstract uint hierarchyVersion { get; }

		// Token: 0x06000E75 RID: 3701
		internal abstract void OnVersionChanged(VisualElement ele, VersionChangeType changeTypeFlag);

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x00039D8A File Offset: 0x00037F8A
		// (set) Token: 0x06000E77 RID: 3703 RVA: 0x00039D92 File Offset: 0x00037F92
		internal virtual RepaintData repaintData { get; set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00039D9B File Offset: 0x00037F9B
		// (set) Token: 0x06000E79 RID: 3705 RVA: 0x00039DA3 File Offset: 0x00037FA3
		internal virtual ICursorManager cursorManager { get; set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00039DAC File Offset: 0x00037FAC
		// (set) Token: 0x06000E7B RID: 3707 RVA: 0x00039DB4 File Offset: 0x00037FB4
		public ContextualMenuManager contextualMenuManager { get; internal set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000E7C RID: 3708
		public abstract VisualElement visualTree { get; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000E7D RID: 3709
		// (set) Token: 0x06000E7E RID: 3710
		public abstract EventDispatcher dispatcher { get; set; }

		// Token: 0x06000E7F RID: 3711 RVA: 0x00039DBD File Offset: 0x00037FBD
		internal void SendEvent(EventBase e, DispatchMode dispatchMode = DispatchMode.Default)
		{
			Debug.Assert(this.dispatcher != null);
			EventDispatcher dispatcher = this.dispatcher;
			if (dispatcher != null)
			{
				dispatcher.Dispatch(e, this, dispatchMode);
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000E80 RID: 3712
		internal abstract IScheduler scheduler { get; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000E81 RID: 3713
		// (set) Token: 0x06000E82 RID: 3714
		internal abstract IStylePropertyAnimationSystem styleAnimationSystem { get; set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000E83 RID: 3715
		// (set) Token: 0x06000E84 RID: 3716
		public abstract ContextType contextType { get; protected set; }

		// Token: 0x06000E85 RID: 3717
		public abstract VisualElement Pick(Vector2 point);

		// Token: 0x06000E86 RID: 3718
		public abstract VisualElement PickAll(Vector2 point, List<VisualElement> picked);

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x00039DE4 File Offset: 0x00037FE4
		// (set) Token: 0x06000E88 RID: 3720 RVA: 0x00039DEC File Offset: 0x00037FEC
		internal bool disposed { get; private set; }

		// Token: 0x06000E89 RID: 3721
		internal abstract IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase);

		// Token: 0x06000E8A RID: 3722 RVA: 0x00039DF8 File Offset: 0x00037FF8
		internal VisualElement GetTopElementUnderPointer(int pointerId)
		{
			return this.m_TopElementUnderPointers.GetTopElementUnderPointer(pointerId);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x00039E18 File Offset: 0x00038018
		internal VisualElement RecomputeTopElementUnderPointer(int pointerId, Vector2 pointerPos, EventBase triggerEvent)
		{
			VisualElement visualElement = null;
			bool flag = PointerDeviceState.GetPanel(pointerId, this.contextType) == this && !PointerDeviceState.HasLocationFlag(pointerId, this.contextType, PointerDeviceState.LocationFlag.OutsidePanel);
			if (flag)
			{
				visualElement = this.Pick(pointerPos);
			}
			this.m_TopElementUnderPointers.SetElementUnderPointer(visualElement, pointerId, triggerEvent);
			return visualElement;
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x00039E6C File Offset: 0x0003806C
		internal void ClearCachedElementUnderPointer(int pointerId, EventBase triggerEvent)
		{
			this.m_TopElementUnderPointers.SetTemporaryElementUnderPointer(null, pointerId, triggerEvent);
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00039E7E File Offset: 0x0003807E
		internal void CommitElementUnderPointers()
		{
			this.m_TopElementUnderPointers.CommitElementUnderPointers(this.dispatcher, this.contextType);
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000E8E RID: 3726
		internal abstract Shader standardShader { get; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x00039E9C File Offset: 0x0003809C
		internal virtual Shader standardWorldSpaceShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000E90 RID: 3728 RVA: 0x00039EB0 File Offset: 0x000380B0
		// (remove) Token: 0x06000E91 RID: 3729 RVA: 0x00039EE8 File Offset: 0x000380E8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action standardShaderChanged;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000E92 RID: 3730 RVA: 0x00039F20 File Offset: 0x00038120
		// (remove) Token: 0x06000E93 RID: 3731 RVA: 0x00039F58 File Offset: 0x00038158
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action standardWorldSpaceShaderChanged;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000E94 RID: 3732 RVA: 0x00039F90 File Offset: 0x00038190
		// (remove) Token: 0x06000E95 RID: 3733 RVA: 0x00039FC8 File Offset: 0x000381C8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action atlasChanged;

		// Token: 0x06000E96 RID: 3734 RVA: 0x00039FFD File Offset: 0x000381FD
		protected void InvokeAtlasChanged()
		{
			Action action = this.atlasChanged;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000E97 RID: 3735
		// (set) Token: 0x06000E98 RID: 3736
		public abstract AtlasBase atlas { get; set; }

		// Token: 0x06000E99 RID: 3737 RVA: 0x0003A012 File Offset: 0x00038212
		internal void InvokeUpdateMaterial(Material mat)
		{
			Action<Material> action = this.updateMaterial;
			if (action != null)
			{
				action(mat);
			}
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000E9A RID: 3738 RVA: 0x0003A028 File Offset: 0x00038228
		// (remove) Token: 0x06000E9B RID: 3739 RVA: 0x0003A060 File Offset: 0x00038260
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event HierarchyEvent hierarchyChanged;

		// Token: 0x06000E9C RID: 3740 RVA: 0x0003A098 File Offset: 0x00038298
		internal void InvokeHierarchyChanged(VisualElement ve, HierarchyChangeType changeType)
		{
			bool flag = this.hierarchyChanged != null;
			if (flag)
			{
				this.hierarchyChanged(ve, changeType);
			}
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0003A0C1 File Offset: 0x000382C1
		internal void InvokeBeforeUpdate()
		{
			Action<IPanel> action = this.beforeUpdate;
			if (action != null)
			{
				action(this);
			}
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x0003A0D8 File Offset: 0x000382D8
		internal void UpdateElementUnderPointers()
		{
			foreach (int num in PointerId.hoveringPointers)
			{
				bool flag = PointerDeviceState.GetPanel(num, this.contextType) != this || PointerDeviceState.HasLocationFlag(num, this.contextType, PointerDeviceState.LocationFlag.OutsidePanel);
				if (flag)
				{
					this.m_TopElementUnderPointers.SetElementUnderPointer(null, num, new Vector2(float.MinValue, float.MinValue));
				}
				else
				{
					Vector2 pointerPosition = PointerDeviceState.GetPointerPosition(num, this.contextType);
					VisualElement visualElement = this.PickAll(pointerPosition, null);
					this.m_TopElementUnderPointers.SetElementUnderPointer(visualElement, num, pointerPosition);
				}
			}
			this.CommitElementUnderPointers();
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00002F4A File Offset: 0x0000114A
		void IGroupBox.OnOptionAdded(IGroupBoxOption option)
		{
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00002F4A File Offset: 0x0000114A
		void IGroupBox.OnOptionRemoved(IGroupBoxOption option)
		{
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0003A178 File Offset: 0x00038378
		internal virtual IGenericMenu CreateMenu()
		{
			return new GenericDropdownMenu();
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x0003A17F File Offset: 0x0003837F
		public virtual void Update()
		{
			this.scheduler.UpdateScheduledEvents();
			this.ValidateFocus();
			this.ValidateLayout();
			this.UpdateAnimations();
			this.UpdateBindings();
		}

		// Token: 0x04000778 RID: 1912
		private UIElementsBridge m_UIElementsBridge;

		// Token: 0x04000779 RID: 1913
		private float m_Scale = 1f;

		// Token: 0x0400077A RID: 1914
		internal YogaConfig yogaConfig;

		// Token: 0x0400077B RID: 1915
		private float m_PixelsPerPoint = 1f;

		// Token: 0x04000783 RID: 1923
		internal ElementUnderPointer m_TopElementUnderPointers = new ElementUnderPointer();

		// Token: 0x04000787 RID: 1927
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Action<Material> updateMaterial;

		// Token: 0x04000789 RID: 1929
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action<IPanel> beforeUpdate;
	}
}
