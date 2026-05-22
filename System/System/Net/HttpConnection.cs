using System;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000509 RID: 1289
	internal sealed class HttpConnection
	{
		// Token: 0x06002198 RID: 8600 RVA: 0x00086788 File Offset: 0x00084988
		public HttpConnection(Socket sock, EndPointListener epl, bool secure, X509Certificate cert)
		{
			this.sock = sock;
			this.epl = epl;
			this.secure = secure;
			this.cert = cert;
			if (!secure)
			{
				this.stream = new NetworkStream(sock, false);
			}
			else
			{
				this.ssl_stream = epl.Listener.CreateSslStream(new NetworkStream(sock, false), false, delegate(object t, X509Certificate c, X509Chain ch, SslPolicyErrors e)
				{
					if (c == null)
					{
						return true;
					}
					X509Certificate2 x509Certificate = c as X509Certificate2;
					if (x509Certificate == null)
					{
						x509Certificate = new X509Certificate2(c.GetRawCertData());
					}
					this.client_cert = x509Certificate;
					this.client_cert_errors = new int[] { (int)e };
					return true;
				});
				this.stream = this.ssl_stream;
			}
			this.timer = new Timer(new TimerCallback(this.OnTimeout), null, -1, -1);
			if (this.ssl_stream != null)
			{
				this.ssl_stream.AuthenticateAsServer(cert, true, (SslProtocols)ServicePointManager.SecurityProtocol, false);
			}
			this.Init();
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x00086842 File Offset: 0x00084A42
		internal SslStream SslStream
		{
			get
			{
				return this.ssl_stream;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x0600219A RID: 8602 RVA: 0x0008684A File Offset: 0x00084A4A
		internal int[] ClientCertificateErrors
		{
			get
			{
				return this.client_cert_errors;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x00086852 File Offset: 0x00084A52
		internal X509Certificate2 ClientCertificate
		{
			get
			{
				return this.client_cert;
			}
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x0008685C File Offset: 0x00084A5C
		private void Init()
		{
			this.context_bound = false;
			this.i_stream = null;
			this.o_stream = null;
			this.prefix = null;
			this.chunked = false;
			this.ms = new MemoryStream();
			this.position = 0;
			this.input_state = HttpConnection.InputState.RequestLine;
			this.line_state = HttpConnection.LineState.None;
			this.context = new HttpListenerContext(this);
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x000868B8 File Offset: 0x00084AB8
		public bool IsClosed
		{
			get
			{
				return this.sock == null;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600219E RID: 8606 RVA: 0x000868C3 File Offset: 0x00084AC3
		public int Reuses
		{
			get
			{
				return this.reuses;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x000868CB File Offset: 0x00084ACB
		public IPEndPoint LocalEndPoint
		{
			get
			{
				if (this.local_ep != null)
				{
					return this.local_ep;
				}
				this.local_ep = (IPEndPoint)this.sock.LocalEndPoint;
				return this.local_ep;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x060021A0 RID: 8608 RVA: 0x000868F8 File Offset: 0x00084AF8
		public IPEndPoint RemoteEndPoint
		{
			get
			{
				return (IPEndPoint)this.sock.RemoteEndPoint;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x060021A1 RID: 8609 RVA: 0x0008690A File Offset: 0x00084B0A
		public bool IsSecure
		{
			get
			{
				return this.secure;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x060021A2 RID: 8610 RVA: 0x00086912 File Offset: 0x00084B12
		// (set) Token: 0x060021A3 RID: 8611 RVA: 0x0008691A File Offset: 0x00084B1A
		public ListenerPrefix Prefix
		{
			get
			{
				return this.prefix;
			}
			set
			{
				this.prefix = value;
			}
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x00086923 File Offset: 0x00084B23
		private void OnTimeout(object unused)
		{
			this.CloseSocket();
			this.Unbind();
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x00086934 File Offset: 0x00084B34
		public void BeginReadRequest()
		{
			if (this.buffer == null)
			{
				this.buffer = new byte[8192];
			}
			try
			{
				if (this.reuses == 1)
				{
					this.s_timeout = 15000;
				}
				this.timer.Change(this.s_timeout, -1);
				this.stream.BeginRead(this.buffer, 0, 8192, HttpConnection.onread_cb, this);
			}
			catch
			{
				this.timer.Change(-1, -1);
				this.CloseSocket();
				this.Unbind();
			}
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x000869D0 File Offset: 0x00084BD0
		public RequestStream GetRequestStream(bool chunked, long contentlength)
		{
			if (this.i_stream == null)
			{
				byte[] array = this.ms.GetBuffer();
				int num = (int)this.ms.Length;
				this.ms = null;
				if (chunked)
				{
					this.chunked = true;
					this.context.Response.SendChunked = true;
					this.i_stream = new ChunkedInputStream(this.context, this.stream, array, this.position, num - this.position);
				}
				else
				{
					this.i_stream = new RequestStream(this.stream, array, this.position, num - this.position, contentlength);
				}
			}
			return this.i_stream;
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x00086A74 File Offset: 0x00084C74
		public ResponseStream GetResponseStream()
		{
			if (this.o_stream == null)
			{
				HttpListener listener = this.context.Listener;
				if (listener == null)
				{
					return new ResponseStream(this.stream, this.context.Response, true);
				}
				this.o_stream = new ResponseStream(this.stream, this.context.Response, listener.IgnoreWriteExceptions);
			}
			return this.o_stream;
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x00086AD8 File Offset: 0x00084CD8
		private static void OnRead(IAsyncResult ares)
		{
			((HttpConnection)ares.AsyncState).OnReadInternal(ares);
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x00086AEC File Offset: 0x00084CEC
		private void OnReadInternal(IAsyncResult ares)
		{
			this.timer.Change(-1, -1);
			int num = -1;
			try
			{
				num = this.stream.EndRead(ares);
				this.ms.Write(this.buffer, 0, num);
				if (this.ms.Length > 32768L)
				{
					this.SendError("Bad request", 400);
					this.Close(true);
					return;
				}
			}
			catch
			{
				if (this.ms != null && this.ms.Length > 0L)
				{
					this.SendError();
				}
				if (this.sock != null)
				{
					this.CloseSocket();
					this.Unbind();
				}
				return;
			}
			if (num == 0)
			{
				this.CloseSocket();
				this.Unbind();
				return;
			}
			if (this.ProcessInput(this.ms))
			{
				if (!this.context.HaveError && !this.context.Request.FinishInitialization())
				{
					this.Close(true);
					return;
				}
				if (this.context.HaveError)
				{
					this.SendError();
					this.Close(true);
					return;
				}
				if (!this.epl.BindContext(this.context))
				{
					this.SendError("Invalid host", 400);
					this.Close(true);
					return;
				}
				HttpListener listener = this.context.Listener;
				if (this.last_listener != listener)
				{
					this.RemoveConnection();
					listener.AddConnection(this);
					this.last_listener = listener;
				}
				this.context_bound = true;
				listener.RegisterContext(this.context);
				return;
			}
			else
			{
				this.stream.BeginRead(this.buffer, 0, 8192, HttpConnection.onread_cb, this);
			}
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x00086C8C File Offset: 0x00084E8C
		private void RemoveConnection()
		{
			if (this.last_listener == null)
			{
				this.epl.RemoveConnection(this);
				return;
			}
			this.last_listener.RemoveConnection(this);
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x00086CB0 File Offset: 0x00084EB0
		private bool ProcessInput(MemoryStream ms)
		{
			byte[] array = ms.GetBuffer();
			int num = (int)ms.Length;
			int num2 = 0;
			while (!this.context.HaveError)
			{
				if (this.position < num)
				{
					string text;
					try
					{
						text = this.ReadLine(array, this.position, num - this.position, ref num2);
						this.position += num2;
					}
					catch
					{
						this.context.ErrorMessage = "Bad request";
						this.context.ErrorStatus = 400;
						return true;
					}
					if (text == null)
					{
						goto IL_010D;
					}
					if (text == "")
					{
						if (this.input_state != HttpConnection.InputState.RequestLine)
						{
							this.current_line = null;
							ms = null;
							return true;
						}
						continue;
					}
					else
					{
						if (this.input_state == HttpConnection.InputState.RequestLine)
						{
							this.context.Request.SetRequestLine(text);
							this.input_state = HttpConnection.InputState.Headers;
							continue;
						}
						try
						{
							this.context.Request.AddHeader(text);
							continue;
						}
						catch (Exception ex)
						{
							this.context.ErrorMessage = ex.Message;
							this.context.ErrorStatus = 400;
							return true;
						}
						goto IL_010D;
					}
					bool flag;
					return flag;
				}
				IL_010D:
				if (num2 == num)
				{
					ms.SetLength(0L);
					this.position = 0;
				}
				return false;
			}
			return true;
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x00086E00 File Offset: 0x00085000
		private string ReadLine(byte[] buffer, int offset, int len, ref int used)
		{
			if (this.current_line == null)
			{
				this.current_line = new StringBuilder(128);
			}
			int num = offset + len;
			used = 0;
			int num2 = offset;
			while (num2 < num && this.line_state != HttpConnection.LineState.LF)
			{
				used++;
				byte b = buffer[num2];
				if (b == 13)
				{
					this.line_state = HttpConnection.LineState.CR;
				}
				else if (b == 10)
				{
					this.line_state = HttpConnection.LineState.LF;
				}
				else
				{
					this.current_line.Append((char)b);
				}
				num2++;
			}
			string text = null;
			if (this.line_state == HttpConnection.LineState.LF)
			{
				this.line_state = HttpConnection.LineState.None;
				text = this.current_line.ToString();
				this.current_line.Length = 0;
			}
			return text;
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x00086EA4 File Offset: 0x000850A4
		public void SendError(string msg, int status)
		{
			try
			{
				HttpListenerResponse response = this.context.Response;
				response.StatusCode = status;
				response.ContentType = "text/html";
				string text = HttpStatusDescription.Get(status);
				string text2;
				if (msg != null)
				{
					text2 = string.Format("<h1>{0} ({1})</h1>", text, msg);
				}
				else
				{
					text2 = string.Format("<h1>{0}</h1>", text);
				}
				byte[] bytes = this.context.Response.ContentEncoding.GetBytes(text2);
				response.Close(bytes, false);
			}
			catch
			{
			}
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x00086F28 File Offset: 0x00085128
		public void SendError()
		{
			this.SendError(this.context.ErrorMessage, this.context.ErrorStatus);
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x00086F46 File Offset: 0x00085146
		private void Unbind()
		{
			if (this.context_bound)
			{
				this.epl.UnbindContext(this.context);
				this.context_bound = false;
			}
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x00086F68 File Offset: 0x00085168
		public void Close()
		{
			this.Close(false);
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x00086F74 File Offset: 0x00085174
		private void CloseSocket()
		{
			if (this.sock == null)
			{
				return;
			}
			try
			{
				this.sock.Close();
			}
			catch
			{
			}
			finally
			{
				this.sock = null;
			}
			this.RemoveConnection();
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x00086FC8 File Offset: 0x000851C8
		internal void Close(bool force_close)
		{
			if (this.sock != null)
			{
				Stream responseStream = this.GetResponseStream();
				if (responseStream != null)
				{
					responseStream.Close();
				}
				this.o_stream = null;
			}
			if (this.sock == null)
			{
				return;
			}
			force_close |= !this.context.Request.KeepAlive;
			if (!force_close)
			{
				force_close = this.context.Response.Headers["connection"] == "close";
			}
			if (force_close || !this.context.Request.FlushInput())
			{
				Socket socket = this.sock;
				this.sock = null;
				try
				{
					if (socket != null)
					{
						socket.Shutdown(SocketShutdown.Both);
					}
				}
				catch
				{
				}
				finally
				{
					if (socket != null)
					{
						socket.Close();
					}
				}
				this.Unbind();
				this.RemoveConnection();
				return;
			}
			if (this.chunked && !this.context.Response.ForceCloseChunked)
			{
				this.reuses++;
				this.Unbind();
				this.Init();
				this.BeginReadRequest();
				return;
			}
			this.reuses++;
			this.Unbind();
			this.Init();
			this.BeginReadRequest();
		}

		// Token: 0x04001541 RID: 5441
		private static AsyncCallback onread_cb = new AsyncCallback(HttpConnection.OnRead);

		// Token: 0x04001542 RID: 5442
		private const int BufferSize = 8192;

		// Token: 0x04001543 RID: 5443
		private Socket sock;

		// Token: 0x04001544 RID: 5444
		private Stream stream;

		// Token: 0x04001545 RID: 5445
		private EndPointListener epl;

		// Token: 0x04001546 RID: 5446
		private MemoryStream ms;

		// Token: 0x04001547 RID: 5447
		private byte[] buffer;

		// Token: 0x04001548 RID: 5448
		private HttpListenerContext context;

		// Token: 0x04001549 RID: 5449
		private StringBuilder current_line;

		// Token: 0x0400154A RID: 5450
		private ListenerPrefix prefix;

		// Token: 0x0400154B RID: 5451
		private RequestStream i_stream;

		// Token: 0x0400154C RID: 5452
		private ResponseStream o_stream;

		// Token: 0x0400154D RID: 5453
		private bool chunked;

		// Token: 0x0400154E RID: 5454
		private int reuses;

		// Token: 0x0400154F RID: 5455
		private bool context_bound;

		// Token: 0x04001550 RID: 5456
		private bool secure;

		// Token: 0x04001551 RID: 5457
		private X509Certificate cert;

		// Token: 0x04001552 RID: 5458
		private int s_timeout = 90000;

		// Token: 0x04001553 RID: 5459
		private Timer timer;

		// Token: 0x04001554 RID: 5460
		private IPEndPoint local_ep;

		// Token: 0x04001555 RID: 5461
		private HttpListener last_listener;

		// Token: 0x04001556 RID: 5462
		private int[] client_cert_errors;

		// Token: 0x04001557 RID: 5463
		private X509Certificate2 client_cert;

		// Token: 0x04001558 RID: 5464
		private SslStream ssl_stream;

		// Token: 0x04001559 RID: 5465
		private HttpConnection.InputState input_state;

		// Token: 0x0400155A RID: 5466
		private HttpConnection.LineState line_state;

		// Token: 0x0400155B RID: 5467
		private int position;

		// Token: 0x0200050A RID: 1290
		private enum InputState
		{
			// Token: 0x0400155D RID: 5469
			RequestLine,
			// Token: 0x0400155E RID: 5470
			Headers
		}

		// Token: 0x0200050B RID: 1291
		private enum LineState
		{
			// Token: 0x04001560 RID: 5472
			None,
			// Token: 0x04001561 RID: 5473
			CR,
			// Token: 0x04001562 RID: 5474
			LF
		}
	}
}
