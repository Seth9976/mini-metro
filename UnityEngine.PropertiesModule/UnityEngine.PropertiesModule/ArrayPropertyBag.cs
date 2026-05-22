using System;

namespace Unity.Properties
{
	// Token: 0x02000012 RID: 18
	public sealed class ArrayPropertyBag<TElement> : IndexedCollectionPropertyBag<TElement[], TElement>
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000025B6 File Offset: 0x000007B6
		protected override InstantiationKind InstantiationKind
		{
			get
			{
				return InstantiationKind.PropertyBagOverride;
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000025B9 File Offset: 0x000007B9
		protected override TElement[] InstantiateWithCount(int count)
		{
			return new TElement[count];
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000025C1 File Offset: 0x000007C1
		protected override TElement[] Instantiate()
		{
			return Array.Empty<TElement>();
		}
	}
}
