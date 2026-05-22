using System;
using System.Runtime.Serialization;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200012F RID: 303
	[RequiredByNativeCode]
	[Serializable]
	public class UnityException : SystemException
	{
		// Token: 0x06000660 RID: 1632 RVA: 0x000100F3 File Offset: 0x0000E2F3
		public UnityException()
			: base("A Unity Runtime error occurred!")
		{
			base.HResult = -2147467261;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001010E File Offset: 0x0000E30E
		public UnityException(string message)
			: base(message)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00010125 File Offset: 0x0000E325
		protected UnityException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
