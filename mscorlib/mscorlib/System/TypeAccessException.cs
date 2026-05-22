using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown when a method attempts to use a type that it does not have access to.</summary>
	// Token: 0x0200014B RID: 331
	[Serializable]
	public class TypeAccessException : TypeLoadException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.TypeAccessException" /> class with a system-supplied message that describes the error.</summary>
		// Token: 0x06000BC4 RID: 3012 RVA: 0x00033293 File Offset: 0x00031493
		public TypeAccessException()
			: base("Attempt to access the type failed.")
		{
			base.HResult = -2146233021;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.TypeAccessException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		// Token: 0x06000BC5 RID: 3013 RVA: 0x0001E2B6 File Offset: 0x0001C4B6
		protected TypeAccessException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
