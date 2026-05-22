using System;
using System.IO;
using NVorbis;

namespace GAudio
{
	// Token: 0x02000439 RID: 1081
	public abstract class AGATAudioFile : IDisposable
	{
		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x00103C9B File Offset: 0x00101E9B
		public string FileName
		{
			get
			{
				return Path.GetFileName(this.filePath);
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06002BB3 RID: 11187
		public abstract int Channels { get; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06002BB4 RID: 11188
		public abstract int SampleRate { get; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06002BB5 RID: 11189
		public abstract int NumFrames { get; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06002BB6 RID: 11190
		// (set) Token: 0x06002BB7 RID: 11191
		public abstract int ReadPosition { get; set; }

		// Token: 0x06002BB8 RID: 11192 RVA: 0x00103CA8 File Offset: 0x00101EA8
		public static AGATAudioFile OpenAudioFileAtPath(string path)
		{
			string text = Path.GetExtension(path).ToLower();
			if (text != ".wav" && text != ".ogg")
			{
				throw new GATException("Unrecognized extension: " + text);
			}
			if (!File.Exists(path))
			{
				throw new GATException("No such file!");
			}
			if (text == ".wav")
			{
				return new AGATAudioFile.WavFile(path);
			}
			return new AGATAudioFile.OggFile(File.OpenRead(path));
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x00103D20 File Offset: 0x00101F20
		public static AGATAudioFile OpenAudioFileFromStream(Stream stream, string format)
		{
			if (format != "wav" && format != "ogg")
			{
				throw new GATException("Unrecognized format: " + format);
			}
			if (format == "wav")
			{
				return new AGATAudioFile.WavFile(stream);
			}
			return new AGATAudioFile.OggFile(stream);
		}

		// Token: 0x06002BBA RID: 11194
		public abstract int ReadNextChunk(float[] target, int offset, int numFrames);

		// Token: 0x06002BBB RID: 11195 RVA: 0x00103D72 File Offset: 0x00101F72
		protected AGATAudioFile(string path)
		{
			this.filePath = path;
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x000020F2 File Offset: 0x000002F2
		protected AGATAudioFile()
		{
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x00103D81 File Offset: 0x00101F81
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x00103D90 File Offset: 0x00101F90
		private void Dispose(bool explicitly)
		{
			if (this._disposed)
			{
				return;
			}
			if (explicitly)
			{
				this.FreeResources();
			}
			this._disposed = true;
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x00103DAC File Offset: 0x00101FAC
		~AGATAudioFile()
		{
			this.Dispose(false);
		}

		// Token: 0x06002BC0 RID: 11200
		protected abstract void FreeResources();

		// Token: 0x04001D7E RID: 7550
		public readonly string filePath;

		// Token: 0x04001D7F RID: 7551
		protected int _readChunkSize;

		// Token: 0x04001D80 RID: 7552
		private bool _disposed;

		// Token: 0x0200043A RID: 1082
		private class OggFile : AGATAudioFile
		{
			// Token: 0x06002BC1 RID: 11201 RVA: 0x00103DDC File Offset: 0x00101FDC
			public OggFile(Stream stream)
			{
				this._reader = new VorbisReader(stream, true);
			}

			// Token: 0x06002BC2 RID: 11202 RVA: 0x00103DF1 File Offset: 0x00101FF1
			protected override void FreeResources()
			{
				this._reader.Dispose();
			}

			// Token: 0x17000A9F RID: 2719
			// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x00103DFE File Offset: 0x00101FFE
			public override int Channels
			{
				get
				{
					return this._reader.Channels;
				}
			}

			// Token: 0x17000AA0 RID: 2720
			// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x00103E0B File Offset: 0x0010200B
			public override int SampleRate
			{
				get
				{
					return this._reader.SampleRate;
				}
			}

			// Token: 0x17000AA1 RID: 2721
			// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x00103E18 File Offset: 0x00102018
			public override int NumFrames
			{
				get
				{
					return (int)this._reader.TotalSamples;
				}
			}

			// Token: 0x17000AA2 RID: 2722
			// (get) Token: 0x06002BC6 RID: 11206 RVA: 0x00103E26 File Offset: 0x00102026
			// (set) Token: 0x06002BC7 RID: 11207 RVA: 0x00103E34 File Offset: 0x00102034
			public override int ReadPosition
			{
				get
				{
					return (int)this._reader.DecodedPosition;
				}
				set
				{
					this._reader.DecodedPosition = (long)value;
				}
			}

			// Token: 0x06002BC8 RID: 11208 RVA: 0x00103E44 File Offset: 0x00102044
			public override int ReadNextChunk(float[] target, int offset, int numFrames)
			{
				if (this._reader.DecodedPosition + (long)numFrames > this._reader.TotalSamples)
				{
					numFrames = (int)(this._reader.TotalSamples - this._reader.DecodedPosition);
				}
				return this._reader.ReadSamples(target, offset, numFrames * this.Channels) / this.Channels;
			}

			// Token: 0x04001D81 RID: 7553
			private VorbisReader _reader;
		}

		// Token: 0x0200043B RID: 1083
		private class WavFile : AGATAudioFile
		{
			// Token: 0x06002BC9 RID: 11209 RVA: 0x00103EA4 File Offset: 0x001020A4
			public WavFile(string path)
				: base(path)
			{
				if (AGATAudioFile.WavFile.__intBuf == null)
				{
					AGATAudioFile.WavFile.__intBuf = new short[16384];
					AGATAudioFile.WavFile.__bytesBuf = new byte[32768];
				}
				this._stream = File.OpenRead(this.filePath);
				this._headerSize = GATWavHelper.headerSize;
				this.ParseHeader();
			}

			// Token: 0x06002BCA RID: 11210 RVA: 0x00103F00 File Offset: 0x00102100
			public WavFile(Stream stream)
			{
				if (AGATAudioFile.WavFile.__intBuf == null)
				{
					AGATAudioFile.WavFile.__intBuf = new short[16384];
					AGATAudioFile.WavFile.__bytesBuf = new byte[32768];
				}
				this._stream = stream;
				this._headerSize = GATWavHelper.headerSize;
				this.ParseHeader();
			}

			// Token: 0x06002BCB RID: 11211 RVA: 0x00103F50 File Offset: 0x00102150
			protected override void FreeResources()
			{
				this._stream.Close();
				this._stream.Dispose();
			}

			// Token: 0x17000AA3 RID: 2723
			// (get) Token: 0x06002BCC RID: 11212 RVA: 0x00103F68 File Offset: 0x00102168
			public override int Channels
			{
				get
				{
					return this._channels;
				}
			}

			// Token: 0x17000AA4 RID: 2724
			// (get) Token: 0x06002BCD RID: 11213 RVA: 0x00103F70 File Offset: 0x00102170
			public override int SampleRate
			{
				get
				{
					return this._sampleRate;
				}
			}

			// Token: 0x17000AA5 RID: 2725
			// (get) Token: 0x06002BCE RID: 11214 RVA: 0x00103F78 File Offset: 0x00102178
			public override int NumFrames
			{
				get
				{
					return this._numFrames;
				}
			}

			// Token: 0x17000AA6 RID: 2726
			// (get) Token: 0x06002BCF RID: 11215 RVA: 0x00103F80 File Offset: 0x00102180
			// (set) Token: 0x06002BD0 RID: 11216 RVA: 0x00103F9C File Offset: 0x0010219C
			public override int ReadPosition
			{
				get
				{
					return ((int)this._stream.Position - this._headerSize) / this._blockAlign;
				}
				set
				{
					value = value * this._blockAlign + this._headerSize;
					this._stream.Seek((long)value, SeekOrigin.Begin);
				}
			}

			// Token: 0x06002BD1 RID: 11217 RVA: 0x00103FC0 File Offset: 0x001021C0
			private void ParseHeader()
			{
				BinaryReader binaryReader = new BinaryReader(this._stream);
				byte[] array = binaryReader.ReadBytes(4);
				if (!array.IsEqualTo(GATWavHelper.riffBytes))
				{
					throw new GATException("File is not 'RIFF'");
				}
				binaryReader.ReadInt32();
				array = binaryReader.ReadBytes(4);
				if (!array.IsEqualTo(GATWavHelper.waveBytes))
				{
					throw new GATException("File is not 'WAVE'");
				}
				array = binaryReader.ReadBytes(4);
				if (!array.IsEqualTo(GATWavHelper.fmtBytes))
				{
					throw new GATException("Header error (subchunk1_ID is not 'fmt ' )");
				}
				int num = binaryReader.ReadInt32();
				if (num != 16 && num != 18)
				{
					throw new GATException("Header error: fmt size is not 16 or 18.");
				}
				if (binaryReader.ReadInt16() != 1)
				{
					throw new GATException("Compressed wav files not supported.");
				}
				this._channels = (int)binaryReader.ReadInt16();
				if (this._channels > GATInfo.MaxIOChannels)
				{
					throw new GATException("File has more channels than than set in GATManager.MaxIOChannels");
				}
				this._sampleRate = binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				this._blockAlign = (int)binaryReader.ReadInt16();
				if (binaryReader.ReadInt16() != 16)
				{
					throw new GATException("Only 16 bit wav files are supported.");
				}
				if (num == 18)
				{
					binaryReader.ReadInt16();
					this._headerSize += 2;
				}
				array = binaryReader.ReadBytes(4);
				while (!array.IsEqualTo(GATWavHelper.dataBytes))
				{
					int num2 = binaryReader.ReadInt32();
					this._headerSize += 8 + num2;
					this._stream.Seek((long)num2, SeekOrigin.Current);
					array = binaryReader.ReadBytes(4);
				}
				int num3 = binaryReader.ReadInt32();
				this._eofPosition = this._headerSize + num3;
				this._numFrames = num3 / this._blockAlign;
			}

			// Token: 0x06002BD2 RID: 11218 RVA: 0x00104150 File Offset: 0x00102350
			public override int ReadNextChunk(float[] target, int offset, int numFrames)
			{
				int num = numFrames * this._blockAlign;
				int i = 0;
				if (this._stream.Position + (long)num > (long)this._eofPosition)
				{
					num = this._eofPosition - (int)this._stream.Position;
				}
				int num2 = ((num < 32768) ? num : 32768);
				while (i < num)
				{
					int num3 = this._stream.Read(AGATAudioFile.WavFile.__bytesBuf, 0, num2);
					i += num3;
					if (i > num)
					{
						num3 -= i - num;
						i = num;
					}
					Buffer.BlockCopy(AGATAudioFile.WavFile.__bytesBuf, 0, AGATAudioFile.WavFile.__intBuf, 0, num3);
					int num4 = num3 / 2;
					for (int j = 0; j < num4; j++)
					{
						target[offset] = (float)AGATAudioFile.WavFile.__intBuf[j] / 32767f;
						offset++;
					}
					if (num3 < num2)
					{
						break;
					}
				}
				return i / this._blockAlign;
			}

			// Token: 0x04001D82 RID: 7554
			private const int BUFFER_LENGTH = 16384;

			// Token: 0x04001D83 RID: 7555
			private const int BYTES_BUFFER_LENGTH = 32768;

			// Token: 0x04001D84 RID: 7556
			private const int CONVERSION_FACTOR = 32767;

			// Token: 0x04001D85 RID: 7557
			private static short[] __intBuf;

			// Token: 0x04001D86 RID: 7558
			private static byte[] __bytesBuf;

			// Token: 0x04001D87 RID: 7559
			private int _eofPosition;

			// Token: 0x04001D88 RID: 7560
			private Stream _stream;

			// Token: 0x04001D89 RID: 7561
			private int _channels;

			// Token: 0x04001D8A RID: 7562
			private int _sampleRate;

			// Token: 0x04001D8B RID: 7563
			private int _numFrames;

			// Token: 0x04001D8C RID: 7564
			private int _readPos;

			// Token: 0x04001D8D RID: 7565
			private int _blockAlign;

			// Token: 0x04001D8E RID: 7566
			private int _headerSize;
		}
	}
}
