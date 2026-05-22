using System;
using System.Collections.Generic;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B3 RID: 179
	public static class RaycasterManager
	{
		// Token: 0x060006DB RID: 1755 RVA: 0x0001A95C File Offset: 0x00018B5C
		internal static void AddRaycaster(BaseRaycaster baseRaycaster)
		{
			if (RaycasterManager.s_Raycasters.Contains(baseRaycaster))
			{
				return;
			}
			RaycasterManager.s_Raycasters.Add(baseRaycaster);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0001A977 File Offset: 0x00018B77
		public static List<BaseRaycaster> GetRaycasters()
		{
			return RaycasterManager.s_Raycasters;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0001A97E File Offset: 0x00018B7E
		internal static void RemoveRaycasters(BaseRaycaster baseRaycaster)
		{
			if (!RaycasterManager.s_Raycasters.Contains(baseRaycaster))
			{
				return;
			}
			RaycasterManager.s_Raycasters.Remove(baseRaycaster);
		}

		// Token: 0x04000314 RID: 788
		private static readonly List<BaseRaycaster> s_Raycasters = new List<BaseRaycaster>();
	}
}
