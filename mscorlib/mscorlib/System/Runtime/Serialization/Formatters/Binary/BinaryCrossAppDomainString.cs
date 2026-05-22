using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F1 RID: 1265
	internal sealed class BinaryCrossAppDomainString
	{
		// Token: 0x060027E9 RID: 10217 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal BinaryCrossAppDomainString()
		{
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x0009E874 File Offset: 0x0009CA74
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.value = input.ReadInt32();
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x0400144B RID: 5195
		internal int objectId;

		// Token: 0x0400144C RID: 5196
		internal int value;
	}
}
