using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F7 RID: 1271
	internal sealed class MemberPrimitiveUnTyped
	{
		// Token: 0x06002804 RID: 10244 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal MemberPrimitiveUnTyped()
		{
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x0009F087 File Offset: 0x0009D287
		internal void Set(InternalPrimitiveTypeE typeInformation, object value)
		{
			this.typeInformation = typeInformation;
			this.value = value;
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x0009F097 File Offset: 0x0009D297
		internal void Set(InternalPrimitiveTypeE typeInformation)
		{
			this.typeInformation = typeInformation;
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x0009F0A0 File Offset: 0x0009D2A0
		public void Write(__BinaryWriter sout)
		{
			sout.WriteValue(this.typeInformation, this.value);
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x0009F0B4 File Offset: 0x0009D2B4
		public void Read(__BinaryParser input)
		{
			this.value = input.ReadValue(this.typeInformation);
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x04001468 RID: 5224
		internal InternalPrimitiveTypeE typeInformation;

		// Token: 0x04001469 RID: 5225
		internal object value;
	}
}
