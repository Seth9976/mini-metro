using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F2 RID: 1266
	internal sealed class BinaryCrossAppDomainMap
	{
		// Token: 0x060027EC RID: 10220 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal BinaryCrossAppDomainMap()
		{
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x0009E88E File Offset: 0x0009CA8E
		public void Read(__BinaryParser input)
		{
			this.crossAppDomainArrayIndex = input.ReadInt32();
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x0400144D RID: 5197
		internal int crossAppDomainArrayIndex;
	}
}
