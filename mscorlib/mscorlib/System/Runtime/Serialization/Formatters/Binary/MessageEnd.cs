using System;
using System.IO;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004FA RID: 1274
	internal sealed class MessageEnd
	{
		// Token: 0x06002814 RID: 10260 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal MessageEnd()
		{
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x0009F1A4 File Offset: 0x0009D3A4
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(11);
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump(Stream sout)
		{
		}
	}
}
