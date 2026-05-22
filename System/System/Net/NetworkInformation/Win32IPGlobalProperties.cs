using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200056F RID: 1391
	internal class Win32IPGlobalProperties : IPGlobalProperties
	{
		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x00096F46 File Offset: 0x00095146
		public override string DomainName
		{
			get
			{
				return Win32NetworkInterface.FixedInfo.DomainName;
			}
		}
	}
}
