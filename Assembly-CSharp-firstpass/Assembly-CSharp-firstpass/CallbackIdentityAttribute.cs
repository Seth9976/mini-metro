using System;

namespace Steamworks
{
	// Token: 0x0200017C RID: 380
	[AttributeUsage(AttributeTargets.Struct, AllowMultiple = false)]
	internal class CallbackIdentityAttribute : Attribute
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x0000CDFB File Offset: 0x0000AFFB
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x0000CE03 File Offset: 0x0000B003
		public int Identity { get; set; }

		// Token: 0x060008B8 RID: 2232 RVA: 0x0000CE0C File Offset: 0x0000B00C
		public CallbackIdentityAttribute(int callbackNum)
		{
			this.Identity = callbackNum;
		}
	}
}
