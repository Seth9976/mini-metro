using System;
using System.Collections.Generic;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200020D RID: 525
	internal class X509CertificateImplCollection : IDisposable
	{
		// Token: 0x06000C83 RID: 3203 RVA: 0x0003B7DE File Offset: 0x000399DE
		public X509CertificateImplCollection()
		{
			this.list = new List<X509CertificateImpl>();
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0003B7F4 File Offset: 0x000399F4
		private X509CertificateImplCollection(X509CertificateImplCollection other)
		{
			this.list = new List<X509CertificateImpl>();
			foreach (X509CertificateImpl x509CertificateImpl in other.list)
			{
				this.list.Add(x509CertificateImpl.Clone());
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0003B864 File Offset: 0x00039A64
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x1700026E RID: 622
		public X509CertificateImpl this[int index]
		{
			get
			{
				return this.list[index];
			}
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x0003B87F File Offset: 0x00039A7F
		public void Add(X509CertificateImpl impl, bool takeOwnership)
		{
			if (!takeOwnership)
			{
				impl = impl.Clone();
			}
			this.list.Add(impl);
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0003B898 File Offset: 0x00039A98
		public X509CertificateImplCollection Clone()
		{
			return new X509CertificateImplCollection(this);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0003B8A0 File Offset: 0x00039AA0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0003B8B0 File Offset: 0x00039AB0
		protected virtual void Dispose(bool disposing)
		{
			foreach (X509CertificateImpl x509CertificateImpl in this.list)
			{
				try
				{
					x509CertificateImpl.Dispose();
				}
				catch
				{
				}
			}
			this.list.Clear();
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0003B920 File Offset: 0x00039B20
		~X509CertificateImplCollection()
		{
			this.Dispose(false);
		}

		// Token: 0x04000945 RID: 2373
		private List<X509CertificateImpl> list;
	}
}
