using System;
using System.Runtime.Serialization;

namespace System.Net
{
	// Token: 0x02000460 RID: 1120
	internal class InternalException : SystemException
	{
		// Token: 0x06001D3F RID: 7487 RVA: 0x00075057 File Offset: 0x00073257
		internal InternalException()
		{
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x00037F85 File Offset: 0x00036185
		internal InternalException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
