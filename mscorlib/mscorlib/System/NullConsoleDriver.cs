using System;

namespace System
{
	// Token: 0x020001C9 RID: 457
	internal class NullConsoleDriver : IConsoleDriver
	{
		// Token: 0x060011A5 RID: 4517 RVA: 0x0004839C File Offset: 0x0004659C
		public ConsoleKeyInfo ReadKey(bool intercept)
		{
			return NullConsoleDriver.EmptyConsoleKeyInfo;
		}

		// Token: 0x0400078B RID: 1931
		private static readonly ConsoleKeyInfo EmptyConsoleKeyInfo = new ConsoleKeyInfo('\0', (ConsoleKey)0, false, false, false);
	}
}
