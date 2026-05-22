using System;

namespace System.Buffers
{
	// Token: 0x0200076A RID: 1898
	// (Invoke) Token: 0x06003D53 RID: 15699
	public delegate void SpanAction<T, in TArg>(Span<T> span, TArg arg);
}
