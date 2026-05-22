using System;

namespace Mono.Btls
{
	// Token: 0x020000B3 RID: 179
	internal class MonoBtlsException : Exception
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x0000AD62 File Offset: 0x00008F62
		public MonoBtlsException()
		{
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000AD6A File Offset: 0x00008F6A
		public MonoBtlsException(MonoBtlsSslError error)
			: base(error.ToString())
		{
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000AD7F File Offset: 0x00008F7F
		public MonoBtlsException(string message)
			: base(message)
		{
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000AD88 File Offset: 0x00008F88
		public MonoBtlsException(string format, params object[] args)
			: base(string.Format(format, args))
		{
		}
	}
}
