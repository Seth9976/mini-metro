using System;

namespace System
{
	// Token: 0x02000101 RID: 257
	internal interface ISpanFormattable
	{
		// Token: 0x06000869 RID: 2153
		bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider);
	}
}
