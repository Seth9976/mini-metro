using System;

namespace System.Linq
{
	// Token: 0x0200001F RID: 31
	internal abstract class CachingComparer<TElement>
	{
		// Token: 0x06000102 RID: 258
		internal abstract int Compare(TElement element, bool cacheLower);

		// Token: 0x06000103 RID: 259
		internal abstract void SetElement(TElement element);
	}
}
