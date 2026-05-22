using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	/// <summary>The exception that is thrown when a call is made to the <see cref="M:System.Threading.Thread.Abort(System.Object)" /> method. This class cannot be inherited.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000251 RID: 593
	[ComVisible(true)]
	[Serializable]
	public sealed class ThreadAbortException : SystemException
	{
		// Token: 0x060015EC RID: 5612 RVA: 0x000562FE File Offset: 0x000544FE
		private ThreadAbortException()
			: base(Exception.GetMessageFromNativeResources(Exception.ExceptionMessageKind.ThreadAbort))
		{
			base.SetErrorCode(-2146233040);
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x00018C00 File Offset: 0x00016E00
		internal ThreadAbortException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Gets an object that contains application-specific information related to the thread abort.</summary>
		/// <returns>An object containing application-specific information.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x00056317 File Offset: 0x00054517
		public object ExceptionState
		{
			get
			{
				return Thread.CurrentThread.AbortReason;
			}
		}
	}
}
