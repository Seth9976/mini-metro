using System;

namespace System.Net
{
	// Token: 0x0200044B RID: 1099
	internal class SystemNetworkCredential : NetworkCredential
	{
		// Token: 0x06001CF7 RID: 7415 RVA: 0x00074341 File Offset: 0x00072541
		private SystemNetworkCredential()
			: base(string.Empty, string.Empty, string.Empty)
		{
		}

		// Token: 0x04001100 RID: 4352
		internal static readonly SystemNetworkCredential defaultCredential = new SystemNetworkCredential();
	}
}
