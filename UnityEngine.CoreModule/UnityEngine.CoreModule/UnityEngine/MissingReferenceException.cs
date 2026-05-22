using System;
using System.Runtime.Serialization;

namespace UnityEngine
{
	// Token: 0x02000130 RID: 304
	[Serializable]
	public class MissingReferenceException : SystemException
	{
		// Token: 0x06000663 RID: 1635 RVA: 0x000100F3 File Offset: 0x0000E2F3
		public MissingReferenceException()
			: base("A Unity Runtime error occurred!")
		{
			base.HResult = -2147467261;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001010E File Offset: 0x0000E30E
		public MissingReferenceException(string message)
			: base(message)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00010125 File Offset: 0x0000E325
		protected MissingReferenceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
