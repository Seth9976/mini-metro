using System;
using System.Collections;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000505 RID: 1285
	internal sealed class SerObjectInfoInit
	{
		// Token: 0x0400150C RID: 5388
		internal Hashtable seenBeforeTable = new Hashtable();

		// Token: 0x0400150D RID: 5389
		internal int objectInfoIdCount = 1;

		// Token: 0x0400150E RID: 5390
		internal SerStack oiPool = new SerStack("SerObjectInfo Pool");
	}
}
