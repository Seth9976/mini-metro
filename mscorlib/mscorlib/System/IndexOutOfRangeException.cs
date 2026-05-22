using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown when an attempt is made to access an element of an array with an index that is outside the bounds of the array. This class cannot be inherited.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000102 RID: 258
	[Serializable]
	public sealed class IndexOutOfRangeException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IndexOutOfRangeException" /> class.</summary>
		// Token: 0x0600086A RID: 2154 RVA: 0x0002743A File Offset: 0x0002563A
		public IndexOutOfRangeException()
			: base("Index was outside the bounds of the array.")
		{
			base.HResult = -2146233080;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IndexOutOfRangeException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error. </param>
		// Token: 0x0600086B RID: 2155 RVA: 0x00027452 File Offset: 0x00025652
		public IndexOutOfRangeException(string message)
			: base(message)
		{
			base.HResult = -2146233080;
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00018C00 File Offset: 0x00016E00
		internal IndexOutOfRangeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
