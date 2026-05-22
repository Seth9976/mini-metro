using System;

namespace System.Net
{
	// Token: 0x020003F2 RID: 1010
	internal static class TcpValidationHelpers
	{
		// Token: 0x060019FA RID: 6650 RVA: 0x00068D7F File Offset: 0x00066F7F
		public static bool ValidatePortNumber(int port)
		{
			return port >= 0 && port <= 65535;
		}
	}
}
