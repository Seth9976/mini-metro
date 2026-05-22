using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;
using Mono.Net.Security.Private;
using Mono.Security.Interface;

namespace Mono.Net.Security
{
	// Token: 0x02000087 RID: 135
	internal class MonoTlsStream : IDisposable
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00007BD4 File Offset: 0x00005DD4
		internal HttpWebRequest Request
		{
			get
			{
				return this.request;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00007BDC File Offset: 0x00005DDC
		internal WebExceptionStatus ExceptionStatus
		{
			get
			{
				return this.status;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00007BE4 File Offset: 0x00005DE4
		// (set) Token: 0x060001FF RID: 511 RVA: 0x00007BEC File Offset: 0x00005DEC
		internal bool CertificateValidationFailed { get; set; }

		// Token: 0x06000200 RID: 512 RVA: 0x00007BF8 File Offset: 0x00005DF8
		public MonoTlsStream(HttpWebRequest request, NetworkStream networkStream)
		{
			this.request = request;
			this.networkStream = networkStream;
			this.settings = request.TlsSettings;
			if (this.settings == null)
			{
				this.settings = MonoTlsSettings.CopyDefaultSettings();
			}
			if (this.settings.RemoteCertificateValidationCallback == null)
			{
				this.settings.RemoteCertificateValidationCallback = CallbackHelpers.PublicToMono(request.ServerCertificateValidationCallback);
			}
			this.provider = request.TlsProvider ?? MonoTlsProviderFactory.GetProviderInternal();
			this.status = WebExceptionStatus.SecureChannelFailure;
			ChainValidationHelper.Create(this.provider, ref this.settings, this);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00007C98 File Offset: 0x00005E98
		internal async Task<Stream> CreateStream(WebConnectionTunnel tunnel, CancellationToken cancellationToken)
		{
			Socket socket = this.networkStream.InternalSocket;
			this.sslStream = new SslStream(this.networkStream, false, this.provider, this.settings);
			try
			{
				string text = this.request.Host;
				if (!string.IsNullOrEmpty(text))
				{
					int num = text.IndexOf(':');
					if (num > 0)
					{
						text = text.Substring(0, num);
					}
				}
				await this.sslStream.AuthenticateAsClientAsync(text, this.request.ClientCertificates, (SslProtocols)ServicePointManager.SecurityProtocol, ServicePointManager.CheckCertificateRevocationList).ConfigureAwait(false);
				this.status = WebExceptionStatus.Success;
				this.request.ServicePoint.UpdateClientCertificate(this.sslStream.LocalCertificate);
			}
			catch (Exception)
			{
				if (socket.CleanedUp)
				{
					this.status = WebExceptionStatus.RequestCanceled;
				}
				else if (this.CertificateValidationFailed)
				{
					this.status = WebExceptionStatus.TrustFailure;
				}
				else
				{
					this.status = WebExceptionStatus.SecureChannelFailure;
				}
				this.request.ServicePoint.UpdateClientCertificate(null);
				this.CloseSslStream();
				throw;
			}
			try
			{
				if (((tunnel != null) ? tunnel.Data : null) != null)
				{
					await this.sslStream.WriteAsync(tunnel.Data, 0, tunnel.Data.Length, cancellationToken).ConfigureAwait(false);
				}
			}
			catch
			{
				this.status = WebExceptionStatus.SendFailure;
				this.CloseSslStream();
				throw;
			}
			return this.sslStream;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00007CEB File Offset: 0x00005EEB
		public void Dispose()
		{
			this.CloseSslStream();
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00007CF4 File Offset: 0x00005EF4
		private void CloseSslStream()
		{
			object obj = this.sslStreamLock;
			lock (obj)
			{
				if (this.sslStream != null)
				{
					this.sslStream.Dispose();
					this.sslStream = null;
				}
			}
		}

		// Token: 0x040001D4 RID: 468
		private readonly MobileTlsProvider provider;

		// Token: 0x040001D5 RID: 469
		private readonly NetworkStream networkStream;

		// Token: 0x040001D6 RID: 470
		private readonly HttpWebRequest request;

		// Token: 0x040001D7 RID: 471
		private readonly MonoTlsSettings settings;

		// Token: 0x040001D8 RID: 472
		private SslStream sslStream;

		// Token: 0x040001D9 RID: 473
		private readonly object sslStreamLock = new object();

		// Token: 0x040001DA RID: 474
		private WebExceptionStatus status;
	}
}
