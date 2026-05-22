using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown for invalid casting or explicit conversion.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000106 RID: 262
	[Serializable]
	public class InvalidCastException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidCastException" /> class.</summary>
		// Token: 0x060008CC RID: 2252 RVA: 0x00027B9A File Offset: 0x00025D9A
		public InvalidCastException()
			: base("Specified cast is not valid.")
		{
			base.HResult = -2147467262;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidCastException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error. </param>
		// Token: 0x060008CD RID: 2253 RVA: 0x00027BB2 File Offset: 0x00025DB2
		public InvalidCastException(string message)
			: base(message)
		{
			base.HResult = -2147467262;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidCastException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		// Token: 0x060008CE RID: 2254 RVA: 0x00018C00 File Offset: 0x00016E00
		protected InvalidCastException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
