using System;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Mono.Security.Interface;

namespace Mono.Net.Security
{
	// Token: 0x02000081 RID: 129
	internal abstract class MobileTlsContext : IDisposable
	{
		// Token: 0x060001A0 RID: 416 RVA: 0x000071F4 File Offset: 0x000053F4
		protected MobileTlsContext(MobileAuthenticatedStream parent, MonoSslAuthenticationOptions options)
		{
			this.Parent = parent;
			this.Options = options;
			this.IsServer = options.ServerMode;
			this.EnabledProtocols = options.EnabledSslProtocols;
			if (options.ServerMode)
			{
				this.LocalServerCertificate = options.ServerCertificate;
				this.AskForClientCertificate = options.ClientCertificateRequired;
			}
			else
			{
				this.ClientCertificates = options.ClientCertificates;
				this.TargetHost = options.TargetHost;
				this.ServerName = options.TargetHost;
				if (!string.IsNullOrEmpty(this.ServerName))
				{
					int num = this.ServerName.IndexOf(':');
					if (num > 0)
					{
						this.ServerName = this.ServerName.Substring(0, num);
					}
				}
			}
			this.certificateValidator = ChainValidationHelper.GetInternalValidator(parent.SslStream, parent.Provider, parent.Settings);
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000072C2 File Offset: 0x000054C2
		internal MonoSslAuthenticationOptions Options { get; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x000072CA File Offset: 0x000054CA
		internal MobileAuthenticatedStream Parent { get; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x000072D2 File Offset: 0x000054D2
		public MonoTlsSettings Settings
		{
			get
			{
				return this.Parent.Settings;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001A4 RID: 420
		public abstract bool IsAuthenticated { get; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x000072DF File Offset: 0x000054DF
		public bool IsServer { get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x000072E7 File Offset: 0x000054E7
		internal string TargetHost { get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x000072EF File Offset: 0x000054EF
		protected string ServerName { get; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x000072F7 File Offset: 0x000054F7
		protected bool AskForClientCertificate { get; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x000072FF File Offset: 0x000054FF
		protected SslProtocols EnabledProtocols { get; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00007307 File Offset: 0x00005507
		protected X509CertificateCollection ClientCertificates { get; }

		// Token: 0x060001AB RID: 427 RVA: 0x00007310 File Offset: 0x00005510
		protected void GetProtocolVersions(out TlsProtocolCode? min, out TlsProtocolCode? max)
		{
			if ((this.EnabledProtocols & SslProtocols.Tls) != SslProtocols.None)
			{
				min = new TlsProtocolCode?(TlsProtocolCode.Tls10);
			}
			else if ((this.EnabledProtocols & SslProtocols.Tls11) != SslProtocols.None)
			{
				min = new TlsProtocolCode?(TlsProtocolCode.Tls11);
			}
			else if ((this.EnabledProtocols & SslProtocols.Tls12) != SslProtocols.None)
			{
				min = new TlsProtocolCode?(TlsProtocolCode.Tls12);
			}
			else
			{
				min = null;
			}
			if ((this.EnabledProtocols & SslProtocols.Tls12) != SslProtocols.None)
			{
				max = new TlsProtocolCode?(TlsProtocolCode.Tls12);
				return;
			}
			if ((this.EnabledProtocols & SslProtocols.Tls11) != SslProtocols.None)
			{
				max = new TlsProtocolCode?(TlsProtocolCode.Tls11);
				return;
			}
			if ((this.EnabledProtocols & SslProtocols.Tls) != SslProtocols.None)
			{
				max = new TlsProtocolCode?(TlsProtocolCode.Tls10);
				return;
			}
			max = null;
		}

		// Token: 0x060001AC RID: 428
		public abstract void StartHandshake();

		// Token: 0x060001AD RID: 429
		public abstract bool ProcessHandshake();

		// Token: 0x060001AE RID: 430
		public abstract void FinishHandshake();

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001AF RID: 431 RVA: 0x000073E8 File Offset: 0x000055E8
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x000073F0 File Offset: 0x000055F0
		internal X509Certificate LocalServerCertificate { get; private set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001B1 RID: 433
		internal abstract X509Certificate LocalClientCertificate { get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001B2 RID: 434
		public abstract X509Certificate2 RemoteCertificate { get; }

		// Token: 0x060001B3 RID: 435
		public abstract void Flush();

		// Token: 0x060001B4 RID: 436
		[return: TupleElementNames(new string[] { "ret", "wantMore" })]
		public abstract ValueTuple<int, bool> Read(byte[] buffer, int offset, int count);

		// Token: 0x060001B5 RID: 437
		[return: TupleElementNames(new string[] { "ret", "wantMore" })]
		public abstract ValueTuple<int, bool> Write(byte[] buffer, int offset, int count);

		// Token: 0x060001B6 RID: 438
		public abstract void Shutdown();

		// Token: 0x060001B7 RID: 439
		public abstract bool PendingRenegotiation();

		// Token: 0x060001B8 RID: 440 RVA: 0x000073FC File Offset: 0x000055FC
		protected bool ValidateCertificate(X509Certificate2 leaf, X509Chain chain)
		{
			ValidationResult validationResult = this.certificateValidator.ValidateCertificate(this.TargetHost, this.IsServer, leaf, chain);
			return validationResult != null && validationResult.Trusted && !validationResult.UserDenied;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000743C File Offset: 0x0000563C
		protected X509Certificate SelectServerCertificate(string serverIdentity)
		{
			if (this.Options.ServerCertSelectionDelegate != null)
			{
				this.LocalServerCertificate = this.Options.ServerCertSelectionDelegate(serverIdentity);
				if (this.LocalServerCertificate == null)
				{
					throw new AuthenticationException("The server mode SSL must use a certificate with the associated private key.");
				}
			}
			else if (this.Settings.ClientCertificateSelectionCallback != null)
			{
				X509CertificateCollection x509CertificateCollection = new X509CertificateCollection();
				x509CertificateCollection.Add(this.Options.ServerCertificate);
				this.LocalServerCertificate = this.Settings.ClientCertificateSelectionCallback(string.Empty, x509CertificateCollection, null, Array.Empty<string>());
			}
			else
			{
				this.LocalServerCertificate = this.Options.ServerCertificate;
			}
			if (this.LocalServerCertificate == null)
			{
				throw new NotSupportedException("The server mode SSL must use a certificate with the associated private key.");
			}
			return this.LocalServerCertificate;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000074F4 File Offset: 0x000056F4
		protected X509Certificate SelectClientCertificate(string[] acceptableIssuers)
		{
			if (this.Settings.DisallowUnauthenticatedCertificateRequest && !this.IsAuthenticated)
			{
				return null;
			}
			if (this.RemoteCertificate == null)
			{
				throw new TlsException(AlertDescription.InternalError, "Cannot request client certificate before receiving one from the server.");
			}
			X509Certificate x509Certificate;
			if (this.certificateValidator.SelectClientCertificate(this.TargetHost, this.ClientCertificates, this.IsAuthenticated ? this.RemoteCertificate : null, acceptableIssuers, out x509Certificate))
			{
				return x509Certificate;
			}
			if (this.ClientCertificates == null || this.ClientCertificates.Count == 0)
			{
				return null;
			}
			if (acceptableIssuers == null || acceptableIssuers.Length == 0)
			{
				return this.ClientCertificates[0];
			}
			for (int i = 0; i < this.ClientCertificates.Count; i++)
			{
				X509Certificate2 x509Certificate2 = this.ClientCertificates[i] as X509Certificate2;
				if (x509Certificate2 != null)
				{
					X509Chain x509Chain = null;
					try
					{
						x509Chain = new X509Chain();
						x509Chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
						x509Chain.ChainPolicy.VerificationFlags = X509VerificationFlags.IgnoreInvalidName;
						x509Chain.Build(x509Certificate2);
						if (x509Chain.ChainElements.Count != 0)
						{
							for (int j = 0; j < x509Chain.ChainElements.Count; j++)
							{
								string issuer = x509Chain.ChainElements[j].Certificate.Issuer;
								if (Array.IndexOf<string>(acceptableIssuers, issuer) != -1)
								{
									return x509Certificate2;
								}
							}
						}
					}
					catch
					{
					}
					finally
					{
						if (x509Chain != null)
						{
							x509Chain.Reset();
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060001BB RID: 443
		public abstract void Renegotiate();

		// Token: 0x060001BC RID: 444 RVA: 0x00007668 File Offset: 0x00005868
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000306C File Offset: 0x0000126C
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00007678 File Offset: 0x00005878
		~MobileTlsContext()
		{
			this.Dispose(false);
		}

		// Token: 0x040001BF RID: 447
		private ChainValidationHelper certificateValidator;
	}
}
