using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x02000250 RID: 592
	internal class Panel : BaseVisualElementPanel
	{
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x0003A1AC File Offset: 0x000383AC
		public sealed override VisualElement visualTree
		{
			get
			{
				return this.m_RootContainer;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x0003A1C4 File Offset: 0x000383C4
		// (set) Token: 0x06000EAD RID: 3757 RVA: 0x0003A1CC File Offset: 0x000383CC
		public sealed override EventDispatcher dispatcher { get; set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x0003A1D8 File Offset: 0x000383D8
		public TimerEventScheduler timerEventScheduler
		{
			get
			{
				TimerEventScheduler timerEventScheduler;
				if ((timerEventScheduler = this.m_Scheduler) == null)
				{
					timerEventScheduler = (this.m_Scheduler = new TimerEventScheduler());
				}
				return timerEventScheduler;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x0003A204 File Offset: 0x00038404
		internal override IScheduler scheduler
		{
			get
			{
				return this.timerEventScheduler;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x0003A21C File Offset: 0x0003841C
		// (set) Token: 0x06000EB1 RID: 3761 RVA: 0x0003A224 File Offset: 0x00038424
		internal override IStylePropertyAnimationSystem styleAnimationSystem
		{
			get
			{
				return this.m_StylePropertyAnimationSystem;
			}
			set
			{
				bool flag = this.m_StylePropertyAnimationSystem == value;
				if (!flag)
				{
					IStylePropertyAnimationSystem stylePropertyAnimationSystem = this.m_StylePropertyAnimationSystem;
					if (stylePropertyAnimationSystem != null)
					{
						stylePropertyAnimationSystem.CancelAllAnimations();
					}
					this.m_StylePropertyAnimationSystem = value;
				}
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x0003A25A File Offset: 0x0003845A
		// (set) Token: 0x06000EB3 RID: 3763 RVA: 0x0003A262 File Offset: 0x00038462
		public override ScriptableObject ownerObject { get; protected set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x0003A26B File Offset: 0x0003846B
		// (set) Token: 0x06000EB5 RID: 3765 RVA: 0x0003A273 File Offset: 0x00038473
		public override ContextType contextType { get; protected set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x0003A27C File Offset: 0x0003847C
		public override SavePersistentViewData saveViewData { get; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x0003A284 File Offset: 0x00038484
		public override GetViewDataDictionary getViewDataDictionary { get; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x0003A28C File Offset: 0x0003848C
		// (set) Token: 0x06000EB9 RID: 3769 RVA: 0x0003A294 File Offset: 0x00038494
		public sealed override FocusController focusController { get; set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x0003A29D File Offset: 0x0003849D
		// (set) Token: 0x06000EBB RID: 3771 RVA: 0x0003A2A5 File Offset: 0x000384A5
		public override EventInterests IMGUIEventInterests { get; set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x0003A2AE File Offset: 0x000384AE
		private static LoadResourceFunction loadResourceFunc { get; }

		// Token: 0x06000EBD RID: 3773 RVA: 0x0003A2B8 File Offset: 0x000384B8
		internal static Object LoadResource(string pathName, Type type, float dpiScaling)
		{
			bool flag = Panel.loadResourceFunc != null;
			Object @object;
			if (flag)
			{
				@object = Panel.loadResourceFunc(pathName, type, dpiScaling);
			}
			else
			{
				@object = Resources.Load(pathName, type);
			}
			return @object;
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x0003A2F5 File Offset: 0x000384F5
		internal void Focus()
		{
			this.m_JustReceivedFocus = true;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x0003A2FF File Offset: 0x000384FF
		internal void Blur()
		{
			FocusController focusController = this.focusController;
			if (focusController != null)
			{
				focusController.BlurLastFocusedElement();
			}
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x0003A314 File Offset: 0x00038514
		public override void ValidateFocus()
		{
			bool justReceivedFocus = this.m_JustReceivedFocus;
			if (justReceivedFocus)
			{
				this.m_JustReceivedFocus = false;
				FocusController focusController = this.focusController;
				if (focusController != null)
				{
					focusController.SetFocusToLastFocusedElement();
				}
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x0003A348 File Offset: 0x00038548
		// (set) Token: 0x06000EC2 RID: 3778 RVA: 0x0003A360 File Offset: 0x00038560
		internal string name
		{
			get
			{
				return this.m_PanelName;
			}
			set
			{
				this.m_PanelName = value;
				this.CreateMarkers();
			}
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0003A374 File Offset: 0x00038574
		private void CreateMarkers()
		{
			bool flag = !string.IsNullOrEmpty(this.m_PanelName);
			if (flag)
			{
				this.m_MarkerBeforeUpdate = new ProfilerMarker("Panel.BeforeUpdate." + this.m_PanelName);
				this.m_MarkerUpdate = new ProfilerMarker("Panel.Update." + this.m_PanelName);
				this.m_MarkerLayout = new ProfilerMarker("Panel.Layout." + this.m_PanelName);
				this.m_MarkerBindings = new ProfilerMarker("Panel.Bindings." + this.m_PanelName);
				this.m_MarkerAnimations = new ProfilerMarker("Panel.Animations." + this.m_PanelName);
			}
			else
			{
				this.m_MarkerBeforeUpdate = new ProfilerMarker("Panel.BeforeUpdate");
				this.m_MarkerUpdate = new ProfilerMarker("Panel.Update");
				this.m_MarkerLayout = new ProfilerMarker("Panel.Layout");
				this.m_MarkerBindings = new ProfilerMarker("Panel.Bindings");
				this.m_MarkerAnimations = new ProfilerMarker("Panel.Animations");
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x0003A474 File Offset: 0x00038674
		private static TimeMsFunction TimeSinceStartup { get; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x0003A47B File Offset: 0x0003867B
		// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x0003A483 File Offset: 0x00038683
		public override int IMGUIContainersCount { get; set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x0003A48C File Offset: 0x0003868C
		public override IMGUIContainer rootIMGUIContainer { get; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x0003A494 File Offset: 0x00038694
		internal override uint version
		{
			get
			{
				return this.m_Version;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x0003A49C File Offset: 0x0003869C
		internal override uint hierarchyVersion
		{
			get
			{
				return this.m_HierarchyVersion;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x0003A4A4 File Offset: 0x000386A4
		internal override Shader standardShader
		{
			get
			{
				return this.m_StandardShader;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0003A4BC File Offset: 0x000386BC
		// (set) Token: 0x06000ECC RID: 3788 RVA: 0x0003A4D4 File Offset: 0x000386D4
		public override AtlasBase atlas
		{
			get
			{
				return this.m_Atlas;
			}
			set
			{
				bool flag = this.m_Atlas != value;
				if (flag)
				{
					AtlasBase atlas = this.m_Atlas;
					if (atlas != null)
					{
						atlas.InvokeRemovedFromPanel(this);
					}
					this.m_Atlas = value;
					base.InvokeAtlasChanged();
					AtlasBase atlas2 = this.m_Atlas;
					if (atlas2 != null)
					{
						atlas2.InvokeAssignedToPanel(this);
					}
				}
			}
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x0003A528 File Offset: 0x00038728
		public Panel(ScriptableObject ownerObject, ContextType contextType, EventDispatcher dispatcher)
		{
			this.ownerObject = ownerObject;
			this.contextType = contextType;
			this.dispatcher = dispatcher;
			this.repaintData = new RepaintData();
			this.cursorManager = new CursorManager();
			base.contextualMenuManager = null;
			this.m_VisualTreeUpdater = new VisualTreeUpdater(this);
			this.m_RootContainer = new VisualElement
			{
				name = VisualElementUtils.GetUniqueName("unity-panel-container"),
				viewDataKey = "PanelContainer",
				pickingMode = ((contextType == ContextType.Editor) ? PickingMode.Position : PickingMode.Ignore),
				eventCallbackCategories = int.MinValue
			};
			this.visualTree.SetPanel(this);
			this.focusController = new FocusController(new VisualElementFocusRing(this.visualTree, VisualElementFocusRing.DefaultFocusOrder.ChildOrder));
			this.styleAnimationSystem = new StylePropertyAnimationSystem();
			this.CreateMarkers();
			base.InvokeHierarchyChanged(this.visualTree, HierarchyChangeType.Add);
			this.atlas = new DynamicAtlas();
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x0003A634 File Offset: 0x00038834
		protected override void Dispose(bool disposing)
		{
			bool disposed = base.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					this.atlas = null;
					this.m_VisualTreeUpdater.Dispose();
				}
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0003A674 File Offset: 0x00038874
		public static long TimeSinceStartupMs()
		{
			TimeMsFunction timeSinceStartup = Panel.TimeSinceStartup;
			return (timeSinceStartup != null) ? timeSinceStartup() : Panel.DefaultTimeSinceStartupMs();
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x0003A69C File Offset: 0x0003889C
		internal static long DefaultTimeSinceStartupMs()
		{
			return (long)(Time.realtimeSinceStartup * 1000f);
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0003A6BC File Offset: 0x000388BC
		private static VisualElement PickAll(VisualElement root, Vector2 point, List<VisualElement> picked = null, bool includeIgnoredElement = false)
		{
			return Panel.PerformPick(root, point, picked, includeIgnoredElement);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0003A6DC File Offset: 0x000388DC
		private static VisualElement PerformPick(VisualElement root, Vector2 point, List<VisualElement> picked = null, bool includeIgnoredElement = false)
		{
			bool flag = root.resolvedStyle.display == DisplayStyle.None;
			VisualElement visualElement;
			if (flag)
			{
				visualElement = null;
			}
			else
			{
				bool flag2 = root.pickingMode == PickingMode.Ignore && root.hierarchy.childCount == 0 && !includeIgnoredElement;
				if (flag2)
				{
					visualElement = null;
				}
				else
				{
					bool flag3 = !root.worldBoundingBox.Contains(point);
					if (flag3)
					{
						visualElement = null;
					}
					else
					{
						Vector2 vector = root.WorldToLocal(point);
						bool flag4 = root.ContainsPoint(vector);
						bool flag5 = !flag4 && root.ShouldClip();
						if (flag5)
						{
							visualElement = null;
						}
						else
						{
							VisualElement visualElement2 = null;
							int childCount = root.hierarchy.childCount;
							for (int i = childCount - 1; i >= 0; i--)
							{
								VisualElement visualElement3 = root.hierarchy[i];
								VisualElement visualElement4 = Panel.PerformPick(visualElement3, point, picked, includeIgnoredElement);
								bool flag6 = visualElement2 == null && visualElement4 != null;
								if (flag6)
								{
									bool flag7 = picked == null;
									if (flag7)
									{
										return visualElement4;
									}
									visualElement2 = visualElement4;
								}
							}
							bool flag8 = root.visible && (root.pickingMode == PickingMode.Position || includeIgnoredElement) && flag4;
							if (flag8)
							{
								if (picked != null)
								{
									picked.Add(root);
								}
								bool flag9 = visualElement2 == null;
								if (flag9)
								{
									visualElement2 = root;
								}
							}
							visualElement = visualElement2;
						}
					}
				}
			}
			return visualElement;
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0003A838 File Offset: 0x00038A38
		public override VisualElement PickAll(Vector2 point, List<VisualElement> picked)
		{
			this.ValidateLayout();
			bool flag = picked != null;
			if (flag)
			{
				picked.Clear();
			}
			return Panel.PickAll(this.visualTree, point, picked, false);
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0003A870 File Offset: 0x00038A70
		public override VisualElement Pick(Vector2 point)
		{
			this.ValidateLayout();
			Vector2 vector;
			bool flag;
			VisualElement topElementUnderPointer = this.m_TopElementUnderPointers.GetTopElementUnderPointer(PointerId.mousePointerId, out vector, out flag);
			bool flag2 = !flag && Panel.<Pick>g__PixelOf|101_0(vector) == Panel.<Pick>g__PixelOf|101_0(point);
			VisualElement visualElement;
			if (flag2)
			{
				visualElement = topElementUnderPointer;
			}
			else
			{
				visualElement = Panel.PickAll(this.visualTree, point, null, false);
			}
			return visualElement;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0003A8D0 File Offset: 0x00038AD0
		public override void ValidateLayout()
		{
			bool flag = !this.m_ValidatingLayout;
			if (flag)
			{
				this.m_ValidatingLayout = true;
				this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.Styles);
				this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.Layout);
				this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.TransformClip);
				this.m_ValidatingLayout = false;
			}
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0003A922 File Offset: 0x00038B22
		public override void UpdateAnimations()
		{
			this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.Animation);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0003A932 File Offset: 0x00038B32
		public override void UpdateBindings()
		{
			this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.Bindings);
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0003A942 File Offset: 0x00038B42
		public override void ApplyStyles()
		{
			this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.Styles);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0003A954 File Offset: 0x00038B54
		private void UpdateForRepaint()
		{
			this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.ViewData);
			this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.Styles);
			this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.Layout);
			this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.TransformClip);
			this.m_VisualTreeUpdater.UpdateVisualTreePhase(VisualTreeUpdatePhase.Repaint);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0003A9A4 File Offset: 0x00038BA4
		public override void Repaint(Event e)
		{
			this.m_RepaintVersion = this.version;
			bool flag = this.contextType == ContextType.Editor;
			if (flag)
			{
				base.pixelsPerPoint = GUIUtility.pixelsPerPoint;
			}
			this.repaintData.repaintEvent = e;
			using (this.m_MarkerBeforeUpdate.Auto())
			{
				base.InvokeBeforeUpdate();
			}
			Action<Panel> action = Panel.beforeAnyRepaint;
			if (action != null)
			{
				action(this);
			}
			using (this.m_MarkerUpdate.Auto())
			{
				this.UpdateForRepaint();
			}
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x0003AA60 File Offset: 0x00038C60
		internal override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
			this.m_Version += 1U;
			this.m_VisualTreeUpdater.OnVersionChanged(ve, versionChangeType);
			bool flag = (versionChangeType & VersionChangeType.Hierarchy) == VersionChangeType.Hierarchy;
			if (flag)
			{
				this.m_HierarchyVersion += 1U;
			}
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x0003AAA4 File Offset: 0x00038CA4
		internal override IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase)
		{
			return this.m_VisualTreeUpdater.GetUpdater(phase);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0003AAD3 File Offset: 0x00038CD3
		[CompilerGenerated]
		internal static Vector2Int <Pick>g__PixelOf|101_0(Vector2 p)
		{
			return Vector2Int.FloorToInt(p);
		}

		// Token: 0x0400078A RID: 1930
		private VisualElement m_RootContainer;

		// Token: 0x0400078B RID: 1931
		private VisualTreeUpdater m_VisualTreeUpdater;

		// Token: 0x0400078C RID: 1932
		private IStylePropertyAnimationSystem m_StylePropertyAnimationSystem;

		// Token: 0x0400078D RID: 1933
		private string m_PanelName;

		// Token: 0x0400078E RID: 1934
		private uint m_Version = 0U;

		// Token: 0x0400078F RID: 1935
		private uint m_RepaintVersion = 0U;

		// Token: 0x04000790 RID: 1936
		private uint m_HierarchyVersion = 0U;

		// Token: 0x04000791 RID: 1937
		private ProfilerMarker m_MarkerBeforeUpdate;

		// Token: 0x04000792 RID: 1938
		private ProfilerMarker m_MarkerUpdate;

		// Token: 0x04000793 RID: 1939
		private ProfilerMarker m_MarkerLayout;

		// Token: 0x04000794 RID: 1940
		private ProfilerMarker m_MarkerBindings;

		// Token: 0x04000795 RID: 1941
		private ProfilerMarker m_MarkerAnimations;

		// Token: 0x04000796 RID: 1942
		private static ProfilerMarker s_MarkerPickAll = new ProfilerMarker("Panel.PickAll");

		// Token: 0x04000798 RID: 1944
		private TimerEventScheduler m_Scheduler;

		// Token: 0x040007A0 RID: 1952
		private bool m_JustReceivedFocus;

		// Token: 0x040007A4 RID: 1956
		private Shader m_StandardShader;

		// Token: 0x040007A5 RID: 1957
		private AtlasBase m_Atlas;

		// Token: 0x040007A6 RID: 1958
		private bool m_ValidatingLayout = false;

		// Token: 0x040007A7 RID: 1959
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<Panel> beforeAnyRepaint;
	}
}
