using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F4 RID: 1268
	internal sealed class BinaryObjectWithMap
	{
		// Token: 0x060027F4 RID: 10228 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal BinaryObjectWithMap()
		{
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x0009E8F4 File Offset: 0x0009CAF4
		internal BinaryObjectWithMap(BinaryHeaderEnum binaryHeaderEnum)
		{
			this.binaryHeaderEnum = binaryHeaderEnum;
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x0009E903 File Offset: 0x0009CB03
		internal void Set(int objectId, string name, int numMembers, string[] memberNames, int assemId)
		{
			this.objectId = objectId;
			this.name = name;
			this.numMembers = numMembers;
			this.memberNames = memberNames;
			this.assemId = assemId;
			if (assemId > 0)
			{
				this.binaryHeaderEnum = BinaryHeaderEnum.ObjectWithMapAssemId;
				return;
			}
			this.binaryHeaderEnum = BinaryHeaderEnum.ObjectWithMap;
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x0009E940 File Offset: 0x0009CB40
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
			if (this.assemId > 0)
			{
				sout.WriteInt32(this.assemId);
			}
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x0009E9B4 File Offset: 0x0009CBB4
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.name = input.ReadString();
			this.numMembers = input.ReadInt32();
			this.memberNames = new string[this.numMembers];
			for (int i = 0; i < this.numMembers; i++)
			{
				this.memberNames[i] = input.ReadString();
			}
			if (this.binaryHeaderEnum == BinaryHeaderEnum.ObjectWithMapAssemId)
			{
				this.assemId = input.ReadInt32();
			}
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x04001450 RID: 5200
		internal BinaryHeaderEnum binaryHeaderEnum;

		// Token: 0x04001451 RID: 5201
		internal int objectId;

		// Token: 0x04001452 RID: 5202
		internal string name;

		// Token: 0x04001453 RID: 5203
		internal int numMembers;

		// Token: 0x04001454 RID: 5204
		internal string[] memberNames;

		// Token: 0x04001455 RID: 5205
		internal int assemId;
	}
}
