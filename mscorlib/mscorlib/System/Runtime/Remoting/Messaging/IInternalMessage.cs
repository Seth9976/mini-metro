using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000492 RID: 1170
	internal interface IInternalMessage
	{
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060025DE RID: 9694
		// (set) Token: 0x060025DF RID: 9695
		Identity TargetIdentity { get; set; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x060025E0 RID: 9696
		// (set) Token: 0x060025E1 RID: 9697
		string Uri { get; set; }

		// Token: 0x060025E2 RID: 9698
		bool HasProperties();
	}
}
