using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Mono.Security.Interface;

namespace Mono.Net.Security
{
	// Token: 0x02000079 RID: 121
	internal abstract class MobileAuthenticatedStream : AuthenticatedStream, IDisposable
	{
		// Token: 0x06000163 RID: 355 RVA: 0x00005C84 File Offset: 0x00003E84
		public MobileAuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MobileTlsProvider provider)
			: base(innerStream, leaveInnerStreamOpen)
		{
			this.SslStream = owner;
			this.Settings = settings;
			this.Provider = provider;
			this.readBuffer = new BufferOffsetSize2(16500);
			this.writeBuffer = new BufferOffsetSize2(16384);
			this.operation = MobileAuthenticatedStream.Operation.None;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00005CF5 File Offset: 0x00003EF5
		public SslStream SslStream { get; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00005CFD File Offset: 0x00003EFD
		public MonoTlsSettings Settings { get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00005D05 File Offset: 0x00003F05
		public MobileTlsProvider Provider { get; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00005D0D File Offset: 0x00003F0D
		// (set) Token: 0x06000168 RID: 360 RVA: 0x00005D15 File Offset: 0x00003F15
		internal string TargetHost { get; private set; }

		// Token: 0x06000169 RID: 361 RVA: 0x00005D20 File Offset: 0x00003F20
		internal void CheckThrow(bool authSuccessCheck, bool shutdownCheck = false)
		{
			if (this.lastException != null)
			{
				this.lastException.Throw();
			}
			if (authSuccessCheck && !this.IsAuthenticated)
			{
				throw new InvalidOperationException("This operation is only allowed using a successfully authenticated context.");
			}
			if (shutdownCheck && this.shutdown)
			{
				throw new InvalidOperationException("Write operations are not allowed after the channel was shutdown.");
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00005D6C File Offset: 0x00003F6C
		internal static Exception GetSSPIException(Exception e)
		{
			if (e is OperationCanceledException || e is IOException || e is ObjectDisposedException || e is AuthenticationException || e is NotSupportedException)
			{
				return e;
			}
			return new AuthenticationException("Authentication failed, see inner exception.", e);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00005DA3 File Offset: 0x00003FA3
		internal static Exception GetIOException(Exception e, string message)
		{
			if (e is OperationCanceledException || e is IOException || e is ObjectDisposedException || e is AuthenticationException || e is NotSupportedException)
			{
				return e;
			}
			return new IOException(message, e);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00005DD6 File Offset: 0x00003FD6
		internal static Exception GetInternalError()
		{
			throw new InvalidOperationException("Internal error.");
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00005DE2 File Offset: 0x00003FE2
		internal static Exception GetInvalidNestedCallException()
		{
			throw new InvalidOperationException("Invalid nested call.");
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00005DF0 File Offset: 0x00003FF0
		internal ExceptionDispatchInfo SetException(Exception e)
		{
			ExceptionDispatchInfo exceptionDispatchInfo = ExceptionDispatchInfo.Capture(e);
			return Interlocked.CompareExchange<ExceptionDispatchInfo>(ref this.lastException, exceptionDispatchInfo, null) ?? exceptionDispatchInfo;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00005E18 File Offset: 0x00004018
		public void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
			MonoSslClientAuthenticationOptions monoSslClientAuthenticationOptions = new MonoSslClientAuthenticationOptions
			{
				TargetHost = targetHost,
				ClientCertificates = clientCertificates,
				EnabledSslProtocols = enabledSslProtocols,
				CertificateRevocationCheckMode = (checkCertificateRevocation ? X509RevocationMode.Online : X509RevocationMode.NoCheck),
				EncryptionPolicy = EncryptionPolicy.RequireEncryption
			};
			Task task = this.ProcessAuthentication(true, monoSslClientAuthenticationOptions, CancellationToken.None);
			try
			{
				task.Wait();
			}
			catch (Exception ex)
			{
				throw HttpWebRequest.FlattenException(ex);
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00005E84 File Offset: 0x00004084
		public void AuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
			MonoSslServerAuthenticationOptions monoSslServerAuthenticationOptions = new MonoSslServerAuthenticationOptions
			{
				ServerCertificate = serverCertificate,
				ClientCertificateRequired = clientCertificateRequired,
				EnabledSslProtocols = enabledSslProtocols,
				CertificateRevocationCheckMode = (checkCertificateRevocation ? X509RevocationMode.Online : X509RevocationMode.NoCheck),
				EncryptionPolicy = EncryptionPolicy.RequireEncryption
			};
			Task task = this.ProcessAuthentication(true, monoSslServerAuthenticationOptions, CancellationToken.None);
			try
			{
				task.Wait();
			}
			catch (Exception ex)
			{
				throw HttpWebRequest.FlattenException(ex);
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00005EF0 File Offset: 0x000040F0
		public Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
			MonoSslClientAuthenticationOptions monoSslClientAuthenticationOptions = new MonoSslClientAuthenticationOptions
			{
				TargetHost = targetHost,
				ClientCertificates = clientCertificates,
				EnabledSslProtocols = enabledSslProtocols,
				CertificateRevocationCheckMode = (checkCertificateRevocation ? X509RevocationMode.Online : X509RevocationMode.NoCheck),
				EncryptionPolicy = EncryptionPolicy.RequireEncryption
			};
			return this.ProcessAuthentication(false, monoSslClientAuthenticationOptions, CancellationToken.None);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00005F3C File Offset: 0x0000413C
		private async Task ProcessAuthentication(bool runSynchronously, MonoSslAuthenticationOptions options, CancellationToken cancellationToken)
		{
			if (options.ServerMode)
			{
				if (options.ServerCertificate == null && options.ServerCertSelectionDelegate == null)
				{
					throw new ArgumentException("ServerCertificate");
				}
			}
			else
			{
				if (options.TargetHost == null)
				{
					throw new ArgumentException("TargetHost");
				}
				if (options.TargetHost.Length == 0)
				{
					options.TargetHost = "?" + Interlocked.Increment(ref MobileAuthenticatedStream.uniqueNameInteger).ToString(NumberFormatInfo.InvariantInfo);
				}
				this.TargetHost = options.TargetHost;
			}
			if (this.lastException != null)
			{
				this.lastException.Throw();
			}
			AsyncHandshakeRequest asyncHandshakeRequest = new AsyncHandshakeRequest(this, runSynchronously);
			if (Interlocked.CompareExchange<AsyncProtocolRequest>(ref this.asyncHandshakeRequest, asyncHandshakeRequest, null) != null)
			{
				throw MobileAuthenticatedStream.GetInvalidNestedCallException();
			}
			if (Interlocked.CompareExchange<AsyncProtocolRequest>(ref this.asyncReadRequest, asyncHandshakeRequest, null) != null)
			{
				throw MobileAuthenticatedStream.GetInvalidNestedCallException();
			}
			if (Interlocked.CompareExchange<AsyncProtocolRequest>(ref this.asyncWriteRequest, asyncHandshakeRequest, null) != null)
			{
				throw MobileAuthenticatedStream.GetInvalidNestedCallException();
			}
			AsyncProtocolResult asyncProtocolResult;
			try
			{
				object obj = this.ioLock;
				lock (obj)
				{
					if (this.xobileTlsContext != null)
					{
						throw new InvalidOperationException();
					}
					this.readBuffer.Reset();
					this.writeBuffer.Reset();
					this.xobileTlsContext = this.CreateContext(options);
				}
				try
				{
					asyncProtocolResult = await asyncHandshakeRequest.StartOperation(cancellationToken).ConfigureAwait(false);
				}
				catch (Exception ex)
				{
					asyncProtocolResult = new AsyncProtocolResult(this.SetException(MobileAuthenticatedStream.GetSSPIException(ex)));
				}
			}
			finally
			{
				object obj = this.ioLock;
				bool flag = false;
				try
				{
					Monitor.Enter(obj, ref flag);
					this.readBuffer.Reset();
					this.writeBuffer.Reset();
					this.asyncWriteRequest = null;
					this.asyncReadRequest = null;
					this.asyncHandshakeRequest = null;
				}
				finally
				{
					int num;
					if (num < 0 && flag)
					{
						Monitor.Exit(obj);
					}
				}
			}
			if (asyncProtocolResult.Error != null)
			{
				asyncProtocolResult.Error.Throw();
			}
		}

		// Token: 0x06000173 RID: 371
		protected abstract MobileTlsContext CreateContext(MonoSslAuthenticationOptions options);

		// Token: 0x06000174 RID: 372 RVA: 0x00005F98 File Offset: 0x00004198
		public override int Read(byte[] buffer, int offset, int count)
		{
			AsyncReadRequest asyncReadRequest = new AsyncReadRequest(this, true, buffer, offset, count);
			return this.StartOperation(MobileAuthenticatedStream.OperationType.Read, asyncReadRequest, CancellationToken.None).Result;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00005FC4 File Offset: 0x000041C4
		public override void Write(byte[] buffer, int offset, int count)
		{
			AsyncWriteRequest asyncWriteRequest = new AsyncWriteRequest(this, true, buffer, offset, count);
			this.StartOperation(MobileAuthenticatedStream.OperationType.Write, asyncWriteRequest, CancellationToken.None).Wait();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00005FF0 File Offset: 0x000041F0
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			AsyncReadRequest asyncReadRequest = new AsyncReadRequest(this, false, buffer, offset, count);
			return this.StartOperation(MobileAuthenticatedStream.OperationType.Read, asyncReadRequest, cancellationToken);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00006014 File Offset: 0x00004214
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			AsyncWriteRequest asyncWriteRequest = new AsyncWriteRequest(this, false, buffer, offset, count);
			return this.StartOperation(MobileAuthenticatedStream.OperationType.Write, asyncWriteRequest, cancellationToken);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00006038 File Offset: 0x00004238
		private async Task<int> StartOperation(MobileAuthenticatedStream.OperationType type, AsyncProtocolRequest asyncRequest, CancellationToken cancellationToken)
		{
			this.CheckThrow(true, type > MobileAuthenticatedStream.OperationType.Read);
			if (type == MobileAuthenticatedStream.OperationType.Read)
			{
				if (Interlocked.CompareExchange<AsyncProtocolRequest>(ref this.asyncReadRequest, asyncRequest, null) != null)
				{
					throw MobileAuthenticatedStream.GetInvalidNestedCallException();
				}
			}
			else if (type == MobileAuthenticatedStream.OperationType.Renegotiate)
			{
				if (Interlocked.CompareExchange<AsyncProtocolRequest>(ref this.asyncHandshakeRequest, asyncRequest, null) != null)
				{
					throw MobileAuthenticatedStream.GetInvalidNestedCallException();
				}
				if (Interlocked.CompareExchange<AsyncProtocolRequest>(ref this.asyncReadRequest, asyncRequest, null) != null)
				{
					throw MobileAuthenticatedStream.GetInvalidNestedCallException();
				}
				if (Interlocked.CompareExchange<AsyncProtocolRequest>(ref this.asyncWriteRequest, asyncRequest, null) != null)
				{
					throw MobileAuthenticatedStream.GetInvalidNestedCallException();
				}
			}
			else if (Interlocked.CompareExchange<AsyncProtocolRequest>(ref this.asyncWriteRequest, asyncRequest, null) != null)
			{
				throw MobileAuthenticatedStream.GetInvalidNestedCallException();
			}
			AsyncProtocolResult asyncProtocolResult;
			try
			{
				object obj = this.ioLock;
				lock (obj)
				{
					if (type == MobileAuthenticatedStream.OperationType.Read)
					{
						this.readBuffer.Reset();
					}
					else
					{
						this.writeBuffer.Reset();
					}
				}
				asyncProtocolResult = await asyncRequest.StartOperation(cancellationToken).ConfigureAwait(false);
			}
			catch (Exception ex)
			{
				asyncProtocolResult = new AsyncProtocolResult(this.SetException(MobileAuthenticatedStream.GetIOException(ex, asyncRequest.Name + " failed")));
			}
			finally
			{
				object obj = this.ioLock;
				bool flag = false;
				try
				{
					Monitor.Enter(obj, ref flag);
					if (type == MobileAuthenticatedStream.OperationType.Read)
					{
						this.readBuffer.Reset();
						this.asyncReadRequest = null;
					}
					else if (type == MobileAuthenticatedStream.OperationType.Renegotiate)
					{
						this.readBuffer.Reset();
						this.writeBuffer.Reset();
						this.asyncHandshakeRequest = null;
						this.asyncReadRequest = null;
						this.asyncWriteRequest = null;
					}
					else
					{
						this.writeBuffer.Reset();
						this.asyncWriteRequest = null;
					}
				}
				finally
				{
					int num;
					if (num < 0 && flag)
					{
						Monitor.Exit(obj);
					}
				}
			}
			if (asyncProtocolResult.Error != null)
			{
				asyncProtocolResult.Error.Throw();
			}
			return asyncProtocolResult.UserResult;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00006094 File Offset: 0x00004294
		internal int InternalRead(byte[] buffer, int offset, int size, out bool outWantMore)
		{
			int num;
			try
			{
				AsyncProtocolRequest asyncProtocolRequest = this.asyncHandshakeRequest ?? this.asyncReadRequest;
				ValueTuple<int, bool> valueTuple = this.InternalRead(asyncProtocolRequest, this.readBuffer, buffer, offset, size);
				int item = valueTuple.Item1;
				bool item2 = valueTuple.Item2;
				outWantMore = item2;
				num = item;
			}
			catch (Exception ex)
			{
				this.SetException(MobileAuthenticatedStream.GetIOException(ex, "InternalRead() failed"));
				outWantMore = false;
				num = -1;
			}
			return num;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00006108 File Offset: 0x00004308
		private ValueTuple<int, bool> InternalRead(AsyncProtocolRequest asyncRequest, BufferOffsetSize internalBuffer, byte[] buffer, int offset, int size)
		{
			if (asyncRequest == null)
			{
				throw new InvalidOperationException();
			}
			if (internalBuffer.Size == 0 && !internalBuffer.Complete)
			{
				internalBuffer.Offset = (internalBuffer.Size = 0);
				asyncRequest.RequestRead(size);
				return new ValueTuple<int, bool>(0, true);
			}
			int num = Math.Min(internalBuffer.Size, size);
			Buffer.BlockCopy(internalBuffer.Buffer, internalBuffer.Offset, buffer, offset, num);
			internalBuffer.Offset += num;
			internalBuffer.Size -= num;
			return new ValueTuple<int, bool>(num, !internalBuffer.Complete && num < size);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000061A4 File Offset: 0x000043A4
		internal bool InternalWrite(byte[] buffer, int offset, int size)
		{
			bool flag;
			try
			{
				AsyncProtocolRequest asyncProtocolRequest;
				switch (this.operation)
				{
				case MobileAuthenticatedStream.Operation.Handshake:
				case MobileAuthenticatedStream.Operation.Renegotiate:
					asyncProtocolRequest = this.asyncHandshakeRequest;
					goto IL_0057;
				case MobileAuthenticatedStream.Operation.Read:
					asyncProtocolRequest = this.asyncReadRequest;
					if (this.xobileTlsContext.PendingRenegotiation())
					{
						goto IL_0057;
					}
					goto IL_0057;
				case MobileAuthenticatedStream.Operation.Write:
				case MobileAuthenticatedStream.Operation.Close:
					asyncProtocolRequest = this.asyncWriteRequest;
					goto IL_0057;
				}
				throw MobileAuthenticatedStream.GetInternalError();
				IL_0057:
				if (asyncProtocolRequest == null && this.operation != MobileAuthenticatedStream.Operation.Close)
				{
					throw MobileAuthenticatedStream.GetInternalError();
				}
				flag = this.InternalWrite(asyncProtocolRequest, this.writeBuffer, buffer, offset, size);
			}
			catch (Exception ex)
			{
				this.SetException(MobileAuthenticatedStream.GetIOException(ex, "InternalWrite() failed"));
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00006258 File Offset: 0x00004458
		private bool InternalWrite(AsyncProtocolRequest asyncRequest, BufferOffsetSize2 internalBuffer, byte[] buffer, int offset, int size)
		{
			if (asyncRequest == null)
			{
				if (this.lastException != null)
				{
					return false;
				}
				if (Interlocked.Exchange(ref this.closeRequested, 1) == 0)
				{
					internalBuffer.Reset();
				}
				else if (internalBuffer.Remaining == 0)
				{
					throw new InvalidOperationException();
				}
			}
			internalBuffer.AppendData(buffer, offset, size);
			if (asyncRequest != null)
			{
				asyncRequest.RequestWrite();
			}
			return true;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000062AC File Offset: 0x000044AC
		internal async Task<int> InnerRead(bool sync, int requestedSize, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			int len = Math.Min(this.readBuffer.Remaining, requestedSize);
			if (len == 0)
			{
				throw new InvalidOperationException();
			}
			Task<int> task;
			if (sync)
			{
				task = Task.Run<int>(() => this.InnerStream.Read(this.readBuffer.Buffer, this.readBuffer.EndOffset, len));
			}
			else
			{
				task = base.InnerStream.ReadAsync(this.readBuffer.Buffer, this.readBuffer.EndOffset, len, cancellationToken);
			}
			int num = await task.ConfigureAwait(false);
			if (num >= 0)
			{
				this.readBuffer.Size += num;
				this.readBuffer.TotalBytes += num;
			}
			if (num == 0)
			{
				this.readBuffer.Complete = true;
				if (this.readBuffer.TotalBytes > 0)
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00006308 File Offset: 0x00004508
		internal async Task InnerWrite(bool sync, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (this.writeBuffer.Size != 0)
			{
				Task task;
				if (sync)
				{
					task = Task.Run(delegate
					{
						base.InnerStream.Write(this.writeBuffer.Buffer, this.writeBuffer.Offset, this.writeBuffer.Size);
					});
				}
				else
				{
					task = base.InnerStream.WriteAsync(this.writeBuffer.Buffer, this.writeBuffer.Offset, this.writeBuffer.Size);
				}
				await task.ConfigureAwait(false);
				this.writeBuffer.TotalBytes += this.writeBuffer.Size;
				BufferOffsetSize bufferOffsetSize = this.writeBuffer;
				BufferOffsetSize bufferOffsetSize2 = this.writeBuffer;
				int num = 0;
				bufferOffsetSize2.Size = num;
				bufferOffsetSize.Offset = num;
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000635C File Offset: 0x0000455C
		internal AsyncOperationStatus ProcessHandshake(AsyncOperationStatus status, bool renegotiate)
		{
			object obj = this.ioLock;
			AsyncOperationStatus asyncOperationStatus;
			lock (obj)
			{
				switch (this.operation)
				{
				case MobileAuthenticatedStream.Operation.None:
					if (renegotiate)
					{
						throw MobileAuthenticatedStream.GetInternalError();
					}
					this.operation = MobileAuthenticatedStream.Operation.Handshake;
					break;
				case MobileAuthenticatedStream.Operation.Handshake:
				case MobileAuthenticatedStream.Operation.Renegotiate:
					break;
				case MobileAuthenticatedStream.Operation.Authenticated:
					if (!renegotiate)
					{
						throw MobileAuthenticatedStream.GetInternalError();
					}
					this.operation = MobileAuthenticatedStream.Operation.Renegotiate;
					break;
				default:
					throw MobileAuthenticatedStream.GetInternalError();
				}
				switch (status)
				{
				case AsyncOperationStatus.Initialize:
					if (renegotiate)
					{
						this.xobileTlsContext.Renegotiate();
					}
					else
					{
						this.xobileTlsContext.StartHandshake();
					}
					asyncOperationStatus = AsyncOperationStatus.Continue;
					break;
				case AsyncOperationStatus.Continue:
				{
					AsyncOperationStatus asyncOperationStatus2 = AsyncOperationStatus.Continue;
					try
					{
						if (this.xobileTlsContext.ProcessHandshake())
						{
							this.xobileTlsContext.FinishHandshake();
							this.operation = MobileAuthenticatedStream.Operation.Authenticated;
							asyncOperationStatus2 = AsyncOperationStatus.Complete;
						}
					}
					catch (Exception ex)
					{
						this.SetException(MobileAuthenticatedStream.GetSSPIException(ex));
						base.Dispose();
						throw;
					}
					if (this.lastException != null)
					{
						this.lastException.Throw();
					}
					asyncOperationStatus = asyncOperationStatus2;
					break;
				}
				case AsyncOperationStatus.ReadDone:
					throw new IOException("Authentication failed because the remote party has closed the transport stream.");
				default:
					throw new InvalidOperationException();
				}
			}
			return asyncOperationStatus;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00006488 File Offset: 0x00004688
		[return: TupleElementNames(new string[] { "ret", "wantMore" })]
		internal ValueTuple<int, bool> ProcessRead(BufferOffsetSize userBuffer)
		{
			object obj = this.ioLock;
			ValueTuple<int, bool> valueTuple2;
			lock (obj)
			{
				if (this.operation != MobileAuthenticatedStream.Operation.Authenticated)
				{
					throw MobileAuthenticatedStream.GetInternalError();
				}
				this.operation = MobileAuthenticatedStream.Operation.Read;
				ValueTuple<int, bool> valueTuple = this.xobileTlsContext.Read(userBuffer.Buffer, userBuffer.Offset, userBuffer.Size);
				if (this.lastException != null)
				{
					this.lastException.Throw();
				}
				this.operation = MobileAuthenticatedStream.Operation.Authenticated;
				valueTuple2 = valueTuple;
			}
			return valueTuple2;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00006514 File Offset: 0x00004714
		[return: TupleElementNames(new string[] { "ret", "wantMore" })]
		internal ValueTuple<int, bool> ProcessWrite(BufferOffsetSize userBuffer)
		{
			object obj = this.ioLock;
			ValueTuple<int, bool> valueTuple2;
			lock (obj)
			{
				if (this.operation != MobileAuthenticatedStream.Operation.Authenticated)
				{
					throw MobileAuthenticatedStream.GetInternalError();
				}
				this.operation = MobileAuthenticatedStream.Operation.Write;
				ValueTuple<int, bool> valueTuple = this.xobileTlsContext.Write(userBuffer.Buffer, userBuffer.Offset, userBuffer.Size);
				if (this.lastException != null)
				{
					this.lastException.Throw();
				}
				this.operation = MobileAuthenticatedStream.Operation.Authenticated;
				valueTuple2 = valueTuple;
			}
			return valueTuple2;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000065A0 File Offset: 0x000047A0
		public override bool IsAuthenticated
		{
			get
			{
				object obj = this.ioLock;
				bool flag2;
				lock (obj)
				{
					flag2 = this.xobileTlsContext != null && this.lastException == null && this.xobileTlsContext.IsAuthenticated;
				}
				return flag2;
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x000065FC File Offset: 0x000047FC
		protected override void Dispose(bool disposing)
		{
			try
			{
				object obj = this.ioLock;
				lock (obj)
				{
					this.SetException(new ObjectDisposedException("MobileAuthenticatedStream"));
					if (this.xobileTlsContext != null)
					{
						this.xobileTlsContext.Dispose();
						this.xobileTlsContext = null;
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006678 File Offset: 0x00004878
		public override void Flush()
		{
			base.InnerStream.Flush();
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00006688 File Offset: 0x00004888
		public X509Certificate LocalCertificate
		{
			get
			{
				object obj = this.ioLock;
				X509Certificate internalLocalCertificate;
				lock (obj)
				{
					this.CheckThrow(true, false);
					internalLocalCertificate = this.InternalLocalCertificate;
				}
				return internalLocalCertificate;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000066D4 File Offset: 0x000048D4
		public X509Certificate InternalLocalCertificate
		{
			get
			{
				object obj = this.ioLock;
				X509Certificate x509Certificate;
				lock (obj)
				{
					this.CheckThrow(false, false);
					if (this.xobileTlsContext == null)
					{
						x509Certificate = null;
					}
					else
					{
						x509Certificate = (this.xobileTlsContext.IsServer ? this.xobileTlsContext.LocalServerCertificate : this.xobileTlsContext.LocalClientCertificate);
					}
				}
				return x509Certificate;
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000674C File Offset: 0x0000494C
		public override void SetLength(long value)
		{
			base.InnerStream.SetLength(value);
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000675A File Offset: 0x0000495A
		public override bool CanRead
		{
			get
			{
				return this.IsAuthenticated && base.InnerStream.CanRead;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00006771 File Offset: 0x00004971
		public override bool CanTimeout
		{
			get
			{
				return base.InnerStream.CanTimeout;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000677E File Offset: 0x0000497E
		public override bool CanWrite
		{
			get
			{
				return (this.IsAuthenticated & base.InnerStream.CanWrite) && !this.shutdown;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000679F File Offset: 0x0000499F
		public override long Length
		{
			get
			{
				return base.InnerStream.Length;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600018E RID: 398 RVA: 0x000067AC File Offset: 0x000049AC
		// (set) Token: 0x0600018F RID: 399 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Position
		{
			get
			{
				return base.InnerStream.Position;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000190 RID: 400 RVA: 0x000067B9 File Offset: 0x000049B9
		// (set) Token: 0x06000191 RID: 401 RVA: 0x000067C6 File Offset: 0x000049C6
		public override int ReadTimeout
		{
			get
			{
				return base.InnerStream.ReadTimeout;
			}
			set
			{
				base.InnerStream.ReadTimeout = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000192 RID: 402 RVA: 0x000067D4 File Offset: 0x000049D4
		// (set) Token: 0x06000193 RID: 403 RVA: 0x000067E1 File Offset: 0x000049E1
		public override int WriteTimeout
		{
			get
			{
				return base.InnerStream.WriteTimeout;
			}
			set
			{
				base.InnerStream.WriteTimeout = value;
			}
		}

		// Token: 0x04000183 RID: 387
		private MobileTlsContext xobileTlsContext;

		// Token: 0x04000184 RID: 388
		private ExceptionDispatchInfo lastException;

		// Token: 0x04000185 RID: 389
		private AsyncProtocolRequest asyncHandshakeRequest;

		// Token: 0x04000186 RID: 390
		private AsyncProtocolRequest asyncReadRequest;

		// Token: 0x04000187 RID: 391
		private AsyncProtocolRequest asyncWriteRequest;

		// Token: 0x04000188 RID: 392
		private BufferOffsetSize2 readBuffer;

		// Token: 0x04000189 RID: 393
		private BufferOffsetSize2 writeBuffer;

		// Token: 0x0400018A RID: 394
		private object ioLock = new object();

		// Token: 0x0400018B RID: 395
		private int closeRequested;

		// Token: 0x0400018C RID: 396
		private bool shutdown;

		// Token: 0x0400018D RID: 397
		private MobileAuthenticatedStream.Operation operation;

		// Token: 0x0400018E RID: 398
		private static int uniqueNameInteger = 123;

		// Token: 0x04000193 RID: 403
		private static int nextId;

		// Token: 0x04000194 RID: 404
		internal readonly int ID = ++MobileAuthenticatedStream.nextId;

		// Token: 0x0200007A RID: 122
		private enum Operation
		{
			// Token: 0x04000196 RID: 406
			None,
			// Token: 0x04000197 RID: 407
			Handshake,
			// Token: 0x04000198 RID: 408
			Authenticated,
			// Token: 0x04000199 RID: 409
			Renegotiate,
			// Token: 0x0400019A RID: 410
			Read,
			// Token: 0x0400019B RID: 411
			Write,
			// Token: 0x0400019C RID: 412
			Close
		}

		// Token: 0x0200007B RID: 123
		private enum OperationType
		{
			// Token: 0x0400019E RID: 414
			Read,
			// Token: 0x0400019F RID: 415
			Write,
			// Token: 0x040001A0 RID: 416
			Renegotiate,
			// Token: 0x040001A1 RID: 417
			Shutdown
		}
	}
}
