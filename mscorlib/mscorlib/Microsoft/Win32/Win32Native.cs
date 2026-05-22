using System;

namespace Microsoft.Win32
{
	// Token: 0x02000085 RID: 133
	internal static class Win32Native
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x00010FF7 File Offset: 0x0000F1F7
		public static string GetMessage(int hr)
		{
			return "Error " + hr.ToString();
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0001100A File Offset: 0x0000F20A
		public static int MakeHRFromErrorCode(int errorCode)
		{
			return -2147024896 | errorCode;
		}
	}
}
