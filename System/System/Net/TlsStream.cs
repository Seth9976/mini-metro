using System;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace System.Net
{
	// Token: 0x020003F3 RID: 1011
	internal class TlsStream : NetworkStream
	{
		// Token: 0x060019FB RID: 6651 RVA: 0x00068D92 File Offset: 0x00066F92
		public TlsStream(NetworkStream stream, Socket socket, string host, X509CertificateCollection clientCertificates)
			: base(socket)
		{
			this._sslStream = new SslStream(stream, false, ServicePointManager.ServerCertificateValidationCallback);
			this._host = host;
			this._clientCertificates = clientCertificates;
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00068DBC File Offset: 0x00066FBC
		public void AuthenticateAsClient()
		{
			this._sslStream.AuthenticateAsClient(this._host, this._clientCertificates, (SslProtocols)ServicePointManager.SecurityProtocol, ServicePointManager.CheckCertificateRevocationList);
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00068DDF File Offset: 0x00066FDF
		public IAsyncResult BeginAuthenticateAsClient(AsyncCallback asyncCallback, object state)
		{
			return this._sslStream.BeginAuthenticateAsClient(this._host, this._clientCertificates, (SslProtocols)ServicePointManager.SecurityProtocol, ServicePointManager.CheckCertificateRevocationList, asyncCallback, state);
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00068E04 File Offset: 0x00067004
		public void EndAuthenticateAsClient(IAsyncResult asyncResult)
		{
			this._sslStream.EndAuthenticateAsClient(asyncResult);
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x00068E12 File Offset: 0x00067012
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			return this._sslStream.BeginWrite(buffer, offset, size, callback, state);
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x00068E26 File Offset: 0x00067026
		public override void EndWrite(IAsyncResult result)
		{
			this._sslStream.EndWrite(result);
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x00068E34 File Offset: 0x00067034
		public override void Write(byte[] buffer, int offset, int size)
		{
			this._sslStream.Write(buffer, offset, size);
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x00068E44 File Offset: 0x00067044
		public override int Read(byte[] buffer, int offset, int size)
		{
			return this._sslStream.Read(buffer, offset, size);
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x00068E54 File Offset: 0x00067054
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this._sslStream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x00068E68 File Offset: 0x00067068
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this._sslStream.EndRead(asyncResult);
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x00068E76 File Offset: 0x00067076
		public override void Close()
		{
			base.Close();
			if (this._sslStream != null)
			{
				this._sslStream.Close();
			}
		}

		// Token: 0x04000F06 RID: 3846
		private SslStream _sslStream;

		// Token: 0x04000F07 RID: 3847
		private string _host;

		// Token: 0x04000F08 RID: 3848
		private X509CertificateCollection _clientCertificates;
	}
}
