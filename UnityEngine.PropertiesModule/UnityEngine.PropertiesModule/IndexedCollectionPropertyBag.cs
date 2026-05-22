using System;
using System.Collections.Generic;

namespace Unity.Properties
{
	// Token: 0x02000016 RID: 22
	public class IndexedCollectionPropertyBag<TList, TElement> : PropertyBag<TList>, IPropertyBag<TList>, IPropertyBag, IConstructorWithCount<TList>, IConstructor where TList : IList<TElement>
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00002684 File Offset: 0x00000884
		TList IConstructorWithCount<TList>.InstantiateWithCount(int count)
		{
			return this.InstantiateWithCount(count);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000026A0 File Offset: 0x000008A0
		protected virtual TList InstantiateWithCount(int count)
		{
			return default(TList);
		}

		// Token: 0x04000013 RID: 19
		private readonly IndexedCollectionPropertyBag<TList, TElement>.ListElementProperty m_Property = new IndexedCollectionPropertyBag<TList, TElement>.ListElementProperty();

		// Token: 0x02000017 RID: 23
		private class ListElementProperty : Property<TList, TElement>
		{
			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000039 RID: 57 RVA: 0x000026CF File Offset: 0x000008CF
			public int Index
			{
				get
				{
					return this.m_Index;
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x0600003A RID: 58 RVA: 0x000026D8 File Offset: 0x000008D8
			public override string Name
			{
				get
				{
					return this.Index.ToString();
				}
			}

			// Token: 0x04000014 RID: 20
			internal int m_Index;
		}
	}
}
