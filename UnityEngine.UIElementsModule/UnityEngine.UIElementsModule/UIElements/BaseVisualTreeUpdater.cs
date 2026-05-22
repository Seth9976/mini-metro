using System;
using System.Diagnostics;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200039D RID: 925
	internal abstract class BaseVisualTreeUpdater : IVisualTreeUpdater, IDisposable
	{
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060018C2 RID: 6338 RVA: 0x00068B68 File Offset: 0x00066D68
		// (remove) Token: 0x060018C3 RID: 6339 RVA: 0x00068BA0 File Offset: 0x00066DA0
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<BaseVisualElementPanel> panelChanged;

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x00068BD8 File Offset: 0x00066DD8
		// (set) Token: 0x060018C5 RID: 6341 RVA: 0x00068BF0 File Offset: 0x00066DF0
		public BaseVisualElementPanel panel
		{
			get
			{
				return this.m_Panel;
			}
			set
			{
				this.m_Panel = value;
				bool flag = this.panelChanged != null;
				if (flag)
				{
					this.panelChanged(value);
				}
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x00068C20 File Offset: 0x00066E20
		public VisualElement visualTree
		{
			get
			{
				return this.panel.visualTree;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x060018C7 RID: 6343
		public abstract ProfilerMarker profilerMarker { get; }

		// Token: 0x060018C8 RID: 6344 RVA: 0x00068C3D File Offset: 0x00066E3D
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x00002F4A File Offset: 0x0000114A
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x060018CA RID: 6346
		public abstract void Update();

		// Token: 0x060018CB RID: 6347
		public abstract void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType);

		// Token: 0x04000C8B RID: 3211
		private BaseVisualElementPanel m_Panel;
	}
}
