using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F8 RID: 1272
	internal sealed class MemberReference
	{
		// Token: 0x0600280A RID: 10250 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal MemberReference()
		{
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x0009F0C8 File Offset: 0x0009D2C8
		internal void Set(int idRef)
		{
			this.idRef = idRef;
		}

		// Token: 0x0600280C RID: 10252 RVA: 0x0009F0D1 File Offset: 0x0009D2D1
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(9);
			sout.WriteInt32(this.idRef);
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x0009F0E7 File Offset: 0x0009D2E7
		public void Read(__BinaryParser input)
		{
			this.idRef = input.ReadInt32();
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x0400146A RID: 5226
		internal int idRef;
	}
}
