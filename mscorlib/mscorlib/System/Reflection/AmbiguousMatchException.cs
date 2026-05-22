using System;
using System.Runtime.Serialization;

namespace System.Reflection
{
	/// <summary>The exception that is thrown when binding to a member results in more than one member matching the binding criteria. This class cannot be inherited.</summary>
	// Token: 0x020005D9 RID: 1497
	[Serializable]
	public sealed class AmbiguousMatchException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AmbiguousMatchException" /> class with an empty message string and the root cause exception set to null.</summary>
		// Token: 0x06002CD9 RID: 11481 RVA: 0x000B09A7 File Offset: 0x000AEBA7
		public AmbiguousMatchException()
			: base("Ambiguous match found.")
		{
			base.HResult = -2147475171;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AmbiguousMatchException" /> class with its message string set to the given message and the root cause exception set to null.</summary>
		/// <param name="message">A string indicating the reason this exception was thrown. </param>
		// Token: 0x06002CDA RID: 11482 RVA: 0x000B09BF File Offset: 0x000AEBBF
		public AmbiguousMatchException(string message)
			: base(message)
		{
			base.HResult = -2147475171;
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x00018C00 File Offset: 0x00016E00
		internal AmbiguousMatchException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
