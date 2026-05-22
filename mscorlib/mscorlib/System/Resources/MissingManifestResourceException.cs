using System;
using System.Runtime.Serialization;

namespace System.Resources
{
	/// <summary>The exception that is thrown if the main assembly does not contain the resources for the neutral culture, and an appropriate satellite assembly is missing.</summary>
	// Token: 0x020005BB RID: 1467
	[Serializable]
	public class MissingManifestResourceException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.MissingManifestResourceException" /> class with default properties.</summary>
		// Token: 0x06002C10 RID: 11280 RVA: 0x000ABE83 File Offset: 0x000AA083
		public MissingManifestResourceException()
			: base("Unable to find manifest resource.")
		{
			base.HResult = -2146233038;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.MissingManifestResourceException" /> class with the specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		// Token: 0x06002C11 RID: 11281 RVA: 0x000ABE9B File Offset: 0x000AA09B
		public MissingManifestResourceException(string message)
			: base(message)
		{
			base.HResult = -2146233038;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.MissingManifestResourceException" /> class from serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination of the exception. </param>
		// Token: 0x06002C12 RID: 11282 RVA: 0x00018C00 File Offset: 0x00016E00
		protected MissingManifestResourceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
