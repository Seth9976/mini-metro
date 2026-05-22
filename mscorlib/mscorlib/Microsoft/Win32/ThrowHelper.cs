using System;
using System.Security;

namespace Microsoft.Win32
{
	// Token: 0x02000084 RID: 132
	internal static class ThrowHelper
	{
		// Token: 0x0600029F RID: 671 RVA: 0x00010FC5 File Offset: 0x0000F1C5
		internal static void ThrowArgumentException(string msg)
		{
			throw new ArgumentException(msg);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00010FCD File Offset: 0x0000F1CD
		internal static void ThrowArgumentException(string msg, string argument)
		{
			throw new ArgumentException(msg, argument);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00010FD6 File Offset: 0x0000F1D6
		internal static void ThrowArgumentNullException(string argument)
		{
			throw new ArgumentNullException(argument);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00010FDE File Offset: 0x0000F1DE
		internal static void ThrowSecurityException(string msg)
		{
			throw new SecurityException(msg);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00010FE6 File Offset: 0x0000F1E6
		internal static void ThrowUnauthorizedAccessException(string msg)
		{
			throw new UnauthorizedAccessException(msg);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00010FEE File Offset: 0x0000F1EE
		internal static void ThrowObjectDisposedException(string objectName, string msg)
		{
			throw new ObjectDisposedException(objectName, msg);
		}
	}
}
