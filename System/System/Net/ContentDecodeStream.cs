using System;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x020004F4 RID: 1268
	internal class ContentDecodeStream : WebReadStream
	{
		// Token: 0x060020F3 RID: 8435 RVA: 0x00083D3C File Offset: 0x00081F3C
		public static ContentDecodeStream Create(WebOperation operation, Stream innerStream, ContentDecodeStream.Mode mode)
		{
			Stream stream;
			if (mode == ContentDecodeStream.Mode.GZip)
			{
				stream = new GZipStream(innerStream, CompressionMode.Decompress);
			}
			else
			{
				stream = new DeflateStream(innerStream, CompressionMode.Decompress);
			}
			return new ContentDecodeStream(operation, stream, innerStream);
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060020F4 RID: 8436 RVA: 0x00083D66 File Offset: 0x00081F66
		private Stream OriginalInnerStream { get; }

		// Token: 0x060020F5 RID: 8437 RVA: 0x00083D6E File Offset: 0x00081F6E
		private ContentDecodeStream(WebOperation operation, Stream decodeStream, Stream originalInnerStream)
			: base(operation, decodeStream)
		{
			this.OriginalInnerStream = originalInnerStream;
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x00083D7F File Offset: 0x00081F7F
		protected override Task<int> ProcessReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
		{
			return base.InnerStream.ReadAsync(buffer, offset, size, cancellationToken);
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x00083D94 File Offset: 0x00081F94
		internal override Task FinishReading(CancellationToken cancellationToken)
		{
			WebReadStream webReadStream = this.OriginalInnerStream as WebReadStream;
			if (webReadStream != null)
			{
				return webReadStream.FinishReading(cancellationToken);
			}
			return Task.CompletedTask;
		}

		// Token: 0x020004F5 RID: 1269
		internal enum Mode
		{
			// Token: 0x04001508 RID: 5384
			GZip,
			// Token: 0x04001509 RID: 5385
			Deflate
		}
	}
}
