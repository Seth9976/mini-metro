using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004EC RID: 1260
	internal sealed class BinaryCrossAppDomainAssembly
	{
		// Token: 0x060027CF RID: 10191 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal BinaryCrossAppDomainAssembly()
		{
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x0009DCF2 File Offset: 0x0009BEF2
		public void Read(__BinaryParser input)
		{
			this.assemId = input.ReadInt32();
			this.assemblyIndex = input.ReadInt32();
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x0400142C RID: 5164
		internal int assemId;

		// Token: 0x0400142D RID: 5165
		internal int assemblyIndex;
	}
}
