using System;
using System.IO;
using System.Threading;

namespace System.Net
{
	// Token: 0x020003F9 RID: 1017
	internal class ClosableStream : DelegatedStream
	{
		// Token: 0x06001A2A RID: 6698 RVA: 0x00069A3F File Offset: 0x00067C3F
		internal ClosableStream(Stream stream, EventHandler onClose)
			: base(stream)
		{
			this._onClose = onClose;
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x00069A4F File Offset: 0x00067C4F
		public override void Close()
		{
			if (Interlocked.Increment(ref this._closed) == 1)
			{
				EventHandler onClose = this._onClose;
				if (onClose == null)
				{
					return;
				}
				onClose(this, new EventArgs());
			}
		}

		// Token: 0x04000F2B RID: 3883
		private readonly EventHandler _onClose;

		// Token: 0x04000F2C RID: 3884
		private int _closed;
	}
}
