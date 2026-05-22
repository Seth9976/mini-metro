using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004ED RID: 1261
	internal sealed class BinaryObject
	{
		// Token: 0x060027D2 RID: 10194 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal BinaryObject()
		{
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x0009DD0C File Offset: 0x0009BF0C
		internal void Set(int objectId, int mapId)
		{
			this.objectId = objectId;
			this.mapId = mapId;
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x0009DD1C File Offset: 0x0009BF1C
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(1);
			sout.WriteInt32(this.objectId);
			sout.WriteInt32(this.mapId);
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x0009DD3D File Offset: 0x0009BF3D
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.mapId = input.ReadInt32();
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x0400142E RID: 5166
		internal int objectId;

		// Token: 0x0400142F RID: 5167
		internal int mapId;
	}
}
