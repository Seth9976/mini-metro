using System;

namespace System.Reflection
{
	// Token: 0x02000626 RID: 1574
	[Flags]
	[Serializable]
	internal enum PInvokeAttributes
	{
		// Token: 0x040018D4 RID: 6356
		NoMangle = 1,
		// Token: 0x040018D5 RID: 6357
		CharSetMask = 6,
		// Token: 0x040018D6 RID: 6358
		CharSetNotSpec = 0,
		// Token: 0x040018D7 RID: 6359
		CharSetAnsi = 2,
		// Token: 0x040018D8 RID: 6360
		CharSetUnicode = 4,
		// Token: 0x040018D9 RID: 6361
		CharSetAuto = 6,
		// Token: 0x040018DA RID: 6362
		BestFitUseAssem = 0,
		// Token: 0x040018DB RID: 6363
		BestFitEnabled = 16,
		// Token: 0x040018DC RID: 6364
		BestFitDisabled = 32,
		// Token: 0x040018DD RID: 6365
		BestFitMask = 48,
		// Token: 0x040018DE RID: 6366
		ThrowOnUnmappableCharUseAssem = 0,
		// Token: 0x040018DF RID: 6367
		ThrowOnUnmappableCharEnabled = 4096,
		// Token: 0x040018E0 RID: 6368
		ThrowOnUnmappableCharDisabled = 8192,
		// Token: 0x040018E1 RID: 6369
		ThrowOnUnmappableCharMask = 12288,
		// Token: 0x040018E2 RID: 6370
		SupportsLastError = 64,
		// Token: 0x040018E3 RID: 6371
		CallConvMask = 1792,
		// Token: 0x040018E4 RID: 6372
		CallConvWinapi = 256,
		// Token: 0x040018E5 RID: 6373
		CallConvCdecl = 512,
		// Token: 0x040018E6 RID: 6374
		CallConvStdcall = 768,
		// Token: 0x040018E7 RID: 6375
		CallConvThiscall = 1024,
		// Token: 0x040018E8 RID: 6376
		CallConvFastcall = 1280,
		// Token: 0x040018E9 RID: 6377
		MaxValue = 65535
	}
}
