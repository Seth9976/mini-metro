using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NVorbis.Ogg;

namespace NVorbis
{
	// Token: 0x020004AF RID: 1199
	public class VorbisReader : IDisposable
	{
		// Token: 0x06002F48 RID: 12104 RVA: 0x0010F927 File Offset: 0x0010DB27
		private VorbisReader()
		{
			this.ClipSamples = true;
			this._decoders = new List<VorbisStreamDecoder>();
			this._serials = new List<int>();
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x0010F94C File Offset: 0x0010DB4C
		public VorbisReader(string fileName)
			: this(File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.Read), true)
		{
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x0010F960 File Offset: 0x0010DB60
		public VorbisReader(Stream stream, bool closeStreamOnDispose)
			: this()
		{
			BufferedReadStream bufferedReadStream = new BufferedReadStream(stream);
			bufferedReadStream.CloseBaseStream = closeStreamOnDispose;
			ContainerReader containerReader = new ContainerReader(bufferedReadStream, closeStreamOnDispose);
			if (!this.LoadContainer(containerReader))
			{
				bufferedReadStream.Close();
				throw new InvalidDataException("Could not determine container type!");
			}
			this._containerReader = containerReader;
			if (this._decoders.Count == 0)
			{
				throw new InvalidDataException("No Vorbis data found!");
			}
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x0010F9C2 File Offset: 0x0010DBC2
		public VorbisReader(IContainerReader containerReader)
			: this()
		{
			if (!this.LoadContainer(containerReader))
			{
				throw new InvalidDataException("Container did not initialize!");
			}
			this._containerReader = containerReader;
			if (this._decoders.Count == 0)
			{
				throw new InvalidDataException("No Vorbis data found!");
			}
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x0010FA00 File Offset: 0x0010DC00
		public VorbisReader(IPacketProvider packetProvider)
			: this()
		{
			NewStreamEventArgs newStreamEventArgs = new NewStreamEventArgs(packetProvider);
			this.NewStream(this, newStreamEventArgs);
			if (newStreamEventArgs.IgnoreStream)
			{
				throw new InvalidDataException("No Vorbis data found!");
			}
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x0010FA35 File Offset: 0x0010DC35
		private bool LoadContainer(IContainerReader containerReader)
		{
			containerReader.NewStream += this.NewStream;
			if (!containerReader.Init())
			{
				containerReader.NewStream -= this.NewStream;
				return false;
			}
			return true;
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x0010FA68 File Offset: 0x0010DC68
		private void NewStream(object sender, NewStreamEventArgs ea)
		{
			IPacketProvider packetProvider = ea.PacketProvider;
			VorbisStreamDecoder vorbisStreamDecoder = new VorbisStreamDecoder(packetProvider);
			if (vorbisStreamDecoder.TryInit())
			{
				this._decoders.Add(vorbisStreamDecoder);
				this._serials.Add(packetProvider.StreamSerial);
				return;
			}
			ea.IgnoreStream = true;
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x0010FAB0 File Offset: 0x0010DCB0
		public void Dispose()
		{
			if (this._decoders != null)
			{
				foreach (VorbisStreamDecoder vorbisStreamDecoder in this._decoders)
				{
					vorbisStreamDecoder.Dispose();
				}
				this._decoders.Clear();
				this._decoders = null;
			}
			if (this._containerReader != null)
			{
				this._containerReader.NewStream -= this.NewStream;
				this._containerReader.Dispose();
				this._containerReader = null;
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06002F50 RID: 12112 RVA: 0x0010FB4C File Offset: 0x0010DD4C
		private VorbisStreamDecoder ActiveDecoder
		{
			get
			{
				if (this._decoders == null)
				{
					throw new ObjectDisposedException("VorbisReader");
				}
				return this._decoders[this._streamIdx];
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06002F51 RID: 12113 RVA: 0x0010FB72 File Offset: 0x0010DD72
		public int Channels
		{
			get
			{
				return this.ActiveDecoder._channels;
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06002F52 RID: 12114 RVA: 0x0010FB7F File Offset: 0x0010DD7F
		public int SampleRate
		{
			get
			{
				return this.ActiveDecoder._sampleRate;
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06002F53 RID: 12115 RVA: 0x0010FB8C File Offset: 0x0010DD8C
		public int UpperBitrate
		{
			get
			{
				return this.ActiveDecoder._upperBitrate;
			}
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06002F54 RID: 12116 RVA: 0x0010FB99 File Offset: 0x0010DD99
		public int NominalBitrate
		{
			get
			{
				return this.ActiveDecoder._nominalBitrate;
			}
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06002F55 RID: 12117 RVA: 0x0010FBA6 File Offset: 0x0010DDA6
		public int LowerBitrate
		{
			get
			{
				return this.ActiveDecoder._lowerBitrate;
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06002F56 RID: 12118 RVA: 0x0010FBB3 File Offset: 0x0010DDB3
		public string Vendor
		{
			get
			{
				return this.ActiveDecoder._vendor;
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06002F57 RID: 12119 RVA: 0x0010FBC0 File Offset: 0x0010DDC0
		public string[] Comments
		{
			get
			{
				return this.ActiveDecoder._comments;
			}
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06002F58 RID: 12120 RVA: 0x0010FBCD File Offset: 0x0010DDCD
		public bool IsParameterChange
		{
			get
			{
				return this.ActiveDecoder.IsParameterChange;
			}
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06002F59 RID: 12121 RVA: 0x0010FBDA File Offset: 0x0010DDDA
		public long ContainerOverheadBits
		{
			get
			{
				return this.ActiveDecoder.ContainerBits;
			}
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06002F5A RID: 12122 RVA: 0x0010FBE7 File Offset: 0x0010DDE7
		// (set) Token: 0x06002F5B RID: 12123 RVA: 0x0010FBEF File Offset: 0x0010DDEF
		public bool ClipSamples { get; set; }

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06002F5C RID: 12124 RVA: 0x0010FBF8 File Offset: 0x0010DDF8
		public IVorbisStreamStatus[] Stats
		{
			get
			{
				return this._decoders.Select((VorbisStreamDecoder d) => d).Cast<IVorbisStreamStatus>().ToArray<IVorbisStreamStatus>();
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06002F5D RID: 12125 RVA: 0x0010FC2E File Offset: 0x0010DE2E
		public int StreamIndex
		{
			get
			{
				return this._streamIdx;
			}
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x0010FC38 File Offset: 0x0010DE38
		public int ReadSamples(float[] buffer, int offset, int count)
		{
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			count = this.ActiveDecoder.ReadSamples(buffer, offset, count);
			if (this.ClipSamples)
			{
				VorbisStreamDecoder vorbisStreamDecoder = this._decoders[this._streamIdx];
				int i = 0;
				while (i < count)
				{
					buffer[offset] = Utils.ClipValue(buffer[offset], ref vorbisStreamDecoder._clipped);
					i++;
					offset++;
				}
			}
			return count;
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x0010FCB8 File Offset: 0x0010DEB8
		public void ClearParameterChange()
		{
			this.ActiveDecoder.IsParameterChange = false;
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06002F60 RID: 12128 RVA: 0x0010FCC6 File Offset: 0x0010DEC6
		public int StreamCount
		{
			get
			{
				return this._decoders.Count;
			}
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x0010FCD3 File Offset: 0x0010DED3
		public bool FindNextStream()
		{
			return this._containerReader != null && this._containerReader.FindNextStream();
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x0010FCEC File Offset: 0x0010DEEC
		public bool SwitchStreams(int index)
		{
			if (index < 0 || index >= this.StreamCount)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._decoders == null)
			{
				throw new ObjectDisposedException("VorbisReader");
			}
			if (this._streamIdx == index)
			{
				return false;
			}
			VorbisStreamDecoder vorbisStreamDecoder = this._decoders[this._streamIdx];
			this._streamIdx = index;
			VorbisStreamDecoder vorbisStreamDecoder2 = this._decoders[this._streamIdx];
			return vorbisStreamDecoder._channels != vorbisStreamDecoder2._channels || vorbisStreamDecoder._sampleRate != vorbisStreamDecoder2._sampleRate;
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x0010FD7B File Offset: 0x0010DF7B
		// (set) Token: 0x06002F64 RID: 12132 RVA: 0x0010FD96 File Offset: 0x0010DF96
		public TimeSpan DecodedTime
		{
			get
			{
				return TimeSpan.FromSeconds((double)this.ActiveDecoder.CurrentPosition / (double)this.SampleRate);
			}
			set
			{
				this.ActiveDecoder.SeekTo((long)(value.TotalSeconds * (double)this.SampleRate));
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x0010FDB3 File Offset: 0x0010DFB3
		// (set) Token: 0x06002F66 RID: 12134 RVA: 0x0010FDC0 File Offset: 0x0010DFC0
		public long DecodedPosition
		{
			get
			{
				return this.ActiveDecoder.CurrentPosition;
			}
			set
			{
				this.ActiveDecoder.SeekTo(value);
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06002F67 RID: 12135 RVA: 0x0010FDD0 File Offset: 0x0010DFD0
		public TimeSpan TotalTime
		{
			get
			{
				VorbisStreamDecoder activeDecoder = this.ActiveDecoder;
				if (activeDecoder.CanSeek)
				{
					return TimeSpan.FromSeconds((double)activeDecoder.GetLastGranulePos() / (double)activeDecoder._sampleRate);
				}
				return TimeSpan.MaxValue;
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06002F68 RID: 12136 RVA: 0x0010FE08 File Offset: 0x0010E008
		public long TotalSamples
		{
			get
			{
				VorbisStreamDecoder activeDecoder = this.ActiveDecoder;
				if (activeDecoder.CanSeek)
				{
					return activeDecoder.GetLastGranulePos();
				}
				return long.MaxValue;
			}
		}

		// Token: 0x04001F59 RID: 8025
		private int _streamIdx;

		// Token: 0x04001F5A RID: 8026
		private IContainerReader _containerReader;

		// Token: 0x04001F5B RID: 8027
		private List<VorbisStreamDecoder> _decoders;

		// Token: 0x04001F5C RID: 8028
		private List<int> _serials;
	}
}
