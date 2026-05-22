using System;
using System.Runtime.Serialization;

namespace System
{
	/// <summary>The exception that is thrown when an object appears more than once in an array of synchronization objects.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000D4 RID: 212
	[Serializable]
	public class DuplicateWaitObjectException : ArgumentException
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0001E6A7 File Offset: 0x0001C8A7
		private static string DuplicateWaitObjectMessage
		{
			get
			{
				if (DuplicateWaitObjectException.s_duplicateWaitObjectMessage == null)
				{
					DuplicateWaitObjectException.s_duplicateWaitObjectMessage = "Duplicate objects in argument.";
				}
				return DuplicateWaitObjectException.s_duplicateWaitObjectMessage;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DuplicateWaitObjectException" /> class.</summary>
		// Token: 0x0600074B RID: 1867 RVA: 0x0001E6C5 File Offset: 0x0001C8C5
		public DuplicateWaitObjectException()
			: base(DuplicateWaitObjectException.DuplicateWaitObjectMessage)
		{
			base.HResult = -2146233047;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DuplicateWaitObjectException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		// Token: 0x0600074C RID: 1868 RVA: 0x0001918E File Offset: 0x0001738E
		protected DuplicateWaitObjectException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0400032F RID: 815
		private static volatile string s_duplicateWaitObjectMessage;
	}
}
