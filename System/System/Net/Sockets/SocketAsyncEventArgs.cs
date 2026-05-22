using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Net.Sockets
{
	/// <summary>Represents an asynchronous socket operation.</summary>
	// Token: 0x020005DA RID: 1498
	public class SocketAsyncEventArgs : EventArgs, IDisposable
	{
		/// <summary>Gets or sets the socket to use or the socket created for accepting a connection with an asynchronous socket method.</summary>
		/// <returns>The <see cref="T:System.Net.Sockets.Socket" /> to use or the socket created for accepting a connection with an asynchronous socket method.</returns>
		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x0600280A RID: 10250 RVA: 0x0009E8EB File Offset: 0x0009CAEB
		// (set) Token: 0x0600280B RID: 10251 RVA: 0x0009E8F3 File Offset: 0x0009CAF3
		public Socket AcceptSocket { get; set; }

		/// <summary>Gets the number of bytes transferred in the socket operation.</summary>
		/// <returns>An <see cref="T:System.Int32" /> that contains the number of bytes transferred in the socket operation.</returns>
		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x0009E8FC File Offset: 0x0009CAFC
		// (set) Token: 0x0600280D RID: 10253 RVA: 0x0009E904 File Offset: 0x0009CB04
		public int BytesTransferred { get; private set; }

		/// <summary>Gets the type of socket operation most recently performed with this context object.</summary>
		/// <returns>A <see cref="T:System.Net.Sockets.SocketAsyncOperation" /> instance that indicates the type of socket operation most recently performed with this context object.</returns>
		// Token: 0x170008DE RID: 2270
		// (set) Token: 0x0600280E RID: 10254 RVA: 0x0009E90D File Offset: 0x0009CB0D
		private SocketAsyncOperation LastOperation
		{
			[CompilerGenerated]
			set
			{
				this.<LastOperation>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets the remote IP endpoint for an asynchronous operation.</summary>
		/// <returns>An <see cref="T:System.Net.EndPoint" /> that represents the remote IP endpoint for an asynchronous operation.</returns>
		// Token: 0x170008DF RID: 2271
		// (set) Token: 0x0600280F RID: 10255 RVA: 0x0009E916 File Offset: 0x0009CB16
		public EndPoint RemoteEndPoint
		{
			set
			{
				this.remote_ep = value;
			}
		}

		/// <summary>Gets or sets the size, in bytes, of the data block used in the send operation.</summary>
		/// <returns>An <see cref="T:System.Int32" /> that contains the size, in bytes, of the data block used in the send operation.</returns>
		// Token: 0x170008E0 RID: 2272
		// (set) Token: 0x06002810 RID: 10256 RVA: 0x0009E91F File Offset: 0x0009CB1F
		[MonoTODO("unused property")]
		public int SendPacketsSendSize
		{
			[CompilerGenerated]
			set
			{
				this.<SendPacketsSendSize>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets the result of the asynchronous socket operation.</summary>
		/// <returns>A <see cref="T:System.Net.Sockets.SocketError" /> that represents the result of the asynchronous socket operation.</returns>
		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x0009E928 File Offset: 0x0009CB28
		// (set) Token: 0x06002812 RID: 10258 RVA: 0x0009E930 File Offset: 0x0009CB30
		public SocketError SocketError { get; set; }

		/// <summary>Gets the results of an asynchronous socket operation or sets the behavior of an asynchronous operation.</summary>
		/// <returns>A <see cref="T:System.Net.Sockets.SocketFlags" /> that represents the results of an asynchronous socket operation.</returns>
		// Token: 0x170008E2 RID: 2274
		// (set) Token: 0x06002813 RID: 10259 RVA: 0x0009E939 File Offset: 0x0009CB39
		public SocketFlags SocketFlags
		{
			[CompilerGenerated]
			set
			{
				this.<SocketFlags>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets a user or application object associated with this asynchronous socket operation.</summary>
		/// <returns>An object that represents the user or application object associated with this asynchronous socket operation.</returns>
		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06002814 RID: 10260 RVA: 0x0009E942 File Offset: 0x0009CB42
		// (set) Token: 0x06002815 RID: 10261 RVA: 0x0009E94A File Offset: 0x0009CB4A
		public object UserToken { get; set; }

		/// <summary>The event used to complete an asynchronous operation.</summary>
		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06002816 RID: 10262 RVA: 0x0009E954 File Offset: 0x0009CB54
		// (remove) Token: 0x06002817 RID: 10263 RVA: 0x0009E98C File Offset: 0x0009CB8C
		public event EventHandler<SocketAsyncEventArgs> Completed;

		/// <summary>Creates an empty <see cref="T:System.Net.Sockets.SocketAsyncEventArgs" /> instance.</summary>
		/// <exception cref="T:System.NotSupportedException">The platform is not supported. </exception>
		// Token: 0x06002818 RID: 10264 RVA: 0x0009E9C1 File Offset: 0x0009CBC1
		public SocketAsyncEventArgs()
		{
			this.SendPacketsSendSize = -1;
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x0009E9DB File Offset: 0x0009CBDB
		internal SocketAsyncEventArgs(bool flowExecutionContext)
		{
		}

		// Token: 0x0600281A RID: 10266 RVA: 0x0009E9F0 File Offset: 0x0009CBF0
		~SocketAsyncEventArgs()
		{
			this.Dispose(false);
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x0009EA20 File Offset: 0x0009CC20
		private void Dispose(bool disposing)
		{
			this.disposed = true;
			if (disposing)
			{
				int num = this.in_progress;
				return;
			}
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Sockets.SocketAsyncEventArgs" /> instance and optionally disposes of the managed resources.</summary>
		// Token: 0x0600281C RID: 10268 RVA: 0x0009EA36 File Offset: 0x0009CC36
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x0009EA45 File Offset: 0x0009CC45
		internal void SetBytesTransferred(int value)
		{
			this.BytesTransferred = value;
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x0600281E RID: 10270 RVA: 0x0009EA4E File Offset: 0x0009CC4E
		internal Socket CurrentSocket
		{
			get
			{
				return this.current_socket;
			}
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x0009EA56 File Offset: 0x0009CC56
		internal void SetCurrentSocket(Socket socket)
		{
			this.current_socket = socket;
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x0009EA5F File Offset: 0x0009CC5F
		internal void SetLastOperation(SocketAsyncOperation op)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("System.Net.Sockets.SocketAsyncEventArgs");
			}
			if (Interlocked.Exchange(ref this.in_progress, 1) != 0)
			{
				throw new InvalidOperationException("Operation already in progress");
			}
			this.LastOperation = op;
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x0009EA94 File Offset: 0x0009CC94
		internal void Complete_internal()
		{
			this.in_progress = 0;
			this.OnCompleted(this);
		}

		/// <summary>Represents a method that is called when an asynchronous operation completes.</summary>
		/// <param name="e">The event that is signaled.</param>
		// Token: 0x06002822 RID: 10274 RVA: 0x0009EAA8 File Offset: 0x0009CCA8
		protected virtual void OnCompleted(SocketAsyncEventArgs e)
		{
			if (e == null)
			{
				return;
			}
			EventHandler<SocketAsyncEventArgs> completed = e.Completed;
			if (completed != null)
			{
				completed(e.current_socket, e);
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x0009EAD0 File Offset: 0x0009CCD0
		public Memory<byte> MemoryBuffer
		{
			get
			{
				return this._buffer;
			}
		}

		/// <summary>Gets the offset, in bytes, into the data buffer referenced by the <see cref="P:System.Net.Sockets.SocketAsyncEventArgs.Buffer" /> property.</summary>
		/// <returns>An <see cref="T:System.Int32" /> that contains the offset, in bytes, into the data buffer referenced by the <see cref="P:System.Net.Sockets.SocketAsyncEventArgs.Buffer" /> property.</returns>
		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x0009EAD8 File Offset: 0x0009CCD8
		public int Offset
		{
			get
			{
				return this._offset;
			}
		}

		/// <summary>Gets the maximum amount of data, in bytes, to send or receive in an asynchronous operation.</summary>
		/// <returns>An <see cref="T:System.Int32" /> that contains the maximum amount of data, in bytes, to send or receive.</returns>
		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x0009EAE0 File Offset: 0x0009CCE0
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		/// <summary>Gets or sets an array of data buffers to use with an asynchronous socket method.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> that represents an array of data buffers to use with an asynchronous socket method.</returns>
		/// <exception cref="T:System.ArgumentException">There are ambiguous buffers specified on a set operation. This exception occurs if the <see cref="P:System.Net.Sockets.SocketAsyncEventArgs.Buffer" /> property has been set to a non-null value and an attempt was made to set the <see cref="P:System.Net.Sockets.SocketAsyncEventArgs.BufferList" /> property to a non-null value.</exception>
		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06002826 RID: 10278 RVA: 0x0009EAE8 File Offset: 0x0009CCE8
		public IList<ArraySegment<byte>> BufferList
		{
			get
			{
				return this._bufferList;
			}
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x0009EAF0 File Offset: 0x0009CCF0
		public void SetBuffer(Memory<byte> buffer)
		{
			if (buffer.Length != 0 && this._bufferList != null)
			{
				throw new ArgumentException(SR.Format("Buffer and BufferList properties cannot both be non-null.", "BufferList"));
			}
			this._buffer = buffer;
			this._offset = 0;
			this._count = buffer.Length;
			this._bufferIsExplicitArray = false;
		}

		// Token: 0x04001A73 RID: 6771
		private bool disposed;

		// Token: 0x04001A74 RID: 6772
		internal volatile int in_progress;

		// Token: 0x04001A75 RID: 6773
		private EndPoint remote_ep;

		// Token: 0x04001A76 RID: 6774
		private Socket current_socket;

		// Token: 0x04001A77 RID: 6775
		internal SocketAsyncResult socket_async_result = new SocketAsyncResult();

		// Token: 0x04001A85 RID: 6789
		private Memory<byte> _buffer;

		// Token: 0x04001A86 RID: 6790
		private int _offset;

		// Token: 0x04001A87 RID: 6791
		private int _count;

		// Token: 0x04001A88 RID: 6792
		private bool _bufferIsExplicitArray;

		// Token: 0x04001A89 RID: 6793
		private IList<ArraySegment<byte>> _bufferList;

		// Token: 0x04001A8A RID: 6794
		private List<ArraySegment<byte>> _bufferListInternal;
	}
}
