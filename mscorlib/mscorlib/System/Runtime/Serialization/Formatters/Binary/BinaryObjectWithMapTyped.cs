using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F5 RID: 1269
	internal sealed class BinaryObjectWithMapTyped
	{
		// Token: 0x060027FA RID: 10234 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal BinaryObjectWithMapTyped()
		{
		}

		// Token: 0x060027FB RID: 10235 RVA: 0x0009EA2A File Offset: 0x0009CC2A
		internal BinaryObjectWithMapTyped(BinaryHeaderEnum binaryHeaderEnum)
		{
			this.binaryHeaderEnum = binaryHeaderEnum;
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x0009EA3C File Offset: 0x0009CC3C
		internal void Set(int objectId, string name, int numMembers, string[] memberNames, BinaryTypeEnum[] binaryTypeEnumA, object[] typeInformationA, int[] memberAssemIds, int assemId)
		{
			this.objectId = objectId;
			this.assemId = assemId;
			this.name = name;
			this.numMembers = numMembers;
			this.memberNames = memberNames;
			this.binaryTypeEnumA = binaryTypeEnumA;
			this.typeInformationA = typeInformationA;
			this.memberAssemIds = memberAssemIds;
			this.assemId = assemId;
			if (assemId > 0)
			{
				this.binaryHeaderEnum = BinaryHeaderEnum.ObjectWithMapTypedAssemId;
				return;
			}
			this.binaryHeaderEnum = BinaryHeaderEnum.ObjectWithMapTyped;
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x0009EAA4 File Offset: 0x0009CCA4
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte((byte)this.binaryHeaderEnum);
			sout.WriteInt32(this.objectId);
			sout.WriteString(this.name);
			sout.WriteInt32(this.numMembers);
			for (int i = 0; i < this.numMembers; i++)
			{
				sout.WriteString(this.memberNames[i]);
			}
			for (int j = 0; j < this.numMembers; j++)
			{
				sout.WriteByte((byte)this.binaryTypeEnumA[j]);
			}
			for (int k = 0; k < this.numMembers; k++)
			{
				BinaryConverter.WriteTypeInfo(this.binaryTypeEnumA[k], this.typeInformationA[k], this.memberAssemIds[k], sout);
			}
			if (this.assemId > 0)
			{
				sout.WriteInt32(this.assemId);
			}
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x0009EB68 File Offset: 0x0009CD68
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.name = input.ReadString();
			this.numMembers = input.ReadInt32();
			this.memberNames = new string[this.numMembers];
			this.binaryTypeEnumA = new BinaryTypeEnum[this.numMembers];
			this.typeInformationA = new object[this.numMembers];
			this.memberAssemIds = new int[this.numMembers];
			for (int i = 0; i < this.numMembers; i++)
			{
				this.memberNames[i] = input.ReadString();
			}
			for (int j = 0; j < this.numMembers; j++)
			{
				this.binaryTypeEnumA[j] = (BinaryTypeEnum)input.ReadByte();
			}
			for (int k = 0; k < this.numMembers; k++)
			{
				if (this.binaryTypeEnumA[k] != BinaryTypeEnum.ObjectUrt && this.binaryTypeEnumA[k] != BinaryTypeEnum.ObjectUser)
				{
					this.typeInformationA[k] = BinaryConverter.ReadTypeInfo(this.binaryTypeEnumA[k], input, out this.memberAssemIds[k]);
				}
				else
				{
					BinaryConverter.ReadTypeInfo(this.binaryTypeEnumA[k], input, out this.memberAssemIds[k]);
				}
			}
			if (this.binaryHeaderEnum == BinaryHeaderEnum.ObjectWithMapTypedAssemId)
			{
				this.assemId = input.ReadInt32();
			}
		}

		// Token: 0x04001456 RID: 5206
		internal BinaryHeaderEnum binaryHeaderEnum;

		// Token: 0x04001457 RID: 5207
		internal int objectId;

		// Token: 0x04001458 RID: 5208
		internal string name;

		// Token: 0x04001459 RID: 5209
		internal int numMembers;

		// Token: 0x0400145A RID: 5210
		internal string[] memberNames;

		// Token: 0x0400145B RID: 5211
		internal BinaryTypeEnum[] binaryTypeEnumA;

		// Token: 0x0400145C RID: 5212
		internal object[] typeInformationA;

		// Token: 0x0400145D RID: 5213
		internal int[] memberAssemIds;

		// Token: 0x0400145E RID: 5214
		internal int assemId;
	}
}
