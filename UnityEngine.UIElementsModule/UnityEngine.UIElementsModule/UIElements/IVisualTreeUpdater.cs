using System;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200039C RID: 924
	internal interface IVisualTreeUpdater : IDisposable
	{
		// Token: 0x170005C8 RID: 1480
		// (set) Token: 0x060018BE RID: 6334
		BaseVisualElementPanel panel { set; }

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x060018BF RID: 6335
		ProfilerMarker profilerMarker { get; }

		// Token: 0x060018C0 RID: 6336
		void Update();

		// Token: 0x060018C1 RID: 6337
		void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType);
	}
}
