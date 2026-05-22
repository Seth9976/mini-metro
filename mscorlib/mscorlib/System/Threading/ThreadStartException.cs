using System;
using System.Runtime.Serialization;

namespace System.Threading
{
	/// <summary>The exception that is thrown when a failure occurs in a managed thread after the underlying operating system thread has been started, but before the thread is ready to execute user code.</summary>
	// Token: 0x02000212 RID: 530
	[Serializable]
	public sealed class ThreadStartException : SystemException
	{
		// Token: 0x06001396 RID: 5014 RVA: 0x0005007B File Offset: 0x0004E27B
		internal ThreadStartException()
			: base("Thread failed to start.")
		{
			base.HResult = -2146233051;
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x00050093 File Offset: 0x0004E293
		internal ThreadStartException(Exception reason)
			: base("Thread failed to start.", reason)
		{
			base.HResult = -2146233051;
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x00018C00 File Offset: 0x00016E00
		private ThreadStartException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
