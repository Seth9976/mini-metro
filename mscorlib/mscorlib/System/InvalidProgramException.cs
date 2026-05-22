using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown when a program contains invalid Microsoft intermediate language (MSIL) or metadata. Generally this indicates a bug in the compiler that generated the program.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000108 RID: 264
	[Serializable]
	public sealed class InvalidProgramException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidProgramException" /> class with default properties.</summary>
		// Token: 0x060008D3 RID: 2259 RVA: 0x00027C07 File Offset: 0x00025E07
		public InvalidProgramException()
			: base("Common Language Runtime detected an invalid program.")
		{
			base.HResult = -2146233030;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidProgramException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		// Token: 0x060008D4 RID: 2260 RVA: 0x00027C1F File Offset: 0x00025E1F
		public InvalidProgramException(string message)
			: base(message)
		{
			base.HResult = -2146233030;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00018C00 File Offset: 0x00016E00
		internal InvalidProgramException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
