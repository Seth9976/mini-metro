using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Win32.SafeHandles;
using Mono.Net.Security;
using Mono.Security.Interface;

namespace Mono.Btls
{
	// Token: 0x020000B1 RID: 177
	internal class MonoBtlsContext : MobileTlsContext, IMonoBtlsBioMono
	{
		// Token: 0x060002AA RID: 682 RVA: 0x0000A348 File Offset: 0x00008548
		public MonoBtlsContext(MobileAuthenticatedStream parent, MonoSslAuthenticationOptions options)
			: base(parent, options)
		{
			if (base.IsServer && base.LocalServerCertificate != null)
			{
				this.nativeServerCertificate = MonoBtlsContext.GetPrivateCertificate(base.LocalServerCertificate);
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000A374 File Offset: 0x00008574
		private static X509CertificateImplBtls GetPrivateCertificate(X509Certificate certificate)
		{
			X509CertificateImplBtls x509CertificateImplBtls = certificate.Impl as X509CertificateImplBtls;
			if (x509CertificateImplBtls != null)
			{
				return (X509CertificateImplBtls)x509CertificateImplBtls.Clone();
			}
			string text = Guid.NewGuid().ToString();
			X509CertificateImplBtls x509CertificateImplBtls2;
			using (SafePasswordHandle safePasswordHandle = new SafePasswordHandle(text))
			{
				x509CertificateImplBtls2 = new X509CertificateImplBtls(certificate.Export(X509ContentType.Pfx, text), safePasswordHandle, X509KeyStorageFlags.DefaultKeySet);
			}
			return x509CertificateImplBtls2;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000A3E8 File Offset: 0x000085E8
		private int VerifyCallback(MonoBtlsX509StoreCtx storeCtx)
		{
			int num;
			using (X509ChainImplBtls x509ChainImplBtls = new X509ChainImplBtls(storeCtx))
			{
				using (X509Chain x509Chain = new X509Chain(x509ChainImplBtls))
				{
					X509Certificate2 certificate = x509Chain.ChainElements[0].Certificate;
					bool flag = base.ValidateCertificate(certificate, x509Chain);
					this.certificateValidated = true;
					num = (flag ? 1 : 0);
				}
			}
			return num;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000A460 File Offset: 0x00008660
		private int SelectCallback(string[] acceptableIssuers)
		{
			if (this.nativeClientCertificate != null)
			{
				return 1;
			}
			this.GetPeerCertificate();
			X509Certificate x509Certificate = base.SelectClientCertificate(acceptableIssuers);
			if (x509Certificate == null)
			{
				return 1;
			}
			this.nativeClientCertificate = MonoBtlsContext.GetPrivateCertificate(x509Certificate);
			this.clientCertificate = new X509Certificate(this.nativeClientCertificate);
			this.SetPrivateCertificate(this.nativeClientCertificate);
			return 1;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000A4B4 File Offset: 0x000086B4
		private int ServerNameCallback()
		{
			string serverName = this.ssl.GetServerName();
			X509Certificate x509Certificate = base.SelectServerCertificate(serverName);
			if (x509Certificate == null)
			{
				return 1;
			}
			this.nativeServerCertificate = MonoBtlsContext.GetPrivateCertificate(x509Certificate);
			this.SetPrivateCertificate(this.nativeServerCertificate);
			return 1;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000A4F4 File Offset: 0x000086F4
		public override void StartHandshake()
		{
			this.InitializeConnection();
			this.ssl = new MonoBtlsSsl(this.ctx);
			this.bio = new MonoBtlsBioMono(this);
			this.ssl.SetBio(this.bio);
			if (base.IsServer)
			{
				if (this.nativeServerCertificate != null)
				{
					this.SetPrivateCertificate(this.nativeServerCertificate);
				}
			}
			else
			{
				this.ssl.SetServerName(base.ServerName);
			}
			if (base.Options.AllowRenegotiation)
			{
				this.ssl.SetRenegotiateMode(MonoBtlsSslRenegotiateMode.FREELY);
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000A580 File Offset: 0x00008780
		private void SetPrivateCertificate(X509CertificateImplBtls privateCert)
		{
			this.ssl.SetCertificate(privateCert.X509);
			this.ssl.SetPrivateKey(privateCert.NativePrivateKey);
			X509CertificateImplCollection intermediateCertificates = privateCert.IntermediateCertificates;
			if (intermediateCertificates == null)
			{
				X509Chain x509Chain = new X509Chain(false);
				x509Chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
				x509Chain.Build(new X509Certificate2(privateCert.X509.GetRawData(MonoBtlsX509Format.DER), ""));
				X509ChainElementCollection chainElements = x509Chain.ChainElements;
				for (int i = 1; i < chainElements.Count; i++)
				{
					X509Certificate2 certificate = chainElements[i].Certificate;
					if (certificate.SubjectName.RawData.SequenceEqual(certificate.IssuerName.RawData))
					{
						return;
					}
					this.ssl.AddIntermediateCertificate(MonoBtlsX509.LoadFromData(certificate.RawData, MonoBtlsX509Format.DER));
				}
				return;
			}
			for (int j = 0; j < intermediateCertificates.Count; j++)
			{
				X509CertificateImplBtls x509CertificateImplBtls = (X509CertificateImplBtls)intermediateCertificates[j];
				this.ssl.AddIntermediateCertificate(x509CertificateImplBtls.X509);
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000A67C File Offset: 0x0000887C
		private static Exception GetException(MonoBtlsSslError status)
		{
			string text;
			int num;
			int error = MonoBtlsError.GetError(out text, out num);
			if (error == 0)
			{
				return new MonoBtlsException(status);
			}
			int errorReason = MonoBtlsError.GetErrorReason(error);
			if (errorReason > 0)
			{
				return new TlsException((AlertDescription)errorReason);
			}
			string errorString = MonoBtlsError.GetErrorString(error);
			string text2;
			if (text != null)
			{
				text2 = string.Format("{0} {1}\n  at {2}:{3}", new object[] { status, errorString, text, num });
			}
			else
			{
				text2 = string.Format("{0} {1}", status, errorString);
			}
			return new MonoBtlsException(text2);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000A708 File Offset: 0x00008908
		public override bool ProcessHandshake()
		{
			bool flag = false;
			while (!flag)
			{
				MonoBtlsError.ClearError();
				MonoBtlsSslError monoBtlsSslError = this.DoProcessHandshake();
				if (monoBtlsSslError != MonoBtlsSslError.None)
				{
					if (monoBtlsSslError - MonoBtlsSslError.WantRead > 1)
					{
						this.ctx.CheckLastError("ProcessHandshake");
						throw MonoBtlsContext.GetException(monoBtlsSslError);
					}
					return false;
				}
				else if (this.connected)
				{
					flag = true;
				}
				else
				{
					this.connected = true;
				}
			}
			this.ssl.PrintErrors();
			return true;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000A76D File Offset: 0x0000896D
		private MonoBtlsSslError DoProcessHandshake()
		{
			if (this.connected)
			{
				return this.ssl.Handshake();
			}
			if (base.IsServer)
			{
				return this.ssl.Accept();
			}
			return this.ssl.Connect();
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000A7A2 File Offset: 0x000089A2
		public override void FinishHandshake()
		{
			this.InitializeSession();
			this.isAuthenticated = true;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000A7B4 File Offset: 0x000089B4
		private void InitializeConnection()
		{
			this.ctx = new MonoBtlsSslCtx();
			MonoBtlsProvider.SetupCertificateStore(this.ctx.CertificateStore, base.Settings, base.IsServer);
			if (!base.IsServer || base.AskForClientCertificate)
			{
				this.ctx.SetVerifyCallback(new MonoBtlsVerifyCallback(this.VerifyCallback), false);
			}
			if (!base.IsServer)
			{
				this.ctx.SetSelectCallback(new MonoBtlsSelectCallback(this.SelectCallback));
			}
			if (base.IsServer && (base.Options.ServerCertSelectionDelegate != null || base.Settings.ClientCertificateSelectionCallback != null))
			{
				this.ctx.SetServerNameCallback(new MonoBtlsServerNameCallback(this.ServerNameCallback));
			}
			this.ctx.SetVerifyParam(MonoBtlsProvider.GetVerifyParam(base.Settings, base.ServerName, base.IsServer));
			TlsProtocolCode? tlsProtocolCode;
			TlsProtocolCode? tlsProtocolCode2;
			base.GetProtocolVersions(out tlsProtocolCode, out tlsProtocolCode2);
			if (tlsProtocolCode != null)
			{
				this.ctx.SetMinVersion((int)tlsProtocolCode.Value);
			}
			if (tlsProtocolCode2 != null)
			{
				this.ctx.SetMaxVersion((int)tlsProtocolCode2.Value);
			}
			if (base.Settings != null && base.Settings.EnabledCiphers != null)
			{
				short[] array = new short[base.Settings.EnabledCiphers.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = (short)base.Settings.EnabledCiphers[i];
				}
				this.ctx.SetCiphers(array, true);
			}
			if (base.IsServer)
			{
				MonoTlsSettings settings = base.Settings;
				if (((settings != null) ? settings.ClientCertificateIssuers : null) != null)
				{
					this.ctx.SetClientCertificateIssuers(base.Settings.ClientCertificateIssuers);
				}
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000A950 File Offset: 0x00008B50
		private void GetPeerCertificate()
		{
			if (this.remoteCertificate != null)
			{
				return;
			}
			using (MonoBtlsX509 peerCertificate = this.ssl.GetPeerCertificate())
			{
				if (peerCertificate != null)
				{
					this.remoteCertificate = MonoBtlsProvider.CreateCertificate(peerCertificate);
				}
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000A9A0 File Offset: 0x00008BA0
		private void InitializeSession()
		{
			this.GetPeerCertificate();
			if (base.IsServer && base.AskForClientCertificate && !this.certificateValidated && !base.ValidateCertificate(null, null))
			{
				throw new TlsException(AlertDescription.CertificateUnknown);
			}
			CipherSuiteCode cipherSuiteCode = (CipherSuiteCode)this.ssl.GetCipher();
			TlsProtocolCode tlsProtocolCode = (TlsProtocolCode)this.ssl.GetVersion();
			string serverName = this.ssl.GetServerName();
			this.connectionInfo = new MonoTlsConnectionInfo
			{
				CipherSuiteCode = cipherSuiteCode,
				ProtocolVersion = MonoBtlsContext.GetProtocol(tlsProtocolCode),
				PeerDomainName = serverName
			};
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000AA28 File Offset: 0x00008C28
		private static TlsProtocols GetProtocol(TlsProtocolCode protocol)
		{
			switch (protocol)
			{
			case TlsProtocolCode.Tls10:
				return TlsProtocols.Tls10;
			case TlsProtocolCode.Tls11:
				return TlsProtocols.Tls11;
			case TlsProtocolCode.Tls12:
				return TlsProtocols.Tls12;
			default:
				throw new NotSupportedException();
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000AA5B File Offset: 0x00008C5B
		public override void Flush()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000AA64 File Offset: 0x00008C64
		[return: TupleElementNames(new string[] { "ret", "wantMore" })]
		public override ValueTuple<int, bool> Read(byte[] buffer, int offset, int size)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(size);
			if (intPtr == IntPtr.Zero)
			{
				throw new OutOfMemoryException();
			}
			ValueTuple<int, bool> valueTuple;
			try
			{
				MonoBtlsError.ClearError();
				MonoBtlsSslError monoBtlsSslError = this.ssl.Read(intPtr, ref size);
				if (monoBtlsSslError == MonoBtlsSslError.WantRead)
				{
					valueTuple = new ValueTuple<int, bool>(0, true);
				}
				else if (monoBtlsSslError == MonoBtlsSslError.ZeroReturn)
				{
					valueTuple = new ValueTuple<int, bool>(size, false);
				}
				else
				{
					if (monoBtlsSslError != MonoBtlsSslError.None)
					{
						throw MonoBtlsContext.GetException(monoBtlsSslError);
					}
					if (size > 0)
					{
						Marshal.Copy(intPtr, buffer, offset, size);
					}
					valueTuple = new ValueTuple<int, bool>(size, false);
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return valueTuple;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000AAF8 File Offset: 0x00008CF8
		[return: TupleElementNames(new string[] { "ret", "wantMore" })]
		public override ValueTuple<int, bool> Write(byte[] buffer, int offset, int size)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(size);
			if (intPtr == IntPtr.Zero)
			{
				throw new OutOfMemoryException();
			}
			ValueTuple<int, bool> valueTuple;
			try
			{
				MonoBtlsError.ClearError();
				Marshal.Copy(buffer, offset, intPtr, size);
				MonoBtlsSslError monoBtlsSslError = this.ssl.Write(intPtr, ref size);
				if (monoBtlsSslError == MonoBtlsSslError.WantWrite)
				{
					valueTuple = new ValueTuple<int, bool>(0, true);
				}
				else
				{
					if (monoBtlsSslError != MonoBtlsSslError.None)
					{
						throw MonoBtlsContext.GetException(monoBtlsSslError);
					}
					valueTuple = new ValueTuple<int, bool>(size, false);
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return valueTuple;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000031FE File Offset: 0x000013FE
		public override void Renegotiate()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000AB78 File Offset: 0x00008D78
		public override void Shutdown()
		{
			if (base.Settings == null || !base.Settings.SendCloseNotify)
			{
				this.ssl.SetQuietShutdown();
			}
			this.ssl.Shutdown();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000ABA5 File Offset: 0x00008DA5
		public override bool PendingRenegotiation()
		{
			return this.ssl.RenegotiatePending();
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000ABB4 File Offset: 0x00008DB4
		private void Dispose<T>(ref T disposable) where T : class, IDisposable
		{
			try
			{
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			catch
			{
			}
			finally
			{
				disposable = default(T);
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000AC04 File Offset: 0x00008E04
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.Dispose<MonoBtlsSsl>(ref this.ssl);
					this.Dispose<MonoBtlsSslCtx>(ref this.ctx);
					this.Dispose<X509Certificate2>(ref this.remoteCertificate);
					this.Dispose<X509CertificateImplBtls>(ref this.nativeServerCertificate);
					this.Dispose<X509CertificateImplBtls>(ref this.nativeClientCertificate);
					this.Dispose<X509Certificate>(ref this.clientCertificate);
					this.Dispose<MonoBtlsBio>(ref this.bio);
					this.Dispose<MonoBtlsBio>(ref this.errbio);
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000AC90 File Offset: 0x00008E90
		int IMonoBtlsBioMono.Read(byte[] buffer, int offset, int size, out bool wantMore)
		{
			return base.Parent.InternalRead(buffer, offset, size, out wantMore);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000ACA2 File Offset: 0x00008EA2
		bool IMonoBtlsBioMono.Write(byte[] buffer, int offset, int size)
		{
			return base.Parent.InternalWrite(buffer, offset, size);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000306C File Offset: 0x0000126C
		void IMonoBtlsBioMono.Flush()
		{
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000306C File Offset: 0x0000126C
		void IMonoBtlsBioMono.Close()
		{
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000ACB2 File Offset: 0x00008EB2
		public override bool IsAuthenticated
		{
			get
			{
				return this.isAuthenticated;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000ACBA File Offset: 0x00008EBA
		internal override X509Certificate LocalClientCertificate
		{
			get
			{
				return this.clientCertificate;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000ACC2 File Offset: 0x00008EC2
		public override X509Certificate2 RemoteCertificate
		{
			get
			{
				return this.remoteCertificate;
			}
		}

		// Token: 0x040002EC RID: 748
		private X509Certificate2 remoteCertificate;

		// Token: 0x040002ED RID: 749
		private X509Certificate clientCertificate;

		// Token: 0x040002EE RID: 750
		private X509CertificateImplBtls nativeServerCertificate;

		// Token: 0x040002EF RID: 751
		private X509CertificateImplBtls nativeClientCertificate;

		// Token: 0x040002F0 RID: 752
		private MonoBtlsSslCtx ctx;

		// Token: 0x040002F1 RID: 753
		private MonoBtlsSsl ssl;

		// Token: 0x040002F2 RID: 754
		private MonoBtlsBio bio;

		// Token: 0x040002F3 RID: 755
		private MonoBtlsBio errbio;

		// Token: 0x040002F4 RID: 756
		private MonoTlsConnectionInfo connectionInfo;

		// Token: 0x040002F5 RID: 757
		private bool certificateValidated;

		// Token: 0x040002F6 RID: 758
		private bool isAuthenticated;

		// Token: 0x040002F7 RID: 759
		private bool connected;
	}
}
