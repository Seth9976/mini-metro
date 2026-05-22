using System;
using System.Runtime.Serialization;

namespace System.Threading
{
	/// <summary>The exception that is thrown when a <see cref="T:System.Threading.Thread" /> is in an invalid <see cref="P:System.Threading.Thread.ThreadState" /> for the method call.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000214 RID: 532
	[Serializable]
	public class ThreadStateException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ThreadStateException" /> class with default properties.</summary>
		// Token: 0x06001399 RID: 5017 RVA: 0x000500AC File Offset: 0x0004E2AC
		public ThreadStateException()
			: base("Thread was in an invalid state for the operation being executed.")
		{
			base.HResult = -2146233056;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ThreadStateException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		// Token: 0x0600139A RID: 5018 RVA: 0x000500C4 File Offset: 0x0004E2C4
		public ThreadStateException(string message)
			: base(message)
		{
			base.HResult = -2146233056;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ThreadStateException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not null, the current exception is raised in a catch block that handles the inner exception. </param>
		// Token: 0x0600139B RID: 5019 RVA: 0x000500D8 File Offset: 0x0004E2D8
		public ThreadStateException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146233056;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ThreadStateException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown. </param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination. </param>
		// Token: 0x0600139C RID: 5020 RVA: 0x00018C00 File Offset: 0x00016E00
		protected ThreadStateException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
