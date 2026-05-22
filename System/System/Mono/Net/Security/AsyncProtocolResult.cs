using System;
using System.Runtime.ExceptionServices;

namespace Mono.Net.Security
{
	// Token: 0x0200006E RID: 110
	internal class AsyncProtocolResult
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00004F78 File Offset: 0x00003178
		public int UserResult { get; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00004F80 File Offset: 0x00003180
		public ExceptionDispatchInfo Error { get; }

		// Token: 0x06000136 RID: 310 RVA: 0x00004F88 File Offset: 0x00003188
		public AsyncProtocolResult(int result)
		{
			this.UserResult = result;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00004F97 File Offset: 0x00003197
		public AsyncProtocolResult(ExceptionDispatchInfo error)
		{
			this.Error = error;
		}
	}
}
