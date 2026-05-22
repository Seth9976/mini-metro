using System;

namespace NVorbis
{
	// Token: 0x0200049A RID: 1178
	[Serializable]
	public class NewStreamEventArgs : EventArgs
	{
		// Token: 0x06002EE3 RID: 12003 RVA: 0x0010CE30 File Offset: 0x0010B030
		public NewStreamEventArgs(IPacketProvider packetProvider)
		{
			if (packetProvider == null)
			{
				throw new ArgumentNullException("packetProvider");
			}
			this.PacketProvider = packetProvider;
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x0010CE4D File Offset: 0x0010B04D
		// (set) Token: 0x06002EE5 RID: 12005 RVA: 0x0010CE55 File Offset: 0x0010B055
		public IPacketProvider PacketProvider { get; private set; }

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x0010CE5E File Offset: 0x0010B05E
		// (set) Token: 0x06002EE7 RID: 12007 RVA: 0x0010CE66 File Offset: 0x0010B066
		public bool IgnoreStream { get; set; }
	}
}
