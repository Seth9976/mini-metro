using System;
using System.Runtime.Serialization;

namespace System.Reflection
{
	/// <summary>The exception that is thrown when the number of parameters for an invocation does not match the number expected. This class cannot be inherited.</summary>
	// Token: 0x0200061C RID: 1564
	[Serializable]
	public sealed class TargetParameterCountException : ApplicationException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.TargetParameterCountException" /> class with an empty message string and the root cause of the exception.</summary>
		// Token: 0x06002E7C RID: 11900 RVA: 0x000B2046 File Offset: 0x000B0246
		public TargetParameterCountException()
			: base("Number of parameters specified does not match the expected number.")
		{
			base.HResult = -2147352562;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.TargetParameterCountException" /> class with its message string set to the given message and the root cause exception.</summary>
		/// <param name="message">A String describing the reason this exception was thrown. </param>
		// Token: 0x06002E7D RID: 11901 RVA: 0x000B205E File Offset: 0x000B025E
		public TargetParameterCountException(string message)
			: base(message)
		{
			base.HResult = -2147352562;
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x0005013F File Offset: 0x0004E33F
		internal TargetParameterCountException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
