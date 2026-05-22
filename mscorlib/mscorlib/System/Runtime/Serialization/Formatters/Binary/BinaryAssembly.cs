using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004EB RID: 1259
	internal sealed class BinaryAssembly
	{
		// Token: 0x060027CA RID: 10186 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal BinaryAssembly()
		{
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x0009DCA6 File Offset: 0x0009BEA6
		internal void Set(int assemId, string assemblyString)
		{
			this.assemId = assemId;
			this.assemblyString = assemblyString;
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x0009DCB6 File Offset: 0x0009BEB6
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(12);
			sout.WriteInt32(this.assemId);
			sout.WriteString(this.assemblyString);
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x0009DCD8 File Offset: 0x0009BED8
		public void Read(__BinaryParser input)
		{
			this.assemId = input.ReadInt32();
			this.assemblyString = input.ReadString();
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x0400142A RID: 5162
		internal int assemId;

		// Token: 0x0400142B RID: 5163
		internal string assemblyString;
	}
}
