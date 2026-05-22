using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x020003E2 RID: 994
	internal class CallbackClosure
	{
		// Token: 0x0600199B RID: 6555 RVA: 0x00066C62 File Offset: 0x00064E62
		internal CallbackClosure(ExecutionContext context, AsyncCallback callback)
		{
			if (callback != null)
			{
				this._savedCallback = callback;
				this._savedContext = context;
			}
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x00066C7B File Offset: 0x00064E7B
		internal bool IsCompatible(AsyncCallback callback)
		{
			return callback != null && this._savedCallback != null && object.Equals(this._savedCallback, callback);
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x0600199D RID: 6557 RVA: 0x00066C9B File Offset: 0x00064E9B
		internal AsyncCallback AsyncCallback
		{
			get
			{
				return this._savedCallback;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x00066CA3 File Offset: 0x00064EA3
		internal ExecutionContext Context
		{
			get
			{
				return this._savedContext;
			}
		}

		// Token: 0x04000E8E RID: 3726
		private AsyncCallback _savedCallback;

		// Token: 0x04000E8F RID: 3727
		private ExecutionContext _savedContext;
	}
}
