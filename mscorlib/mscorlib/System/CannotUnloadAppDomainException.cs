using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown when an attempt to unload an application domain fails.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000169 RID: 361
	[Serializable]
	public class CannotUnloadAppDomainException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CannotUnloadAppDomainException" /> class.</summary>
		// Token: 0x06000CFB RID: 3323 RVA: 0x00037CB4 File Offset: 0x00035EB4
		public CannotUnloadAppDomainException()
			: base("Attempt to unload the AppDomain failed.")
		{
			base.HResult = -2146234347;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CannotUnloadAppDomainException" /> class with a specified error message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error. </param>
		// Token: 0x06000CFC RID: 3324 RVA: 0x00037CCC File Offset: 0x00035ECC
		public CannotUnloadAppDomainException(string message)
			: base(message)
		{
			base.HResult = -2146234347;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CannotUnloadAppDomainException" /> class from serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		// Token: 0x06000CFD RID: 3325 RVA: 0x00018C00 File Offset: 0x00016E00
		protected CannotUnloadAppDomainException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
