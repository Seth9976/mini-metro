using System;
using System.IO;
using Unity;

namespace System.Net
{
	/// <summary>Encapsulates a File Transfer Protocol (FTP) server's response to a request.</summary>
	// Token: 0x02000417 RID: 1047
	public class FtpWebResponse : WebResponse, IDisposable
	{
		// Token: 0x06001B62 RID: 7010 RVA: 0x0006F4E0 File Offset: 0x0006D6E0
		internal FtpWebResponse(Stream responseStream, long contentLength, Uri responseUri, FtpStatusCode statusCode, string statusLine, DateTime lastModified, string bannerMessage, string welcomeMessage, string exitMessage)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Enter(this, contentLength, statusLine);
			}
			this._responseStream = responseStream;
			if (responseStream == null && contentLength < 0L)
			{
				contentLength = 0L;
			}
			this._contentLength = contentLength;
			this._responseUri = responseUri;
			this._statusCode = statusCode;
			this._statusLine = statusLine;
			this._lastModified = lastModified;
			this._bannerMessage = bannerMessage;
			this._welcomeMessage = welcomeMessage;
			this._exitMessage = exitMessage;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x0006F559 File Offset: 0x0006D759
		internal void UpdateStatus(FtpStatusCode statusCode, string statusLine, string exitMessage)
		{
			this._statusCode = statusCode;
			this._statusLine = statusLine;
			this._exitMessage = exitMessage;
		}

		/// <summary>Retrieves the stream that contains response data sent from an FTP server.</summary>
		/// <returns>A readable <see cref="T:System.IO.Stream" /> instance that contains data returned with the response; otherwise, <see cref="F:System.IO.Stream.Null" /> if no response data was returned by the server.</returns>
		/// <exception cref="T:System.InvalidOperationException">The response did not return a data stream. </exception>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06001B64 RID: 7012 RVA: 0x0006F570 File Offset: 0x0006D770
		public override Stream GetResponseStream()
		{
			Stream stream;
			if (this._responseStream != null)
			{
				stream = this._responseStream;
			}
			else
			{
				stream = (this._responseStream = new FtpWebResponse.EmptyStream());
			}
			return stream;
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x0006F5A0 File Offset: 0x0006D7A0
		internal void SetResponseStream(Stream stream)
		{
			if (stream == null || stream == Stream.Null || stream is FtpWebResponse.EmptyStream)
			{
				return;
			}
			this._responseStream = stream;
		}

		/// <summary>Frees the resources held by the response.</summary>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06001B66 RID: 7014 RVA: 0x0006F5BD File Offset: 0x0006D7BD
		public override void Close()
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Enter(this, null, "Close");
			}
			Stream responseStream = this._responseStream;
			if (responseStream != null)
			{
				responseStream.Close();
			}
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Exit(this, null, "Close");
			}
		}

		/// <summary>Gets the length of the data received from the FTP server.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that contains the number of bytes of data received from the FTP server. </returns>
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001B67 RID: 7015 RVA: 0x0006F5F6 File Offset: 0x0006D7F6
		public override long ContentLength
		{
			get
			{
				return this._contentLength;
			}
		}

		/// <summary>Gets an empty <see cref="T:System.Net.WebHeaderCollection" /> object.</summary>
		/// <returns>An empty <see cref="T:System.Net.WebHeaderCollection" /> object.</returns>
		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001B68 RID: 7016 RVA: 0x0006F600 File Offset: 0x0006D800
		public override WebHeaderCollection Headers
		{
			get
			{
				if (this._ftpRequestHeaders == null)
				{
					lock (this)
					{
						if (this._ftpRequestHeaders == null)
						{
							this._ftpRequestHeaders = new WebHeaderCollection();
						}
					}
				}
				return this._ftpRequestHeaders;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="P:System.Net.FtpWebResponse.Headers" /> property is supported by the <see cref="T:System.Net.FtpWebResponse" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the <see cref="P:System.Net.FtpWebResponse.Headers" /> property is supported by the <see cref="T:System.Net.FtpWebResponse" /> instance; otherwise, false.</returns>
		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001B69 RID: 7017 RVA: 0x00003C98 File Offset: 0x00001E98
		public override bool SupportsHeaders
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the URI that sent the response to the request.</summary>
		/// <returns>A <see cref="T:System.Uri" /> instance that identifies the resource associated with this response.</returns>
		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001B6A RID: 7018 RVA: 0x0006F658 File Offset: 0x0006D858
		public override Uri ResponseUri
		{
			get
			{
				return this._responseUri;
			}
		}

		/// <summary>Gets the most recent status code sent from the FTP server.</summary>
		/// <returns>An <see cref="T:System.Net.FtpStatusCode" /> value that indicates the most recent status code returned with this response.</returns>
		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001B6B RID: 7019 RVA: 0x0006F660 File Offset: 0x0006D860
		public FtpStatusCode StatusCode
		{
			get
			{
				return this._statusCode;
			}
		}

		/// <summary>Gets text that describes a status code sent from the FTP server.</summary>
		/// <returns>A <see cref="T:System.String" /> instance that contains the status code and message returned with this response.</returns>
		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x0006F668 File Offset: 0x0006D868
		public string StatusDescription
		{
			get
			{
				return this._statusLine;
			}
		}

		/// <summary>Gets the date and time that a file on an FTP server was last modified.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> that contains the last modified date and time for a file.</returns>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001B6D RID: 7021 RVA: 0x0006F670 File Offset: 0x0006D870
		public DateTime LastModified
		{
			get
			{
				return this._lastModified;
			}
		}

		/// <summary>Gets the message sent by the FTP server when a connection is established prior to logon.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the banner message sent by the server; otherwise, <see cref="F:System.String.Empty" /> if no message is sent.</returns>
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x0006F678 File Offset: 0x0006D878
		public string BannerMessage
		{
			get
			{
				return this._bannerMessage;
			}
		}

		/// <summary>Gets the message sent by the FTP server when authentication is complete.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the welcome message sent by the server; otherwise, <see cref="F:System.String.Empty" /> if no message is sent.</returns>
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001B6F RID: 7023 RVA: 0x0006F680 File Offset: 0x0006D880
		public string WelcomeMessage
		{
			get
			{
				return this._welcomeMessage;
			}
		}

		/// <summary>Gets the message sent by the server when the FTP session is ending.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the exit message sent by the server; otherwise, <see cref="F:System.String.Empty" /> if no message is sent.</returns>
		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001B70 RID: 7024 RVA: 0x0006F688 File Offset: 0x0006D888
		public string ExitMessage
		{
			get
			{
				return this._exitMessage;
			}
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal FtpWebResponse()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001031 RID: 4145
		internal Stream _responseStream;

		// Token: 0x04001032 RID: 4146
		private long _contentLength;

		// Token: 0x04001033 RID: 4147
		private Uri _responseUri;

		// Token: 0x04001034 RID: 4148
		private FtpStatusCode _statusCode;

		// Token: 0x04001035 RID: 4149
		private string _statusLine;

		// Token: 0x04001036 RID: 4150
		private WebHeaderCollection _ftpRequestHeaders;

		// Token: 0x04001037 RID: 4151
		private DateTime _lastModified;

		// Token: 0x04001038 RID: 4152
		private string _bannerMessage;

		// Token: 0x04001039 RID: 4153
		private string _welcomeMessage;

		// Token: 0x0400103A RID: 4154
		private string _exitMessage;

		// Token: 0x02000418 RID: 1048
		internal sealed class EmptyStream : MemoryStream
		{
			// Token: 0x06001B72 RID: 7026 RVA: 0x0006F690 File Offset: 0x0006D890
			internal EmptyStream()
				: base(Array.Empty<byte>(), false)
			{
			}
		}
	}
}
