using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F3 RID: 1267
	internal sealed class MemberPrimitiveTyped
	{
		// Token: 0x060027EF RID: 10223 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal MemberPrimitiveTyped()
		{
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x0009E89C File Offset: 0x0009CA9C
		internal void Set(InternalPrimitiveTypeE primitiveTypeEnum, object value)
		{
			this.primitiveTypeEnum = primitiveTypeEnum;
			this.value = value;
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x0009E8AC File Offset: 0x0009CAAC
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(8);
			sout.WriteByte((byte)this.primitiveTypeEnum);
			sout.WriteValue(this.primitiveTypeEnum, this.value);
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x0009E8D4 File Offset: 0x0009CAD4
		public void Read(__BinaryParser input)
		{
			this.primitiveTypeEnum = (InternalPrimitiveTypeE)input.ReadByte();
			this.value = input.ReadValue(this.primitiveTypeEnum);
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x0400144E RID: 5198
		internal InternalPrimitiveTypeE primitiveTypeEnum;

		// Token: 0x0400144F RID: 5199
		internal object value;
	}
}
