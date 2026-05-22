using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x02000419 RID: 1049
	internal class NetworkStreamWrapper : Stream
	{
		// Token: 0x06001B73 RID: 7027 RVA: 0x0006F69E File Offset: 0x0006D89E
		internal NetworkStreamWrapper(TcpClient client)
		{
			this._client = client;
			this._networkStream = client.GetStream();
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x0006F6B9 File Offset: 0x0006D8B9
		protected bool UsingSecureStream
		{
			get
			{
				return this._networkStream is TlsStream;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001B75 RID: 7029 RVA: 0x0006F6C9 File Offset: 0x0006D8C9
		internal IPAddress ServerAddress
		{
			get
			{
				return ((IPEndPoint)this.Socket.RemoteEndPoint).Address;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001B76 RID: 7030 RVA: 0x0006F6E0 File Offset: 0x0006D8E0
		internal Socket Socket
		{
			get
			{
				return this._client.Client;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001B77 RID: 7031 RVA: 0x0006F6ED File Offset: 0x0006D8ED
		// (set) Token: 0x06001B78 RID: 7032 RVA: 0x0006F6F5 File Offset: 0x0006D8F5
		internal NetworkStream NetworkStream
		{
			get
			{
				return this._networkStream;
			}
			set
			{
				this._networkStream = value;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001B79 RID: 7033 RVA: 0x0006F6FE File Offset: 0x0006D8FE
		public override bool CanRead
		{
			get
			{
				return this._networkStream.CanRead;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001B7A RID: 7034 RVA: 0x0006F70B File Offset: 0x0006D90B
		public override bool CanSeek
		{
			get
			{
				return this._networkStream.CanSeek;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001B7B RID: 7035 RVA: 0x0006F718 File Offset: 0x0006D918
		public override bool CanWrite
		{
			get
			{
				return this._networkStream.CanWrite;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001B7C RID: 7036 RVA: 0x0006F725 File Offset: 0x0006D925
		public override bool CanTimeout
		{
			get
			{
				return this._networkStream.CanTimeout;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001B7D RID: 7037 RVA: 0x0006F732 File Offset: 0x0006D932
		// (set) Token: 0x06001B7E RID: 7038 RVA: 0x0006F73F File Offset: 0x0006D93F
		public override int ReadTimeout
		{
			get
			{
				return this._networkStream.ReadTimeout;
			}
			set
			{
				this._networkStream.ReadTimeout = value;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001B7F RID: 7039 RVA: 0x0006F74D File Offset: 0x0006D94D
		// (set) Token: 0x06001B80 RID: 7040 RVA: 0x0006F75A File Offset: 0x0006D95A
		public override int WriteTimeout
		{
			get
			{
				return this._networkStream.WriteTimeout;
			}
			set
			{
				this._networkStream.WriteTimeout = value;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001B81 RID: 7041 RVA: 0x0006F768 File Offset: 0x0006D968
		public override long Length
		{
			get
			{
				return this._networkStream.Length;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x0006F775 File Offset: 0x0006D975
		// (set) Token: 0x06001B83 RID: 7043 RVA: 0x0006F782 File Offset: 0x0006D982
		public override long Position
		{
			get
			{
				return this._networkStream.Position;
			}
			set
			{
				this._networkStream.Position = value;
			}
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x0006F790 File Offset: 0x0006D990
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._networkStream.Seek(offset, origin);
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x0006F79F File Offset: 0x0006D99F
		public override int Read(byte[] buffer, int offset, int size)
		{
			return this._networkStream.Read(buffer, offset, size);
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x0006F7AF File Offset: 0x0006D9AF
		public override void Write(byte[] buffer, int offset, int size)
		{
			this._networkStream.Write(buffer, offset, size);
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x0006F7C0 File Offset: 0x0006D9C0
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.CloseSocket();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x0006F7F0 File Offset: 0x0006D9F0
		internal void CloseSocket()
		{
			this._networkStream.Close();
			this._client.Dispose();
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x0006F808 File Offset: 0x0006DA08
		public void Close(int timeout)
		{
			this._networkStream.Close(timeout);
			this._client.Dispose();
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x0006F821 File Offset: 0x0006DA21
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			return this._networkStream.BeginRead(buffer, offset, size, callback, state);
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x0006F835 File Offset: 0x0006DA35
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this._networkStream.EndRead(asyncResult);
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x0006F843 File Offset: 0x0006DA43
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this._networkStream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x0006F855 File Offset: 0x0006DA55
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			return this._networkStream.BeginWrite(buffer, offset, size, callback, state);
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x0006F869 File Offset: 0x0006DA69
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this._networkStream.EndWrite(asyncResult);
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x0006F877 File Offset: 0x0006DA77
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this._networkStream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x0006F889 File Offset: 0x0006DA89
		public override void Flush()
		{
			this._networkStream.Flush();
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x0006F896 File Offset: 0x0006DA96
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this._networkStream.FlushAsync(cancellationToken);
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x0006F8A4 File Offset: 0x0006DAA4
		public override void SetLength(long value)
		{
			this._networkStream.SetLength(value);
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x0006F8B2 File Offset: 0x0006DAB2
		internal void SetSocketTimeoutOption(int timeout)
		{
			this._networkStream.ReadTimeout = timeout;
			this._networkStream.WriteTimeout = timeout;
		}

		// Token: 0x0400103B RID: 4155
		private TcpClient _client;

		// Token: 0x0400103C RID: 4156
		private NetworkStream _networkStream;
	}
}
