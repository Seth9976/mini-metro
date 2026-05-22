using System;
using System.Collections.Generic;

namespace UnityEngine.Pool
{
	// Token: 0x0200023F RID: 575
	internal static class PoolManager
	{
		// Token: 0x0600089E RID: 2206 RVA: 0x000141F7 File Offset: 0x000123F7
		public static void Register(IPool pool)
		{
			PoolManager.s_WeakPoolReferences.Add(new WeakReference<IPool>(pool));
		}

		// Token: 0x040005FE RID: 1534
		private static readonly List<WeakReference<IPool>> s_WeakPoolReferences = new List<WeakReference<IPool>>();
	}
}
