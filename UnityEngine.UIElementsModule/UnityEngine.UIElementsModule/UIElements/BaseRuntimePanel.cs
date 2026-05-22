using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace UnityEngine.UIElements
{
	// Token: 0x02000251 RID: 593
	internal abstract class BaseRuntimePanel : Panel
	{
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x0003AADB File Offset: 0x00038CDB
		// (set) Token: 0x06000EE0 RID: 3808 RVA: 0x0003AAE4 File Offset: 0x00038CE4
		public GameObject selectableGameObject
		{
			get
			{
				return this.m_SelectableGameObject;
			}
			set
			{
				bool flag = this.m_SelectableGameObject != value;
				if (flag)
				{
					this.AssignPanelToComponents(null);
					this.m_SelectableGameObject = value;
					this.AssignPanelToComponents(this);
				}
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x0003AB1B File Offset: 0x00038D1B
		// (set) Token: 0x06000EE2 RID: 3810 RVA: 0x0003AB24 File Offset: 0x00038D24
		public float sortingPriority
		{
			get
			{
				return this.m_SortingPriority;
			}
			set
			{
				bool flag = !Mathf.Approximately(this.m_SortingPriority, value);
				if (flag)
				{
					this.m_SortingPriority = value;
					bool flag2 = this.contextType == ContextType.Player;
					if (flag2)
					{
						UIElementsRuntimeUtility.SetPanelOrderingDirty();
					}
				}
			}
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06000EE3 RID: 3811 RVA: 0x0003AB64 File Offset: 0x00038D64
		// (remove) Token: 0x06000EE4 RID: 3812 RVA: 0x0003AB9C File Offset: 0x00038D9C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action destroyed;

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0003ABD4 File Offset: 0x00038DD4
		protected BaseRuntimePanel(ScriptableObject ownerObject, EventDispatcher dispatcher = null)
			: base(ownerObject, ContextType.Player, dispatcher)
		{
			this.m_RuntimePanelCreationIndex = BaseRuntimePanel.s_CurrentRuntimePanelCounter++;
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0003AC30 File Offset: 0x00038E30
		protected override void Dispose(bool disposing)
		{
			bool disposed = base.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					Action action = this.destroyed;
					if (action != null)
					{
						action();
					}
				}
				base.Dispose(disposing);
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x0003AC6C File Offset: 0x00038E6C
		internal override Shader standardWorldSpaceShader
		{
			get
			{
				return this.m_StandardWorldSpaceShader;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x0003AC84 File Offset: 0x00038E84
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x0003AC9C File Offset: 0x00038E9C
		internal bool drawToCameras
		{
			get
			{
				return this.m_DrawToCameras;
			}
			set
			{
				bool flag = this.m_DrawToCameras != value;
				if (flag)
				{
					this.m_DrawToCameras = value;
					UIRRepaintUpdater uirrepaintUpdater = this.GetUpdater(VisualTreeUpdatePhase.Repaint) as UIRRepaintUpdater;
					if (uirrepaintUpdater != null)
					{
						uirrepaintUpdater.DestroyRenderChain();
					}
				}
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x0003ACDB File Offset: 0x00038EDB
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x0003ACE3 File Offset: 0x00038EE3
		internal int targetDisplay { get; set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x0003ACEC File Offset: 0x00038EEC
		internal int screenRenderingWidth
		{
			get
			{
				return BaseRuntimePanel.getScreenRenderingWidth(this.targetDisplay);
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x0003ACF9 File Offset: 0x00038EF9
		internal int screenRenderingHeight
		{
			get
			{
				return BaseRuntimePanel.getScreenRenderingHeight(this.targetDisplay);
			}
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0003AD08 File Offset: 0x00038F08
		internal static int getScreenRenderingHeight(int display)
		{
			return (display >= 0 && display < Display.displays.Length) ? Display.displays[display].renderingHeight : Screen.height;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0003AD3C File Offset: 0x00038F3C
		internal static int getScreenRenderingWidth(int display)
		{
			return (display >= 0 && display < Display.displays.Length) ? Display.displays[display].renderingWidth : Screen.width;
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0003AD70 File Offset: 0x00038F70
		public override void Repaint(Event e)
		{
			bool flag = this.targetTexture == null;
			if (flag)
			{
				RenderTexture active = RenderTexture.active;
				int num = ((active != null) ? active.width : this.screenRenderingWidth);
				int num2 = ((active != null) ? active.height : this.screenRenderingHeight);
				GL.Viewport(new Rect(0f, 0f, (float)num, (float)num2));
				base.Repaint(e);
			}
			else
			{
				Camera current = Camera.current;
				RenderTexture active2 = RenderTexture.active;
				Camera.SetupCurrent(null);
				RenderTexture.active = this.targetTexture;
				GL.Viewport(new Rect(0f, 0f, (float)this.targetTexture.width, (float)this.targetTexture.height));
				base.Repaint(e);
				Camera.SetupCurrent(current);
				RenderTexture.active = active2;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0003AE4E File Offset: 0x0003904E
		// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x0003AE56 File Offset: 0x00039056
		public Func<Vector2, Vector2> screenToPanelSpace
		{
			get
			{
				return this.m_ScreenToPanelSpace;
			}
			set
			{
				this.m_ScreenToPanelSpace = value ?? BaseRuntimePanel.DefaultScreenToPanelSpace;
			}
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0003AE68 File Offset: 0x00039068
		internal Vector2 ScreenToPanel(Vector2 screen)
		{
			return this.screenToPanelSpace(screen) / base.scale;
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0003AE94 File Offset: 0x00039094
		internal bool ScreenToPanel(Vector2 screenPosition, Vector2 screenDelta, out Vector2 panelPosition, out Vector2 panelDelta, bool allowOutside = false)
		{
			panelPosition = this.ScreenToPanel(screenPosition);
			bool flag = !allowOutside;
			Vector2 vector;
			if (flag)
			{
				Rect layout = this.visualTree.layout;
				bool flag2 = !layout.Contains(panelPosition);
				if (flag2)
				{
					panelDelta = screenDelta;
					return false;
				}
				vector = this.ScreenToPanel(screenPosition - screenDelta);
				bool flag3 = !layout.Contains(vector);
				if (flag3)
				{
					panelDelta = screenDelta;
					return true;
				}
			}
			else
			{
				vector = this.ScreenToPanel(screenPosition - screenDelta);
			}
			panelDelta = panelPosition - vector;
			return true;
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0003AF44 File Offset: 0x00039144
		private void AssignPanelToComponents(BaseRuntimePanel panel)
		{
			bool flag = this.selectableGameObject == null;
			if (!flag)
			{
				List<IRuntimePanelComponent> list = ObjectListPool<IRuntimePanelComponent>.Get();
				try
				{
					this.selectableGameObject.GetComponents<IRuntimePanelComponent>(list);
					foreach (IRuntimePanelComponent runtimePanelComponent in list)
					{
						runtimePanelComponent.panel = panel;
					}
				}
				finally
				{
					ObjectListPool<IRuntimePanelComponent>.Release(list);
				}
			}
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0003AFD8 File Offset: 0x000391D8
		internal void PointerLeavesPanel(int pointerId, Vector2 position)
		{
			base.ClearCachedElementUnderPointer(pointerId, null);
			base.CommitElementUnderPointers();
			PointerDeviceState.SavePointerPosition(pointerId, position, null, this.contextType);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0003AFFA File Offset: 0x000391FA
		internal void PointerEntersPanel(int pointerId, Vector2 position)
		{
			PointerDeviceState.SavePointerPosition(pointerId, position, this, this.contextType);
		}

		// Token: 0x040007A8 RID: 1960
		private GameObject m_SelectableGameObject;

		// Token: 0x040007A9 RID: 1961
		private static int s_CurrentRuntimePanelCounter = 0;

		// Token: 0x040007AA RID: 1962
		internal readonly int m_RuntimePanelCreationIndex;

		// Token: 0x040007AB RID: 1963
		private float m_SortingPriority = 0f;

		// Token: 0x040007AC RID: 1964
		internal int resolvedSortingIndex = 0;

		// Token: 0x040007AE RID: 1966
		private Shader m_StandardWorldSpaceShader;

		// Token: 0x040007AF RID: 1967
		private bool m_DrawToCameras;

		// Token: 0x040007B0 RID: 1968
		internal RenderTexture targetTexture = null;

		// Token: 0x040007B1 RID: 1969
		internal Matrix4x4 panelToWorld = Matrix4x4.identity;

		// Token: 0x040007B3 RID: 1971
		internal static readonly Func<Vector2, Vector2> DefaultScreenToPanelSpace = (Vector2 p) => p;

		// Token: 0x040007B4 RID: 1972
		private Func<Vector2, Vector2> m_ScreenToPanelSpace = BaseRuntimePanel.DefaultScreenToPanelSpace;
	}
}
