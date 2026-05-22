using System;
using System.Runtime.CompilerServices;
using System.Security.Util;
using System.Threading;

namespace System
{
	// Token: 0x0200019D RID: 413
	internal sealed class SharedStatics
	{
		// Token: 0x06000F89 RID: 3977 RVA: 0x00003C4D File Offset: 0x00001E4D
		private SharedStatics()
		{
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00042550 File Offset: 0x00040750
		public static Tokenizer.StringMaker GetSharedStringMaker()
		{
			Tokenizer.StringMaker stringMaker = null;
			bool flag = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				Monitor.Enter(SharedStatics._sharedStatics, ref flag);
				if (SharedStatics._sharedStatics._maker != null)
				{
					stringMaker = SharedStatics._sharedStatics._maker;
					SharedStatics._sharedStatics._maker = null;
				}
			}
			finally
			{
				if (flag)
				{
					Monitor.Exit(SharedStatics._sharedStatics);
				}
			}
			if (stringMaker == null)
			{
				stringMaker = new Tokenizer.StringMaker();
			}
			return stringMaker;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x000425C0 File Offset: 0x000407C0
		public static void ReleaseSharedStringMaker(ref Tokenizer.StringMaker maker)
		{
			bool flag = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				Monitor.Enter(SharedStatics._sharedStatics, ref flag);
				SharedStatics._sharedStatics._maker = maker;
				maker = null;
			}
			finally
			{
				if (flag)
				{
					Monitor.Exit(SharedStatics._sharedStatics);
				}
			}
		}

		// Token: 0x0400065B RID: 1627
		private static readonly SharedStatics _sharedStatics = new SharedStatics();

		// Token: 0x0400065C RID: 1628
		private Tokenizer.StringMaker _maker;
	}
}
