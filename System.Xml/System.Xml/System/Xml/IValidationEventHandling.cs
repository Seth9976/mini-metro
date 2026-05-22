using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000025 RID: 37
	internal interface IValidationEventHandling
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000CB RID: 203
		object EventHandler { get; }

		// Token: 0x060000CC RID: 204
		void SendEvent(Exception exception, XmlSeverityType severity);
	}
}
