using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000394 RID: 916
	internal static class StyleCache
	{
		// Token: 0x0600188B RID: 6283 RVA: 0x00067B1C File Offset: 0x00065D1C
		public static bool TryGetValue(long hash, out ComputedStyle data)
		{
			return StyleCache.s_ComputedStyleCache.TryGetValue(hash, out data);
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x00067B3A File Offset: 0x00065D3A
		public static void SetValue(long hash, ref ComputedStyle data)
		{
			StyleCache.s_ComputedStyleCache[hash] = data;
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x00067B50 File Offset: 0x00065D50
		public static bool TryGetValue(int hash, out StyleVariableContext data)
		{
			return StyleCache.s_StyleVariableContextCache.TryGetValue(hash, out data);
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x00067B6E File Offset: 0x00065D6E
		public static void SetValue(int hash, StyleVariableContext data)
		{
			StyleCache.s_StyleVariableContextCache[hash] = data;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x00067B80 File Offset: 0x00065D80
		public static bool TryGetValue(int hash, out ComputedTransitionProperty[] data)
		{
			return StyleCache.s_ComputedTransitionsCache.TryGetValue(hash, out data);
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x00067B9E File Offset: 0x00065D9E
		public static void SetValue(int hash, ComputedTransitionProperty[] data)
		{
			StyleCache.s_ComputedTransitionsCache[hash] = data;
		}

		// Token: 0x04000C63 RID: 3171
		private static Dictionary<long, ComputedStyle> s_ComputedStyleCache = new Dictionary<long, ComputedStyle>();

		// Token: 0x04000C64 RID: 3172
		private static Dictionary<int, StyleVariableContext> s_StyleVariableContextCache = new Dictionary<int, StyleVariableContext>();

		// Token: 0x04000C65 RID: 3173
		private static Dictionary<int, ComputedTransitionProperty[]> s_ComputedTransitionsCache = new Dictionary<int, ComputedTransitionProperty[]>();
	}
}
