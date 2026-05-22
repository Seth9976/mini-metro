using System;

namespace Mono.Net.Security
{
	// Token: 0x02000074 RID: 116
	internal abstract class AsyncReadOrWriteRequest : AsyncProtocolRequest
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00005663 File Offset: 0x00003863
		protected BufferOffsetSize UserBuffer { get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000566B File Offset: 0x0000386B
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00005673 File Offset: 0x00003873
		protected int CurrentSize { get; set; }

		// Token: 0x06000150 RID: 336 RVA: 0x0000567C File Offset: 0x0000387C
		public AsyncReadOrWriteRequest(MobileAuthenticatedStream parent, bool sync, byte[] buffer, int offset, int size)
			: base(parent, sync)
		{
			this.UserBuffer = new BufferOffsetSize(buffer, offset, size);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00005696 File Offset: 0x00003896
		public override string ToString()
		{
			return string.Format("[{0}: {1}]", base.Name, this.UserBuffer);
		}
	}
}
