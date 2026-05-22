using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Net.Sockets
{
	// Token: 0x020005DB RID: 1499
	[StructLayout(0)]
	internal sealed class SocketAsyncResult : IOAsyncResult
	{
		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06002828 RID: 10280 RVA: 0x0009EB45 File Offset: 0x0009CD45
		public IntPtr Handle
		{
			get
			{
				if (this.socket == null)
				{
					return IntPtr.Zero;
				}
				return this.socket.Handle;
			}
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x0009EB60 File Offset: 0x0009CD60
		public SocketAsyncResult()
		{
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x0009EB68 File Offset: 0x0009CD68
		public void Init(Socket socket, AsyncCallback callback, object state, SocketOperation operation)
		{
			base.Init(callback, state);
			this.socket = socket;
			this.operation = operation;
			this.DelayedException = null;
			this.EndPoint = null;
			this.Buffer = null;
			this.Offset = 0;
			this.Size = 0;
			this.SockFlags = SocketFlags.None;
			this.AcceptSocket = null;
			this.Addresses = null;
			this.Port = 0;
			this.Buffers = null;
			this.ReuseSocket = false;
			this.CurrentAddress = 0;
			this.AcceptedSocket = null;
			this.Total = 0;
			this.error = 0;
			this.EndCalled = 0;
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x0009EC01 File Offset: 0x0009CE01
		public SocketAsyncResult(Socket socket, AsyncCallback callback, object state, SocketOperation operation)
			: base(callback, state)
		{
			this.socket = socket;
			this.operation = operation;
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x0600282C RID: 10284 RVA: 0x0009EC1C File Offset: 0x0009CE1C
		public SocketError ErrorCode
		{
			get
			{
				SocketException ex = this.DelayedException as SocketException;
				if (ex != null)
				{
					return ex.SocketErrorCode;
				}
				if (this.error != 0)
				{
					return (SocketError)this.error;
				}
				return SocketError.Success;
			}
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x0009EC4F File Offset: 0x0009CE4F
		public void CheckIfThrowDelayedException()
		{
			if (this.DelayedException != null)
			{
				this.socket.is_connected = false;
				throw this.DelayedException;
			}
			if (this.error != 0)
			{
				this.socket.is_connected = false;
				throw new SocketException(this.error);
			}
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x0009EC8C File Offset: 0x0009CE8C
		internal override void CompleteDisposed()
		{
			this.Complete();
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x0009EC94 File Offset: 0x0009CE94
		public void Complete()
		{
			if (this.operation != SocketOperation.Receive && this.socket.CleanedUp)
			{
				this.DelayedException = new ObjectDisposedException(this.socket.GetType().ToString());
			}
			base.IsCompleted = true;
			Socket socket = this.socket;
			SocketOperation socketOperation = this.operation;
			if (!base.CompletedSynchronously && base.AsyncCallback != null)
			{
				ThreadPool.UnsafeQueueUserWorkItem(delegate(object state)
				{
					((SocketAsyncResult)state).AsyncCallback((SocketAsyncResult)state);
				}, this);
			}
			switch (socketOperation)
			{
			case SocketOperation.Accept:
			case SocketOperation.Receive:
			case SocketOperation.ReceiveFrom:
			case SocketOperation.ReceiveGeneric:
				socket.ReadSem.Release();
				return;
			case SocketOperation.Connect:
			case SocketOperation.RecvJustCallback:
			case SocketOperation.SendJustCallback:
			case SocketOperation.Disconnect:
			case SocketOperation.AcceptReceive:
				break;
			case SocketOperation.Send:
			case SocketOperation.SendTo:
			case SocketOperation.SendGeneric:
				socket.WriteSem.Release();
				break;
			default:
				return;
			}
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x0009ED6D File Offset: 0x0009CF6D
		public void Complete(bool synch)
		{
			base.CompletedSynchronously = synch;
			this.Complete();
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x0009ED7C File Offset: 0x0009CF7C
		public void Complete(int total)
		{
			this.Total = total;
			this.Complete();
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x0009ED8B File Offset: 0x0009CF8B
		public void Complete(Exception e, bool synch)
		{
			this.DelayedException = e;
			base.CompletedSynchronously = synch;
			this.Complete();
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x0009EDA1 File Offset: 0x0009CFA1
		public void Complete(Exception e)
		{
			this.DelayedException = e;
			this.Complete();
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x0009EDB0 File Offset: 0x0009CFB0
		public void Complete(Socket s)
		{
			this.AcceptedSocket = s;
			this.Complete();
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x0009EDBF File Offset: 0x0009CFBF
		public void Complete(Socket s, int total)
		{
			this.AcceptedSocket = s;
			this.Total = total;
			this.Complete();
		}

		// Token: 0x04001A8B RID: 6795
		public Socket socket;

		// Token: 0x04001A8C RID: 6796
		public SocketOperation operation;

		// Token: 0x04001A8D RID: 6797
		private Exception DelayedException;

		// Token: 0x04001A8E RID: 6798
		public EndPoint EndPoint;

		// Token: 0x04001A8F RID: 6799
		public Memory<byte> Buffer;

		// Token: 0x04001A90 RID: 6800
		public int Offset;

		// Token: 0x04001A91 RID: 6801
		public int Size;

		// Token: 0x04001A92 RID: 6802
		public SocketFlags SockFlags;

		// Token: 0x04001A93 RID: 6803
		public Socket AcceptSocket;

		// Token: 0x04001A94 RID: 6804
		public IPAddress[] Addresses;

		// Token: 0x04001A95 RID: 6805
		public int Port;

		// Token: 0x04001A96 RID: 6806
		public IList<ArraySegment<byte>> Buffers;

		// Token: 0x04001A97 RID: 6807
		public bool ReuseSocket;

		// Token: 0x04001A98 RID: 6808
		public int CurrentAddress;

		// Token: 0x04001A99 RID: 6809
		public Socket AcceptedSocket;

		// Token: 0x04001A9A RID: 6810
		public int Total;

		// Token: 0x04001A9B RID: 6811
		internal int error;

		// Token: 0x04001A9C RID: 6812
		public int EndCalled;
	}
}
