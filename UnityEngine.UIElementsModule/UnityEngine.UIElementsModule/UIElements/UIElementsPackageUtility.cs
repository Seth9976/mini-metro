using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000313 RID: 787
	internal static class UIElementsPackageUtility
	{
		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x0600167C RID: 5756 RVA: 0x000605FF File Offset: 0x0005E7FF
		// (set) Token: 0x0600167D RID: 5757 RVA: 0x00060606 File Offset: 0x0005E806
		internal static bool IsUIEPackageLoaded { get; private set; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x0600167E RID: 5758 RVA: 0x0006060E File Offset: 0x0005E80E
		// (set) Token: 0x0600167F RID: 5759 RVA: 0x00060615 File Offset: 0x0005E815
		internal static string EditorResourcesBasePath { get; private set; }

		// Token: 0x06001680 RID: 5760 RVA: 0x0006061D File Offset: 0x0005E81D
		static UIElementsPackageUtility()
		{
			UIElementsPackageUtility.Refresh();
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x00060626 File Offset: 0x0005E826
		internal static void Refresh()
		{
			UIElementsPackageUtility.EditorResourcesBasePath = "";
			UIElementsPackageUtility.IsUIEPackageLoaded = false;
		}
	}
}
