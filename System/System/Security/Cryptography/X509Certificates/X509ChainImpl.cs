using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000212 RID: 530
	internal abstract class X509ChainImpl : IDisposable
	{
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000CB1 RID: 3249
		public abstract bool IsValid { get; }

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0003BE45 File Offset: 0x0003A045
		protected void ThrowIfContextInvalid()
		{
			if (!this.IsValid)
			{
				throw X509Helper2.GetInvalidChainContextException();
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000CB3 RID: 3251
		public abstract X509ChainElementCollection ChainElements { get; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000CB4 RID: 3252
		public abstract X509ChainPolicy ChainPolicy { get; }

		// Token: 0x06000CB5 RID: 3253
		public abstract bool Build(X509Certificate2 certificate);

		// Token: 0x06000CB6 RID: 3254
		public abstract void AddStatus(X509ChainStatusFlags errorCode);

		// Token: 0x06000CB7 RID: 3255
		public abstract void Reset();

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0003BE55 File Offset: 0x0003A055
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0000306C File Offset: 0x0000126C
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0003BE64 File Offset: 0x0003A064
		~X509ChainImpl()
		{
			this.Dispose(false);
		}
	}
}
