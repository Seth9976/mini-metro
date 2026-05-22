using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000154 RID: 340
	internal interface IValueTupleInternal : ITuple
	{
		// Token: 0x06000C32 RID: 3122
		int GetHashCode(IEqualityComparer comparer);

		// Token: 0x06000C33 RID: 3123
		string ToStringEnd();
	}
}
