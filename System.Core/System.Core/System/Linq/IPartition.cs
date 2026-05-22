using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000025 RID: 37
	internal interface IPartition<TElement> : IIListProvider<TElement>, IEnumerable<TElement>, IEnumerable
	{
		// Token: 0x0600011C RID: 284
		TElement TryGetElementAt(int index, out bool found);

		// Token: 0x0600011D RID: 285
		TElement TryGetFirst(out bool found);
	}
}
