using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace Mono.Security.Interface
{
	// Token: 0x02000057 RID: 87
	public sealed class MonoTlsSettings
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000D99E File Offset: 0x0000BB9E
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000D9A6 File Offset: 0x0000BBA6
		public MonoRemoteCertificateValidationCallback RemoteCertificateValidationCallback { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000D9AF File Offset: 0x0000BBAF
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000D9B7 File Offset: 0x0000BBB7
		public MonoLocalCertificateSelectionCallback ClientCertificateSelectionCallback { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000D9C0 File Offset: 0x0000BBC0
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
		public bool? UseServicePointManagerCallback
		{
			get
			{
				return this.useServicePointManagerCallback;
			}
			set
			{
				this.useServicePointManagerCallback = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000D9D1 File Offset: 0x0000BBD1
		public bool SkipSystemValidators
		{
			get
			{
				return this.skipSystemValidators;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000D9D9 File Offset: 0x0000BBD9
		public bool CallbackNeedsCertificateChain
		{
			get
			{
				return this.callbackNeedsChain;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000D9E1 File Offset: 0x0000BBE1
		// (set) Token: 0x06000237 RID: 567 RVA: 0x0000D9E9 File Offset: 0x0000BBE9
		public DateTime? CertificateValidationTime { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000D9F2 File Offset: 0x0000BBF2
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000D9FA File Offset: 0x0000BBFA
		public X509CertificateCollection TrustAnchors { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000DA03 File Offset: 0x0000BC03
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000DA0B File Offset: 0x0000BC0B
		public object UserSettings { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000DA14 File Offset: 0x0000BC14
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0000DA1C File Offset: 0x0000BC1C
		internal string[] CertificateSearchPaths { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000DA25 File Offset: 0x0000BC25
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000DA2D File Offset: 0x0000BC2D
		internal bool SendCloseNotify { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000DA36 File Offset: 0x0000BC36
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000DA3E File Offset: 0x0000BC3E
		public string[] ClientCertificateIssuers { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000DA47 File Offset: 0x0000BC47
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000DA4F File Offset: 0x0000BC4F
		public bool DisallowUnauthenticatedCertificateRequest { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000DA58 File Offset: 0x0000BC58
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000DA60 File Offset: 0x0000BC60
		public TlsProtocols? EnabledProtocols { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000DA69 File Offset: 0x0000BC69
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000DA71 File Offset: 0x0000BC71
		[CLSCompliant(false)]
		public CipherSuiteCode[] EnabledCiphers { get; set; }

		// Token: 0x06000248 RID: 584 RVA: 0x0000DA7A File Offset: 0x0000BC7A
		public MonoTlsSettings()
		{
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000DA90 File Offset: 0x0000BC90
		public static MonoTlsSettings DefaultSettings
		{
			get
			{
				if (MonoTlsSettings.defaultSettings == null)
				{
					Interlocked.CompareExchange<MonoTlsSettings>(ref MonoTlsSettings.defaultSettings, new MonoTlsSettings(), null);
				}
				return MonoTlsSettings.defaultSettings;
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000DAAF File Offset: 0x0000BCAF
		public static MonoTlsSettings CopyDefaultSettings()
		{
			return MonoTlsSettings.DefaultSettings.Clone();
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000DABB File Offset: 0x0000BCBB
		[Obsolete("Do not use outside System.dll!")]
		public ICertificateValidator CertificateValidator
		{
			get
			{
				return this.certificateValidator;
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000DAC3 File Offset: 0x0000BCC3
		[Obsolete("Do not use outside System.dll!")]
		public MonoTlsSettings CloneWithValidator(ICertificateValidator validator)
		{
			if (this.cloned)
			{
				this.certificateValidator = validator;
				return this;
			}
			return new MonoTlsSettings(this)
			{
				certificateValidator = validator
			};
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000DAE3 File Offset: 0x0000BCE3
		public MonoTlsSettings Clone()
		{
			return new MonoTlsSettings(this);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000DAEC File Offset: 0x0000BCEC
		private MonoTlsSettings(MonoTlsSettings other)
		{
			this.RemoteCertificateValidationCallback = other.RemoteCertificateValidationCallback;
			this.ClientCertificateSelectionCallback = other.ClientCertificateSelectionCallback;
			this.checkCertName = other.checkCertName;
			this.checkCertRevocationStatus = other.checkCertRevocationStatus;
			this.UseServicePointManagerCallback = other.useServicePointManagerCallback;
			this.skipSystemValidators = other.skipSystemValidators;
			this.callbackNeedsChain = other.callbackNeedsChain;
			this.UserSettings = other.UserSettings;
			this.EnabledProtocols = other.EnabledProtocols;
			this.EnabledCiphers = other.EnabledCiphers;
			this.CertificateValidationTime = other.CertificateValidationTime;
			this.SendCloseNotify = other.SendCloseNotify;
			this.ClientCertificateIssuers = other.ClientCertificateIssuers;
			this.DisallowUnauthenticatedCertificateRequest = other.DisallowUnauthenticatedCertificateRequest;
			if (other.TrustAnchors != null)
			{
				this.TrustAnchors = new X509CertificateCollection(other.TrustAnchors);
			}
			if (other.CertificateSearchPaths != null)
			{
				this.CertificateSearchPaths = new string[other.CertificateSearchPaths.Length];
				other.CertificateSearchPaths.CopyTo(this.CertificateSearchPaths, 0);
			}
			this.cloned = true;
		}

		// Token: 0x0400024B RID: 587
		private bool cloned;

		// Token: 0x0400024C RID: 588
		private bool checkCertName = true;

		// Token: 0x0400024D RID: 589
		private bool checkCertRevocationStatus;

		// Token: 0x0400024E RID: 590
		private bool? useServicePointManagerCallback;

		// Token: 0x0400024F RID: 591
		private bool skipSystemValidators;

		// Token: 0x04000250 RID: 592
		private bool callbackNeedsChain = true;

		// Token: 0x04000251 RID: 593
		private ICertificateValidator certificateValidator;

		// Token: 0x04000252 RID: 594
		private static MonoTlsSettings defaultSettings;
	}
}
