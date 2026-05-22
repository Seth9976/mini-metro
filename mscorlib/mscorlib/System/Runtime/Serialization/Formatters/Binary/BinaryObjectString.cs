using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F0 RID: 1264
	internal sealed class BinaryObjectString
	{
		// Token: 0x060027E4 RID: 10212 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal BinaryObjectString()
		{
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x0009E829 File Offset: 0x0009CA29
		internal void Set(int objectId, string value)
		{
			this.objectId = objectId;
			this.value = value;
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x0009E839 File Offset: 0x0009CA39
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(6);
			sout.WriteInt32(this.objectId);
			sout.WriteString(this.value);
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x0009E85A File Offset: 0x0009CA5A
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.value = input.ReadString();
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x04001449 RID: 5193
		internal int objectId;

		// Token: 0x0400144A RID: 5194
		internal string value;
	}
}
