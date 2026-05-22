using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000223 RID: 547
	internal static class IEnumerableExtensions
	{
		// Token: 0x06000DC6 RID: 3526 RVA: 0x00037AE4 File Offset: 0x00035CE4
		internal static bool HasValues(this IEnumerable<string> collection)
		{
			bool flag = collection == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				using (IEnumerator<string> enumerator = collection.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						return true;
					}
				}
				flag2 = false;
			}
			return flag2;
		}
	}
}
