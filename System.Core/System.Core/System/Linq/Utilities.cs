using System;

namespace System.Linq
{
	// Token: 0x02000029 RID: 41
	internal static class Utilities
	{
		// Token: 0x06000134 RID: 308 RVA: 0x0000769A File Offset: 0x0000589A
		public static Func<TSource, bool> CombinePredicates<TSource>(Func<TSource, bool> predicate1, Func<TSource, bool> predicate2)
		{
			return (TSource x) => predicate1(x) && predicate2(x);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000076BA File Offset: 0x000058BA
		public static Func<TSource, TResult> CombineSelectors<TSource, TMiddle, TResult>(Func<TSource, TMiddle> selector1, Func<TMiddle, TResult> selector2)
		{
			return (TSource x) => selector2(selector1(x));
		}
	}
}
