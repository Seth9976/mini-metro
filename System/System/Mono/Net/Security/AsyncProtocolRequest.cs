using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Mono.Net.Security
{
	// Token: 0x0200006F RID: 111
	internal abstract class AsyncProtocolRequest
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00004FA6 File Offset: 0x000031A6
		public MobileAuthenticatedStream Parent { get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00004FAE File Offset: 0x000031AE
		public bool RunSynchronously { get; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00004FB6 File Offset: 0x000031B6
		public string Name
		{
			get
			{
				return base.GetType().Name;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00004FC3 File Offset: 0x000031C3
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00004FCB File Offset: 0x000031CB
		public int UserResult { get; protected set; }

		// Token: 0x0600013D RID: 317 RVA: 0x00004FD4 File Offset: 0x000031D4
		public AsyncProtocolRequest(MobileAuthenticatedStream parent, bool sync)
		{
			this.Parent = parent;
			this.RunSynchronously = sync;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00004FF8 File Offset: 0x000031F8
		internal void RequestRead(int size)
		{
			object obj = this.locker;
			lock (obj)
			{
				this.RequestedSize += size;
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005040 File Offset: 0x00003240
		internal void RequestWrite()
		{
			this.WriteRequested = 1;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000504C File Offset: 0x0000324C
		internal async Task<AsyncProtocolResult> StartOperation(CancellationToken cancellationToken)
		{
			if (Interlocked.CompareExchange(ref this.Started, 1, 0) != 0)
			{
				throw new InvalidOperationException();
			}
			AsyncProtocolResult asyncProtocolResult;
			try
			{
				await this.ProcessOperation(cancellationToken).ConfigureAwait(false);
				asyncProtocolResult = new AsyncProtocolResult(this.UserResult);
			}
			catch (Exception ex)
			{
				asyncProtocolResult = new AsyncProtocolResult(this.Parent.SetException(ex));
			}
			return asyncProtocolResult;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00005098 File Offset: 0x00003298
		private async Task ProcessOperation(CancellationToken cancellationToken)
		{
			AsyncOperationStatus status = AsyncOperationStatus.Initialize;
			while (status != AsyncOperationStatus.Complete)
			{
				cancellationToken.ThrowIfCancellationRequested();
				int? num = await this.InnerRead(cancellationToken).ConfigureAwait(false);
				if (num != null)
				{
					int? num2 = num;
					int num3 = 0;
					if ((num2.GetValueOrDefault() == num3) & (num2 != null))
					{
						status = AsyncOperationStatus.ReadDone;
					}
					else
					{
						num2 = num;
						num3 = 0;
						if ((num2.GetValueOrDefault() < num3) & (num2 != null))
						{
							throw new IOException("Remote prematurely closed connection.");
						}
					}
				}
				if (status <= AsyncOperationStatus.ReadDone)
				{
					AsyncOperationStatus newStatus;
					try
					{
						newStatus = this.Run(status);
						goto IL_011C;
					}
					catch (Exception ex)
					{
						throw MobileAuthenticatedStream.GetSSPIException(ex);
					}
					goto IL_0116;
					IL_011C:
					if (Interlocked.Exchange(ref this.WriteRequested, 0) != 0)
					{
						await this.Parent.InnerWrite(this.RunSynchronously, cancellationToken).ConfigureAwait(false);
					}
					status = newStatus;
					continue;
				}
				IL_0116:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000050E4 File Offset: 0x000032E4
		private async Task<int?> InnerRead(CancellationToken cancellationToken)
		{
			int? totalRead = null;
			int num2;
			for (int requestedSize = Interlocked.Exchange(ref this.RequestedSize, 0); requestedSize > 0; requestedSize += num2)
			{
				int num = await this.Parent.InnerRead(this.RunSynchronously, requestedSize, cancellationToken).ConfigureAwait(false);
				if (num <= 0)
				{
					return new int?(num);
				}
				if (num > requestedSize)
				{
					throw new InvalidOperationException();
				}
				totalRead += num;
				requestedSize -= num;
				num2 = Interlocked.Exchange(ref this.RequestedSize, 0);
			}
			return totalRead;
		}

		// Token: 0x06000143 RID: 323
		protected abstract AsyncOperationStatus Run(AsyncOperationStatus status);

		// Token: 0x06000144 RID: 324 RVA: 0x0000512F File Offset: 0x0000332F
		public override string ToString()
		{
			return string.Format("[{0}]", this.Name);
		}

		// Token: 0x04000160 RID: 352
		private int Started;

		// Token: 0x04000161 RID: 353
		private int RequestedSize;

		// Token: 0x04000162 RID: 354
		private int WriteRequested;

		// Token: 0x04000163 RID: 355
		private readonly object locker = new object();

		// Token: 0x04000164 RID: 356
		private static int next_id;
	}
}
