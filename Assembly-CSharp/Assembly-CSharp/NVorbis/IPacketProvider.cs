using System;

namespace NVorbis
{
	// Token: 0x02000497 RID: 1175
	public interface IPacketProvider : IDisposable
	{
		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002EC2 RID: 11970
		int StreamSerial { get; }

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06002EC3 RID: 11971
		bool CanSeek { get; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002EC4 RID: 11972
		long ContainerBits { get; }

		// Token: 0x06002EC5 RID: 11973
		int GetTotalPageCount();

		// Token: 0x06002EC6 RID: 11974
		DataPacket GetNextPacket();

		// Token: 0x06002EC7 RID: 11975
		DataPacket PeekNextPacket();

		// Token: 0x06002EC8 RID: 11976
		DataPacket GetPacket(int packetIndex);

		// Token: 0x06002EC9 RID: 11977
		long GetGranuleCount();

		// Token: 0x06002ECA RID: 11978
		DataPacket FindPacket(long granulePos, Func<DataPacket, DataPacket, int> packetGranuleCountCallback);

		// Token: 0x06002ECB RID: 11979
		void SeekToPacket(DataPacket packet, int preRoll);

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06002ECC RID: 11980
		// (remove) Token: 0x06002ECD RID: 11981
		event EventHandler<ParameterChangeEventArgs> ParameterChange;
	}
}
