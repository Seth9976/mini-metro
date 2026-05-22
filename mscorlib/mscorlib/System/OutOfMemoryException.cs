using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown when there is not enough memory to continue the execution of a program.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200016E RID: 366
	[Serializable]
	public class OutOfMemoryException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.OutOfMemoryException" /> class.</summary>
		// Token: 0x06000D11 RID: 3345 RVA: 0x00038058 File Offset: 0x00036258
		public OutOfMemoryException()
			: base("Insufficient memory to continue the execution of the program.")
		{
			base.HResult = -2147024882;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OutOfMemoryException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error. </param>
		// Token: 0x06000D12 RID: 3346 RVA: 0x00038070 File Offset: 0x00036270
		public OutOfMemoryException(string message)
			: base(message)
		{
			base.HResult = -2147024882;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OutOfMemoryException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not a null reference (Nothing in Visual Basic), the current exception is raised in a catch block that handles the inner exception. </param>
		// Token: 0x06000D13 RID: 3347 RVA: 0x00038084 File Offset: 0x00036284
		public OutOfMemoryException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2147024882;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OutOfMemoryException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		// Token: 0x06000D14 RID: 3348 RVA: 0x00018C00 File Offset: 0x00016E00
		protected OutOfMemoryException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
