using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000024 RID: 36
	internal interface IIListProvider<TElement> : IEnumerable<TElement>, IEnumerable
	{
		// Token: 0x06000119 RID: 281
		TElement[] ToArray();

		// Token: 0x0600011A RID: 282
		List<TElement> ToList();

		// Token: 0x0600011B RID: 283
		int GetCount(bool onlyIfCheap);
	}
}
