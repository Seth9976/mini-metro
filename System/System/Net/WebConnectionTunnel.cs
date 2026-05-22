using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x02000548 RID: 1352
	internal class WebConnectionTunnel
	{
		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060024BA RID: 9402 RVA: 0x000928C2 File Offset: 0x00090AC2
		public HttpWebRequest Request { get; }

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x000928CA File Offset: 0x00090ACA
		public Uri ConnectUri { get; }

		// Token: 0x060024BC RID: 9404 RVA: 0x000928D2 File Offset: 0x00090AD2
		public WebConnectionTunnel(HttpWebRequest request, Uri connectUri)
		{
			this.Request = request;
			this.ConnectUri = connectUri;
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060024BD RID: 9405 RVA: 0x000928E8 File Offset: 0x00090AE8
		// (set) Token: 0x060024BE RID: 9406 RVA: 0x000928F0 File Offset: 0x00090AF0
		public bool Success { get; private set; }

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x000928F9 File Offset: 0x00090AF9
		// (set) Token: 0x060024C0 RID: 9408 RVA: 0x00092901 File Offset: 0x00090B01
		public bool CloseConnection { get; private set; }

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060024C1 RID: 9409 RVA: 0x0009290A File Offset: 0x00090B0A
		// (set) Token: 0x060024C2 RID: 9410 RVA: 0x00092912 File Offset: 0x00090B12
		public int StatusCode { get; private set; }

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x060024C3 RID: 9411 RVA: 0x0009291B File Offset: 0x00090B1B
		// (set) Token: 0x060024C4 RID: 9412 RVA: 0x00092923 File Offset: 0x00090B23
		public string StatusDescription { get; private set; }

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060024C5 RID: 9413 RVA: 0x0009292C File Offset: 0x00090B2C
		// (set) Token: 0x060024C6 RID: 9414 RVA: 0x00092934 File Offset: 0x00090B34
		public string[] Challenge { get; private set; }

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x0009293D File Offset: 0x00090B3D
		// (set) Token: 0x060024C8 RID: 9416 RVA: 0x00092945 File Offset: 0x00090B45
		public WebHeaderCollection Headers { get; private set; }

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x060024C9 RID: 9417 RVA: 0x0009294E File Offset: 0x00090B4E
		// (set) Token: 0x060024CA RID: 9418 RVA: 0x00092956 File Offset: 0x00090B56
		public Version ProxyVersion { get; private set; }

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x0009295F File Offset: 0x00090B5F
		// (set) Token: 0x060024CC RID: 9420 RVA: 0x00092967 File Offset: 0x00090B67
		public byte[] Data { get; private set; }

		// Token: 0x060024CD RID: 9421 RVA: 0x00092970 File Offset: 0x00090B70
		internal async Task Initialize(Stream stream, CancellationToken cancellationToken)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CONNECT ");
			stringBuilder.Append(this.Request.Address.Host);
			stringBuilder.Append(':');
			stringBuilder.Append(this.Request.Address.Port);
			stringBuilder.Append(" HTTP/");
			if (this.Request.ProtocolVersion == HttpVersion.Version11)
			{
				stringBuilder.Append("1.1");
			}
			else
			{
				stringBuilder.Append("1.0");
			}
			stringBuilder.Append("\r\nHost: ");
			stringBuilder.Append(this.Request.Address.Authority);
			bool flag = false;
			string[] challenge = this.Challenge;
			this.Challenge = null;
			string text = this.Request.Headers["Proxy-Authorization"];
			bool have_auth = text != null;
			if (have_auth)
			{
				stringBuilder.Append("\r\nProxy-Authorization: ");
				stringBuilder.Append(text);
				flag = text.ToUpper().Contains("NTLM");
			}
			else if (challenge != null && this.StatusCode == 407)
			{
				ICredentials credentials = this.Request.Proxy.Credentials;
				have_auth = true;
				if (this.connectRequest == null)
				{
					this.connectRequest = (HttpWebRequest)WebRequest.Create(string.Concat(new string[]
					{
						this.ConnectUri.Scheme,
						"://",
						this.ConnectUri.Host,
						":",
						this.ConnectUri.Port.ToString(),
						"/"
					}));
					this.connectRequest.Method = "CONNECT";
					this.connectRequest.Credentials = credentials;
				}
				if (credentials != null)
				{
					for (int i = 0; i < challenge.Length; i++)
					{
						Authorization authorization = AuthenticationManager.Authenticate(challenge[i], this.connectRequest, credentials);
						if (authorization != null)
						{
							flag = authorization.ModuleAuthenticationType == "NTLM";
							stringBuilder.Append("\r\nProxy-Authorization: ");
							stringBuilder.Append(authorization.Message);
							break;
						}
					}
				}
			}
			if (flag)
			{
				stringBuilder.Append("\r\nProxy-Connection: keep-alive");
				this.ntlmAuthState++;
			}
			stringBuilder.Append("\r\n\r\n");
			this.StatusCode = 0;
			byte[] bytes = Encoding.Default.GetBytes(stringBuilder.ToString());
			await stream.WriteAsync(bytes, 0, bytes.Length, cancellationToken).ConfigureAwait(false);
			ValueTuple<WebHeaderCollection, byte[], int> valueTuple = await this.ReadHeaders(stream, cancellationToken).ConfigureAwait(false);
			this.Headers = valueTuple.Item1;
			this.Data = valueTuple.Item2;
			this.StatusCode = valueTuple.Item3;
			if ((!have_auth || this.ntlmAuthState == WebConnectionTunnel.NtlmAuthState.Challenge) && this.Headers != null && this.StatusCode == 407)
			{
				string text2 = this.Headers["Connection"];
				if (!string.IsNullOrEmpty(text2) && text2.ToLower() == "close")
				{
					this.CloseConnection = true;
				}
				this.Challenge = this.Headers.GetValues("Proxy-Authenticate");
				this.Success = false;
			}
			else
			{
				this.Success = this.StatusCode == 200 && this.Headers != null;
			}
			if (this.Challenge == null && (this.StatusCode == 401 || this.StatusCode == 407))
			{
				HttpWebResponse httpWebResponse = new HttpWebResponse(this.ConnectUri, "CONNECT", (HttpStatusCode)this.StatusCode, this.Headers);
				throw new WebException((this.StatusCode == 407) ? "(407) Proxy Authentication Required" : "(401) Unauthorized", null, WebExceptionStatus.ProtocolError, httpWebResponse);
			}
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x000929C4 File Offset: 0x00090BC4
		private async Task<ValueTuple<WebHeaderCollection, byte[], int>> ReadHeaders(Stream stream, CancellationToken cancellationToken)
		{
			byte[] retBuffer = null;
			int status = 200;
			byte[] buffer = new byte[1024];
			MemoryStream ms = new MemoryStream();
			int num2;
			WebHeaderCollection webHeaderCollection;
			for (;;)
			{
				cancellationToken.ThrowIfCancellationRequested();
				int num = await stream.ReadAsync(buffer, 0, 1024, cancellationToken).ConfigureAwait(false);
				if (num == 0)
				{
					break;
				}
				ms.Write(buffer, 0, num);
				num2 = 0;
				string text = null;
				bool flag = false;
				webHeaderCollection = new WebHeaderCollection();
				while (WebConnection.ReadLine(ms.GetBuffer(), ref num2, (int)ms.Length, ref text))
				{
					if (text == null)
					{
						goto Block_2;
					}
					if (flag)
					{
						webHeaderCollection.Add(text);
					}
					else
					{
						string[] array = text.Split(' ', StringSplitOptions.None);
						if (array.Length < 2)
						{
							goto Block_6;
						}
						if (string.Compare(array[0], "HTTP/1.1", true) == 0)
						{
							this.ProxyVersion = HttpVersion.Version11;
						}
						else
						{
							if (string.Compare(array[0], "HTTP/1.0", true) != 0)
							{
								goto IL_022A;
							}
							this.ProxyVersion = HttpVersion.Version10;
						}
						status = (int)uint.Parse(array[1]);
						if (array.Length >= 3)
						{
							this.StatusDescription = string.Join(" ", array, 2, array.Length - 2);
						}
						flag = true;
					}
				}
			}
			throw WebConnection.GetException(WebExceptionStatus.ServerProtocolViolation, null);
			Block_2:
			string text2 = webHeaderCollection["Content-Length"];
			int num3;
			if (string.IsNullOrEmpty(text2) || !int.TryParse(text2, out num3))
			{
				num3 = 0;
			}
			if (ms.Length - (long)num2 - (long)num3 > 0L)
			{
				retBuffer = new byte[ms.Length - (long)num2 - (long)num3];
				Buffer.BlockCopy(ms.GetBuffer(), num2 + num3, retBuffer, 0, retBuffer.Length);
			}
			else
			{
				this.FlushContents(stream, num3 - (int)(ms.Length - (long)num2));
			}
			return new ValueTuple<WebHeaderCollection, byte[], int>(webHeaderCollection, retBuffer, status);
			Block_6:
			throw WebConnection.GetException(WebExceptionStatus.ServerProtocolViolation, null);
			IL_022A:
			throw WebConnection.GetException(WebExceptionStatus.ServerProtocolViolation, null);
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x00092A18 File Offset: 0x00090C18
		private void FlushContents(Stream stream, int contentLength)
		{
			while (contentLength > 0)
			{
				byte[] array = new byte[contentLength];
				int num = stream.Read(array, 0, contentLength);
				if (num <= 0)
				{
					break;
				}
				contentLength -= num;
			}
		}

		// Token: 0x0400171C RID: 5916
		private HttpWebRequest connectRequest;

		// Token: 0x0400171D RID: 5917
		private WebConnectionTunnel.NtlmAuthState ntlmAuthState;

		// Token: 0x02000549 RID: 1353
		private enum NtlmAuthState
		{
			// Token: 0x04001727 RID: 5927
			None,
			// Token: 0x04001728 RID: 5928
			Challenge,
			// Token: 0x04001729 RID: 5929
			Response
		}
	}
}
