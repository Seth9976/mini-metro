using System;

namespace NVorbis
{
	// Token: 0x0200049B RID: 1179
	[Serializable]
	public class ParameterChangeEventArgs : EventArgs
	{
		// Token: 0x06002EE8 RID: 12008 RVA: 0x0010CE6F File Offset: 0x0010B06F
		public ParameterChangeEventArgs(DataPacket firstPacket)
		{
			this.FirstPacket = firstPacket;
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06002EE9 RID: 12009 RVA: 0x0010CE7E File Offset: 0x0010B07E
		// (set) Token: 0x06002EEA RID: 12010 RVA: 0x0010CE86 File Offset: 0x0010B086
		public DataPacket FirstPacket { get; private set; }
	}
}
