using System;

namespace System.Xml
{
	// Token: 0x02000027 RID: 39
	internal class IncrementalReadDummyDecoder : IncrementalReadDecoder
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00004CFA File Offset: 0x00002EFA
		internal override int DecodedCount
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal override bool IsFull
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003060 File Offset: 0x00001260
		internal override void SetNextOutputBuffer(Array array, int offset, int len)
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004D00 File Offset: 0x00002F00
		internal override int Decode(char[] chars, int startPos, int len)
		{
			return len;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004D00 File Offset: 0x00002F00
		internal override int Decode(string str, int startPos, int len)
		{
			return len;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003060 File Offset: 0x00001260
		internal override void Reset()
		{
		}
	}
}
