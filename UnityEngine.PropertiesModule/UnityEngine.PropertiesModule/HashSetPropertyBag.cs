using System;
using System.Collections.Generic;

namespace Unity.Properties
{
	// Token: 0x02000015 RID: 21
	public class HashSetPropertyBag<TElement> : SetPropertyBagBase<HashSet<TElement>, TElement>
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000025B6 File Offset: 0x000007B6
		protected override InstantiationKind InstantiationKind
		{
			get
			{
				return InstantiationKind.PropertyBagOverride;
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002674 File Offset: 0x00000874
		protected override HashSet<TElement> Instantiate()
		{
			return new HashSet<TElement>();
		}
	}
}
