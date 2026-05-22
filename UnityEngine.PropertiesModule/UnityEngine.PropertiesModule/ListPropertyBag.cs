using System;
using System.Collections.Generic;

namespace Unity.Properties
{
	// Token: 0x0200001E RID: 30
	public class ListPropertyBag<TElement> : IndexedCollectionPropertyBag<List<TElement>, TElement>
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000025B6 File Offset: 0x000007B6
		protected override InstantiationKind InstantiationKind
		{
			get
			{
				return InstantiationKind.PropertyBagOverride;
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000027B5 File Offset: 0x000009B5
		protected override List<TElement> InstantiateWithCount(int count)
		{
			return new List<TElement>(count);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000027BD File Offset: 0x000009BD
		protected override List<TElement> Instantiate()
		{
			return new List<TElement>();
		}
	}
}
