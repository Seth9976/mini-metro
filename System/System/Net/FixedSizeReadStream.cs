using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x02000507 RID: 1287
	internal class FixedSizeReadStream : WebReadStream
	{
		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x000865CB File Offset: 0x000847CB
		public long ContentLength { get; }

		// Token: 0x06002194 RID: 8596 RVA: 0x000865D3 File Offset: 0x000847D3
		public FixedSizeReadStream(WebOperation operation, Stream innerStream, long contentLength)
			: base(operation, innerStream)
		{
			this.ContentLength = contentLength;
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x000865E4 File Offset: 0x000847E4
		protected override async Task<int> ProcessReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			long num = this.ContentLength - this.position;
			int num2;
			if (num == 0L)
			{
				num2 = 0;
			}
			else
			{
				int num3 = (int)Math.Min(num, (long)size);
				int num4 = await base.InnerStream.ReadAsync(buffer, offset, num3, cancellationToken).ConfigureAwait(false);
				if (num4 <= 0)
				{
					num2 = num4;
				}
				else
				{
					this.position += (long)num4;
					num2 = num4;
				}
			}
			return num2;
		}

		// Token: 0x04001538 RID: 5432
		private long position;
	}
}
