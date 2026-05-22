using System;

namespace NVorbis
{
	// Token: 0x020004B6 RID: 1206
	internal abstract class VorbisTime
	{
		// Token: 0x06002FA0 RID: 12192 RVA: 0x00111B94 File Offset: 0x0010FD94
		internal static VorbisTime Init(VorbisStreamDecoder vorbis, DataPacket packet)
		{
			bool flag = (int)packet.ReadBits(16) != 0;
			VorbisTime vorbisTime = null;
			if (!flag)
			{
				vorbisTime = new VorbisTime.Time0(vorbis);
			}
			if (vorbisTime == null)
			{
				throw new InvalidDataException();
			}
			vorbisTime.Init(packet);
			return vorbisTime;
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x00111BC6 File Offset: 0x0010FDC6
		protected VorbisTime(VorbisStreamDecoder vorbis)
		{
			this._vorbis = vorbis;
			vorbis = this._vorbis;
		}

		// Token: 0x06002FA2 RID: 12194
		protected abstract void Init(DataPacket packet);

		// Token: 0x04001FA4 RID: 8100
		private VorbisStreamDecoder _vorbis;

		// Token: 0x020004B7 RID: 1207
		private class Time0 : VorbisTime
		{
			// Token: 0x06002FA3 RID: 12195 RVA: 0x00111BDD File Offset: 0x0010FDDD
			internal Time0(VorbisStreamDecoder vorbis)
				: base(vorbis)
			{
			}

			// Token: 0x06002FA4 RID: 12196 RVA: 0x00004B87 File Offset: 0x00002D87
			protected override void Init(DataPacket packet)
			{
			}
		}
	}
}
