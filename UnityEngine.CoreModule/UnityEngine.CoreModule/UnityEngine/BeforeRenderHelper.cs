using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine
{
	// Token: 0x02000093 RID: 147
	internal static class BeforeRenderHelper
	{
		// Token: 0x06000201 RID: 513 RVA: 0x0000621C File Offset: 0x0000441C
		public static void Invoke()
		{
			List<BeforeRenderHelper.OrderBlock> list = BeforeRenderHelper.s_OrderBlocks;
			lock (list)
			{
				for (int i = 0; i < BeforeRenderHelper.s_OrderBlocks.Count; i++)
				{
					UnityAction callback = BeforeRenderHelper.s_OrderBlocks[i].callback;
					bool flag2 = callback != null;
					if (flag2)
					{
						callback();
					}
				}
			}
		}

		// Token: 0x040001B0 RID: 432
		private static List<BeforeRenderHelper.OrderBlock> s_OrderBlocks = new List<BeforeRenderHelper.OrderBlock>();

		// Token: 0x02000094 RID: 148
		private struct OrderBlock
		{
			// Token: 0x040001B1 RID: 433
			internal int order;

			// Token: 0x040001B2 RID: 434
			internal UnityAction callback;
		}
	}
}
