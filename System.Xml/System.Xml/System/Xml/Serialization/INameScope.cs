using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000125 RID: 293
	internal interface INameScope
	{
		// Token: 0x170003DF RID: 991
		object this[string name, string ns] { get; set; }
	}
}
