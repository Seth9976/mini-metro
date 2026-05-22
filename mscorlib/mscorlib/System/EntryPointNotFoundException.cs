using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown when an attempt to load a class fails due to the absence of an entry method.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000D5 RID: 213
	[Serializable]
	public class EntryPointNotFoundException : TypeLoadException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.EntryPointNotFoundException" /> class.</summary>
		// Token: 0x0600074D RID: 1869 RVA: 0x0001E6DD File Offset: 0x0001C8DD
		public EntryPointNotFoundException()
			: base("Entry point was not found.")
		{
			base.HResult = -2146233053;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.EntryPointNotFoundException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		// Token: 0x0600074E RID: 1870 RVA: 0x0001E6F5 File Offset: 0x0001C8F5
		public EntryPointNotFoundException(string message)
			: base(message)
		{
			base.HResult = -2146233053;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.EntryPointNotFoundException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		/// <param name="inner">The exception that is the cause of the current exception. If the <paramref name="inner" /> parameter is not a null reference (Nothing in Visual Basic), the current exception is raised in a catch block that handles the inner exception. </param>
		// Token: 0x0600074F RID: 1871 RVA: 0x0001E709 File Offset: 0x0001C909
		public EntryPointNotFoundException(string message, Exception inner)
			: base(message, inner)
		{
			base.HResult = -2146233053;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.EntryPointNotFoundException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		// Token: 0x06000750 RID: 1872 RVA: 0x0001E2B6 File Offset: 0x0001C4B6
		protected EntryPointNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
