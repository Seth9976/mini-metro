using System;

namespace System.Xml
{
	// Token: 0x02000026 RID: 38
	internal abstract class IncrementalReadDecoder
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CD RID: 205
		internal abstract int DecodedCount { get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000CE RID: 206
		internal abstract bool IsFull { get; }

		// Token: 0x060000CF RID: 207
		internal abstract void SetNextOutputBuffer(Array array, int offset, int len);

		// Token: 0x060000D0 RID: 208
		internal abstract int Decode(char[] chars, int startPos, int len);

		// Token: 0x060000D1 RID: 209
		internal abstract int Decode(string str, int startPos, int len);

		// Token: 0x060000D2 RID: 210
		internal abstract void Reset();
	}
}
