using System;
using System.Runtime.Serialization;
using System.Threading;

namespace System
{
	/// <summary>The exception that is thrown in a thread upon cancellation of an operation that the thread was executing.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000124 RID: 292
	[Serializable]
	public class OperationCanceledException : SystemException
	{
		/// <summary>Gets a token associated with the operation that was canceled.</summary>
		/// <returns>A token associated with the operation that was canceled, or a default token.</returns>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x0002DFB3 File Offset: 0x0002C1B3
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x0002DFBB File Offset: 0x0002C1BB
		public CancellationToken CancellationToken
		{
			get
			{
				return this._cancellationToken;
			}
			private set
			{
				this._cancellationToken = value;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OperationCanceledException" /> class with a system-supplied error message.</summary>
		// Token: 0x060009DD RID: 2525 RVA: 0x0002DFC4 File Offset: 0x0002C1C4
		public OperationCanceledException()
			: base("The operation was canceled.")
		{
			base.HResult = -2146233029;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OperationCanceledException" /> class with a specified error message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		// Token: 0x060009DE RID: 2526 RVA: 0x0002DFDC File Offset: 0x0002C1DC
		public OperationCanceledException(string message)
			: base(message)
		{
			base.HResult = -2146233029;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OperationCanceledException" /> class with a specified error message and a cancellation token.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="token">A cancellation token associated with the operation that was canceled.</param>
		// Token: 0x060009DF RID: 2527 RVA: 0x0002DFF0 File Offset: 0x0002C1F0
		public OperationCanceledException(string message, CancellationToken token)
			: this(message)
		{
			this.CancellationToken = token;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OperationCanceledException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		// Token: 0x060009E0 RID: 2528 RVA: 0x00018C00 File Offset: 0x00016E00
		protected OperationCanceledException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x04000465 RID: 1125
		[NonSerialized]
		private CancellationToken _cancellationToken;
	}
}
