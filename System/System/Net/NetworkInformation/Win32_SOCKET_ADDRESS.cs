using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000583 RID: 1411
	internal struct Win32_SOCKET_ADDRESS
	{
		// Token: 0x0600259D RID: 9629 RVA: 0x000972C4 File Offset: 0x000954C4
		public IPAddress GetIPAddress()
		{
			Win32_SOCKADDR win32_SOCKADDR = (Win32_SOCKADDR)Marshal.PtrToStructure(this.Sockaddr, typeof(Win32_SOCKADDR));
			byte[] array;
			if (win32_SOCKADDR.AddressFamily == 23)
			{
				array = new byte[16];
				Array.Copy(win32_SOCKADDR.AddressData, 6, array, 0, 16);
			}
			else
			{
				array = new byte[4];
				Array.Copy(win32_SOCKADDR.AddressData, 2, array, 0, 4);
			}
			return new IPAddress(array);
		}

		// Token: 0x0400187D RID: 6269
		public IntPtr Sockaddr;

		// Token: 0x0400187E RID: 6270
		public int SockaddrLength;
	}
}
