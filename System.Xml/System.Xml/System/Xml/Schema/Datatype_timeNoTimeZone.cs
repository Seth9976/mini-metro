using System;

namespace System.Xml.Schema
{
	// Token: 0x020001ED RID: 493
	internal class Datatype_timeNoTimeZone : Datatype_dateTimeBase
	{
		// Token: 0x06001867 RID: 6247 RVA: 0x000889AB File Offset: 0x00086BAB
		internal Datatype_timeNoTimeZone()
			: base(XsdDateTimeFlags.XdrTimeNoTz)
		{
		}
	}
}
