using System;

namespace System.IO
{
	// Token: 0x0200077C RID: 1916
	internal static class Error
	{
		// Token: 0x06003D9F RID: 15775 RVA: 0x000EACE0 File Offset: 0x000E8EE0
		internal static Exception GetStreamIsClosed()
		{
			return new ObjectDisposedException(null, "Cannot access a closed Stream.");
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x000EACED File Offset: 0x000E8EED
		internal static Exception GetEndOfFile()
		{
			return new EndOfStreamException("Unable to read beyond the end of the stream.");
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x000EACF9 File Offset: 0x000E8EF9
		internal static Exception GetReadNotSupported()
		{
			return new NotSupportedException("Stream does not support reading.");
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x000EAD05 File Offset: 0x000E8F05
		internal static Exception GetWriteNotSupported()
		{
			return new NotSupportedException("Stream does not support writing.");
		}
	}
}
