using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown when an arithmetic, casting, or conversion operation in a checked context results in an overflow.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000125 RID: 293
	[Serializable]
	public class OverflowException : ArithmeticException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.OverflowException" /> class.</summary>
		// Token: 0x060009E1 RID: 2529 RVA: 0x0002E000 File Offset: 0x0002C200
		public OverflowException()
			: base("Arithmetic operation resulted in an overflow.")
		{
			base.HResult = -2146233066;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OverflowException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error. </param>
		// Token: 0x060009E2 RID: 2530 RVA: 0x0002E018 File Offset: 0x0002C218
		public OverflowException(string message)
			: base(message)
		{
			base.HResult = -2146233066;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OverflowException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not a null reference (Nothing in Visual Basic), the current exception is raised in a catch block that handles the inner exception. </param>
		// Token: 0x060009E3 RID: 2531 RVA: 0x0002E02C File Offset: 0x0002C22C
		public OverflowException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146233066;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OverflowException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		// Token: 0x060009E4 RID: 2532 RVA: 0x0001E26B File Offset: 0x0001C46B
		protected OverflowException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
