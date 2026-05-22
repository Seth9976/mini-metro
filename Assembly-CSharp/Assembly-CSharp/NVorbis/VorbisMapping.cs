using System;

namespace NVorbis
{
	// Token: 0x020004AA RID: 1194
	internal abstract class VorbisMapping
	{
		// Token: 0x06002F3D RID: 12093 RVA: 0x0010F438 File Offset: 0x0010D638
		internal static VorbisMapping Init(VorbisStreamDecoder vorbis, DataPacket packet)
		{
			bool flag = (int)packet.ReadBits(16) != 0;
			VorbisMapping vorbisMapping = null;
			if (!flag)
			{
				vorbisMapping = new VorbisMapping.Mapping0(vorbis);
			}
			if (vorbisMapping == null)
			{
				throw new InvalidDataException();
			}
			vorbisMapping.Init(packet);
			return vorbisMapping;
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x0010F46A File Offset: 0x0010D66A
		protected VorbisMapping(VorbisStreamDecoder vorbis)
		{
			this._vorbis = vorbis;
		}

		// Token: 0x06002F3F RID: 12095
		protected abstract void Init(DataPacket packet);

		// Token: 0x04001F48 RID: 8008
		private VorbisStreamDecoder _vorbis;

		// Token: 0x04001F49 RID: 8009
		internal VorbisMapping.Submap[] Submaps;

		// Token: 0x04001F4A RID: 8010
		internal VorbisMapping.Submap[] ChannelSubmap;

		// Token: 0x04001F4B RID: 8011
		internal VorbisMapping.CouplingStep[] CouplingSteps;

		// Token: 0x020004AB RID: 1195
		private class Mapping0 : VorbisMapping
		{
			// Token: 0x06002F40 RID: 12096 RVA: 0x0010F479 File Offset: 0x0010D679
			internal Mapping0(VorbisStreamDecoder vorbis)
				: base(vorbis)
			{
			}

			// Token: 0x06002F41 RID: 12097 RVA: 0x0010F484 File Offset: 0x0010D684
			protected override void Init(DataPacket packet)
			{
				int num = 1;
				if (packet.ReadBit())
				{
					num += (int)packet.ReadBits(4);
				}
				int num2 = 0;
				if (packet.ReadBit())
				{
					num2 = (int)packet.ReadBits(8) + 1;
				}
				int num3 = Utils.ilog(this._vorbis._channels - 1);
				this.CouplingSteps = new VorbisMapping.CouplingStep[num2];
				for (int i = 0; i < num2; i++)
				{
					int num4 = (int)packet.ReadBits(num3);
					int num5 = (int)packet.ReadBits(num3);
					if (num4 == num5 || num4 > this._vorbis._channels - 1 || num5 > this._vorbis._channels - 1)
					{
						throw new InvalidDataException();
					}
					this.CouplingSteps[i] = new VorbisMapping.CouplingStep
					{
						Angle = num5,
						Magnitude = num4
					};
				}
				if (packet.ReadBits(2) != 0UL)
				{
					throw new InvalidDataException();
				}
				int[] array = new int[this._vorbis._channels];
				if (num > 1)
				{
					for (int j = 0; j < this.ChannelSubmap.Length; j++)
					{
						array[j] = (int)packet.ReadBits(4);
						if (array[j] >= num)
						{
							throw new InvalidDataException();
						}
					}
				}
				this.Submaps = new VorbisMapping.Submap[num];
				for (int k = 0; k < num; k++)
				{
					packet.ReadBits(8);
					int num6 = (int)packet.ReadBits(8);
					if (num6 >= this._vorbis.Floors.Length)
					{
						throw new InvalidDataException();
					}
					if ((int)packet.ReadBits(8) >= this._vorbis.Residues.Length)
					{
						throw new InvalidDataException();
					}
					this.Submaps[k] = new VorbisMapping.Submap
					{
						Floor = this._vorbis.Floors[num6],
						Residue = this._vorbis.Residues[num6]
					};
				}
				this.ChannelSubmap = new VorbisMapping.Submap[this._vorbis._channels];
				for (int l = 0; l < this.ChannelSubmap.Length; l++)
				{
					this.ChannelSubmap[l] = this.Submaps[array[l]];
				}
			}
		}

		// Token: 0x020004AC RID: 1196
		internal class Submap
		{
			// Token: 0x06002F42 RID: 12098 RVA: 0x000020F2 File Offset: 0x000002F2
			internal Submap()
			{
			}

			// Token: 0x04001F4C RID: 8012
			internal VorbisFloor Floor;

			// Token: 0x04001F4D RID: 8013
			internal VorbisResidue Residue;
		}

		// Token: 0x020004AD RID: 1197
		internal class CouplingStep
		{
			// Token: 0x06002F43 RID: 12099 RVA: 0x000020F2 File Offset: 0x000002F2
			internal CouplingStep()
			{
			}

			// Token: 0x04001F4E RID: 8014
			internal int Magnitude;

			// Token: 0x04001F4F RID: 8015
			internal int Angle;
		}
	}
}
