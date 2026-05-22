using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Mono.Btls
{
	// Token: 0x020000E5 RID: 229
	internal class X509ChainImplBtls : X509ChainImpl
	{
		// Token: 0x0600042F RID: 1071 RVA: 0x0000DE58 File Offset: 0x0000C058
		internal X509ChainImplBtls(MonoBtlsX509Chain chain)
		{
			this.chain = chain.Copy();
			this.policy = new X509ChainPolicy();
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000DE78 File Offset: 0x0000C078
		internal X509ChainImplBtls(MonoBtlsX509StoreCtx storeCtx)
		{
			this.storeCtx = storeCtx.Copy();
			this.chain = storeCtx.GetChain();
			this.policy = new X509ChainPolicy();
			this.untrustedChain = storeCtx.GetUntrusted();
			if (this.untrustedChain != null)
			{
				this.untrusted = new X509Certificate2Collection();
				this.policy.ExtraStore = this.untrusted;
				for (int i = 0; i < this.untrustedChain.Count; i++)
				{
					using (X509CertificateImplBtls x509CertificateImplBtls = new X509CertificateImplBtls(this.untrustedChain.GetCertificate(i)))
					{
						this.untrusted.Add(new X509Certificate2(x509CertificateImplBtls));
					}
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000DF34 File Offset: 0x0000C134
		public override bool IsValid
		{
			get
			{
				return this.chain != null && this.chain.IsValid;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x0000DF4B File Offset: 0x0000C14B
		internal MonoBtlsX509StoreCtx StoreCtx
		{
			get
			{
				base.ThrowIfContextInvalid();
				return this.storeCtx;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0000DF5C File Offset: 0x0000C15C
		public override X509ChainElementCollection ChainElements
		{
			get
			{
				base.ThrowIfContextInvalid();
				if (this.elements != null)
				{
					return this.elements;
				}
				this.elements = new X509ChainElementCollection();
				this.certificates = new X509Certificate2[this.chain.Count];
				for (int i = 0; i < this.certificates.Length; i++)
				{
					using (X509CertificateImplBtls x509CertificateImplBtls = new X509CertificateImplBtls(this.chain.GetCertificate(i)))
					{
						this.certificates[i] = new X509Certificate2(x509CertificateImplBtls);
					}
					this.elements.Add(this.certificates[i]);
				}
				return this.elements;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x0000E008 File Offset: 0x0000C208
		public override X509ChainPolicy ChainPolicy
		{
			get
			{
				return this.policy;
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000E010 File Offset: 0x0000C210
		public override void AddStatus(X509ChainStatusFlags errorCode)
		{
			if (this.chainStatusList == null)
			{
				this.chainStatusList = new List<X509ChainStatus>();
			}
			this.chainStatusList.Add(new X509ChainStatus(errorCode));
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool Build(X509Certificate2 certificate)
		{
			return false;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000E038 File Offset: 0x0000C238
		public override void Reset()
		{
			if (this.certificates != null)
			{
				X509Certificate2[] array = this.certificates;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				this.certificates = null;
			}
			if (this.elements != null)
			{
				this.elements.Clear();
				this.elements = null;
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000E08C File Offset: 0x0000C28C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.chain != null)
				{
					this.chain.Dispose();
					this.chain = null;
				}
				if (this.storeCtx != null)
				{
					this.storeCtx.Dispose();
					this.storeCtx = null;
				}
				if (this.untrustedChain != null)
				{
					this.untrustedChain.Dispose();
					this.untrustedChain = null;
				}
				if (this.untrusted != null)
				{
					foreach (X509Certificate2 x509Certificate in this.untrusted)
					{
						x509Certificate.Dispose();
					}
					this.untrusted = null;
				}
				if (this.certificates != null)
				{
					X509Certificate2[] array = this.certificates;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Dispose();
					}
					this.certificates = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x040003A6 RID: 934
		private MonoBtlsX509StoreCtx storeCtx;

		// Token: 0x040003A7 RID: 935
		private MonoBtlsX509Chain chain;

		// Token: 0x040003A8 RID: 936
		private MonoBtlsX509Chain untrustedChain;

		// Token: 0x040003A9 RID: 937
		private X509ChainElementCollection elements;

		// Token: 0x040003AA RID: 938
		private X509Certificate2Collection untrusted;

		// Token: 0x040003AB RID: 939
		private X509Certificate2[] certificates;

		// Token: 0x040003AC RID: 940
		private X509ChainPolicy policy;

		// Token: 0x040003AD RID: 941
		private List<X509ChainStatus> chainStatusList;
	}
}
