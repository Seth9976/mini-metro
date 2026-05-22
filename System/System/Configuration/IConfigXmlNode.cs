using System;

namespace System.Configuration
{
	// Token: 0x02000140 RID: 320
	internal interface IConfigXmlNode
	{
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000676 RID: 1654
		string Filename { get; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000677 RID: 1655
		int LineNumber { get; }
	}
}
