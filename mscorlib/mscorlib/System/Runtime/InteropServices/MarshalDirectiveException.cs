using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	/// <summary>The exception that is thrown by the marshaler when it encounters a <see cref="T:System.Runtime.InteropServices.MarshalAsAttribute" /> it does not support.</summary>
	// Token: 0x0200051A RID: 1306
	[Serializable]
	public class MarshalDirectiveException : SystemException
	{
		/// <summary>Initializes a new instance of the MarshalDirectiveException class with default properties.</summary>
		// Token: 0x0600295E RID: 10590 RVA: 0x000A732F File Offset: 0x000A552F
		public MarshalDirectiveException()
			: base("Marshaling directives are invalid.")
		{
			base.HResult = -2146233035;
		}

		/// <summary>Initializes a new instance of the MarshalDirectiveException class with a specified error message.</summary>
		/// <param name="message">The error message that specifies the reason for the exception. </param>
		// Token: 0x0600295F RID: 10591 RVA: 0x000A7347 File Offset: 0x000A5547
		public MarshalDirectiveException(string message)
			: base(message)
		{
			base.HResult = -2146233035;
		}

		/// <summary>Initializes a new instance of the MarshalDirectiveException class from serialization data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is null. </exception>
		// Token: 0x06002960 RID: 10592 RVA: 0x00018C00 File Offset: 0x00016E00
		protected MarshalDirectiveException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
