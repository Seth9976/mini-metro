using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x020000C7 RID: 199
	internal class XmlRegisteredNonCachedStream : Stream
	{
		// Token: 0x06000B9F RID: 2975 RVA: 0x0003583E File Offset: 0x00033A3E
		internal XmlRegisteredNonCachedStream(Stream stream, XmlDownloadManager downloadManager, string host)
		{
			this.stream = stream;
			this.downloadManager = downloadManager;
			this.host = host;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0003585C File Offset: 0x00033A5C
		~XmlRegisteredNonCachedStream()
		{
			if (this.downloadManager != null)
			{
				this.downloadManager.Remove(this.host);
			}
			this.stream = null;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x000358A4 File Offset: 0x00033AA4
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.stream != null)
				{
					if (this.downloadManager != null)
					{
						this.downloadManager.Remove(this.host);
					}
					this.stream.Close();
				}
				this.stream = null;
				GC.SuppressFinalize(this);
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00035908 File Offset: 0x00033B08
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0003591C File Offset: 0x00033B1C
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00035930 File Offset: 0x00033B30
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.stream.EndRead(asyncResult);
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0003593E File Offset: 0x00033B3E
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.stream.EndWrite(asyncResult);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0003594C File Offset: 0x00033B4C
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00035959 File Offset: 0x00033B59
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.stream.Read(buffer, offset, count);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00035969 File Offset: 0x00033B69
		public override int ReadByte()
		{
			return this.stream.ReadByte();
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00035976 File Offset: 0x00033B76
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00035985 File Offset: 0x00033B85
		public override void SetLength(long value)
		{
			this.stream.SetLength(value);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00035993 File Offset: 0x00033B93
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x000359A3 File Offset: 0x00033BA3
		public override void WriteByte(byte value)
		{
			this.stream.WriteByte(value);
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x000359B1 File Offset: 0x00033BB1
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000BAE RID: 2990 RVA: 0x000359BE File Offset: 0x00033BBE
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x000359CB File Offset: 0x00033BCB
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x000359D8 File Offset: 0x00033BD8
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x000359E5 File Offset: 0x00033BE5
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x000359F2 File Offset: 0x00033BF2
		public override long Position
		{
			get
			{
				return this.stream.Position;
			}
			set
			{
				this.stream.Position = value;
			}
		}

		// Token: 0x040004EC RID: 1260
		protected Stream stream;

		// Token: 0x040004ED RID: 1261
		private XmlDownloadManager downloadManager;

		// Token: 0x040004EE RID: 1262
		private string host;
	}
}
