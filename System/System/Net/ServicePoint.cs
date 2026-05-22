using System;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using Unity;

namespace System.Net
{
	/// <summary>Provides connection management for HTTP connections.</summary>
	// Token: 0x02000531 RID: 1329
	public class ServicePoint
	{
		// Token: 0x060023B7 RID: 9143 RVA: 0x0008EB80 File Offset: 0x0008CD80
		internal ServicePoint(ServicePointManager.SPKey key, Uri uri, int connectionLimit, int maxIdleTime)
		{
			this.sendContinue = true;
			this.hostE = new object();
			this.connectionLeaseTimeout = -1;
			this.receiveBufferSize = -1;
			base..ctor();
			this.Key = key;
			this.uri = uri;
			this.connectionLimit = connectionLimit;
			this.maxIdleTime = maxIdleTime;
			this.Scheduler = new ServicePointScheduler(this, connectionLimit, maxIdleTime);
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x060023B8 RID: 9144 RVA: 0x0008EBDF File Offset: 0x0008CDDF
		internal ServicePointManager.SPKey Key { get; }

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x0008EBE7 File Offset: 0x0008CDE7
		// (set) Token: 0x060023BA RID: 9146 RVA: 0x0008EBEF File Offset: 0x0008CDEF
		private ServicePointScheduler Scheduler { get; set; }

		/// <summary>Gets the Uniform Resource Identifier (URI) of the server that this <see cref="T:System.Net.ServicePoint" /> object connects to.</summary>
		/// <returns>An instance of the <see cref="T:System.Uri" /> class that contains the URI of the Internet server that this <see cref="T:System.Net.ServicePoint" /> object connects to.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Net.ServicePoint" /> is in host mode.</exception>
		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x060023BB RID: 9147 RVA: 0x0008EBF8 File Offset: 0x0008CDF8
		public Uri Address
		{
			get
			{
				return this.uri;
			}
		}

		/// <summary>Specifies the delegate to associate a local <see cref="T:System.Net.IPEndPoint" /> with a <see cref="T:System.Net.ServicePoint" />.</summary>
		/// <returns>A delegate that forces a <see cref="T:System.Net.ServicePoint" /> to use a particular local Internet Protocol (IP) address and port number. The default value is null.</returns>
		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x060023BC RID: 9148 RVA: 0x0008EC00 File Offset: 0x0008CE00
		// (set) Token: 0x060023BD RID: 9149 RVA: 0x0008EC08 File Offset: 0x0008CE08
		public BindIPEndPoint BindIPEndPointDelegate
		{
			get
			{
				return this.endPointCallback;
			}
			set
			{
				this.endPointCallback = value;
			}
		}

		/// <summary>Gets or sets the number of milliseconds after which an active <see cref="T:System.Net.ServicePoint" /> connection is closed.</summary>
		/// <returns>A <see cref="T:System.Int32" /> that specifies the number of milliseconds that an active <see cref="T:System.Net.ServicePoint" /> connection remains open. The default is -1, which allows an active <see cref="T:System.Net.ServicePoint" /> connection to stay connected indefinitely. Set this property to 0 to force <see cref="T:System.Net.ServicePoint" /> connections to close after servicing a request.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a set operation is a negative number less than -1.</exception>
		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x060023BE RID: 9150 RVA: 0x0008EC11 File Offset: 0x0008CE11
		// (set) Token: 0x060023BF RID: 9151 RVA: 0x0008EC19 File Offset: 0x0008CE19
		public int ConnectionLeaseTimeout
		{
			get
			{
				return this.connectionLeaseTimeout;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.connectionLeaseTimeout = value;
			}
		}

		/// <summary>Gets or sets the maximum number of connections allowed on this <see cref="T:System.Net.ServicePoint" /> object.</summary>
		/// <returns>The maximum number of connections allowed on this <see cref="T:System.Net.ServicePoint" /> object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The connection limit is equal to or less than 0. </exception>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Net.DnsPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x060023C0 RID: 9152 RVA: 0x0008EC31 File Offset: 0x0008CE31
		// (set) Token: 0x060023C1 RID: 9153 RVA: 0x0008EC39 File Offset: 0x0008CE39
		public int ConnectionLimit
		{
			get
			{
				return this.connectionLimit;
			}
			set
			{
				this.connectionLimit = value;
				if (!this.disposed)
				{
					this.Scheduler.ConnectionLimit = value;
				}
			}
		}

		/// <summary>Gets the connection name. </summary>
		/// <returns>A <see cref="T:System.String" /> that represents the connection name. </returns>
		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x060023C2 RID: 9154 RVA: 0x0008EC56 File Offset: 0x0008CE56
		public string ConnectionName
		{
			get
			{
				return this.uri.Scheme;
			}
		}

		/// <summary>Gets the number of open connections associated with this <see cref="T:System.Net.ServicePoint" /> object.</summary>
		/// <returns>The number of open connections associated with this <see cref="T:System.Net.ServicePoint" /> object.</returns>
		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x060023C3 RID: 9155 RVA: 0x0008EC63 File Offset: 0x0008CE63
		public int CurrentConnections
		{
			get
			{
				if (!this.disposed)
				{
					return this.Scheduler.CurrentConnections;
				}
				return 0;
			}
		}

		/// <summary>Gets the date and time that the <see cref="T:System.Net.ServicePoint" /> object was last connected to a host.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> object that contains the date and time at which the <see cref="T:System.Net.ServicePoint" /> object was last connected.</returns>
		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x060023C4 RID: 9156 RVA: 0x0008EC7C File Offset: 0x0008CE7C
		public DateTime IdleSince
		{
			get
			{
				if (this.disposed)
				{
					return DateTime.MinValue;
				}
				return this.Scheduler.IdleSince.ToLocalTime();
			}
		}

		/// <summary>Gets or sets the amount of time a connection associated with the <see cref="T:System.Net.ServicePoint" /> object can remain idle before the connection is closed.</summary>
		/// <returns>The length of time, in milliseconds, that a connection associated with the <see cref="T:System.Net.ServicePoint" /> object can remain idle before it is closed and reused for another connection.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <see cref="P:System.Net.ServicePoint.MaxIdleTime" /> is set to less than <see cref="F:System.Threading.Timeout.Infinite" /> or greater than <see cref="F:System.Int32.MaxValue" />. </exception>
		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x060023C5 RID: 9157 RVA: 0x0008ECAA File Offset: 0x0008CEAA
		// (set) Token: 0x060023C6 RID: 9158 RVA: 0x0008ECB2 File Offset: 0x0008CEB2
		public int MaxIdleTime
		{
			get
			{
				return this.maxIdleTime;
			}
			set
			{
				this.maxIdleTime = value;
				if (!this.disposed)
				{
					this.Scheduler.MaxIdleTime = value;
				}
			}
		}

		/// <summary>Gets the version of the HTTP protocol that the <see cref="T:System.Net.ServicePoint" /> object uses.</summary>
		/// <returns>A <see cref="T:System.Version" /> object that contains the HTTP protocol version that the <see cref="T:System.Net.ServicePoint" /> object uses.</returns>
		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x060023C7 RID: 9159 RVA: 0x0008ECCF File Offset: 0x0008CECF
		public virtual Version ProtocolVersion
		{
			get
			{
				return this.protocolVersion;
			}
		}

		/// <summary>Gets or sets the size of the receiving buffer for the socket used by this <see cref="T:System.Net.ServicePoint" />.</summary>
		/// <returns>A <see cref="T:System.Int32" /> that contains the size, in bytes, of the receive buffer. The default is 8192.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a set operation is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x060023C8 RID: 9160 RVA: 0x0008ECD7 File Offset: 0x0008CED7
		// (set) Token: 0x060023C9 RID: 9161 RVA: 0x0008ECDF File Offset: 0x0008CEDF
		public int ReceiveBufferSize
		{
			get
			{
				return this.receiveBufferSize;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.receiveBufferSize = value;
			}
		}

		/// <summary>Indicates whether the <see cref="T:System.Net.ServicePoint" /> object supports pipelined connections.</summary>
		/// <returns>true if the <see cref="T:System.Net.ServicePoint" /> object supports pipelined connections; otherwise, false.</returns>
		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x060023CA RID: 9162 RVA: 0x0008ECF7 File Offset: 0x0008CEF7
		public bool SupportsPipelining
		{
			get
			{
				return HttpVersion.Version11.Equals(this.protocolVersion);
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that determines whether 100-Continue behavior is used.</summary>
		/// <returns>true to expect 100-Continue responses for POST requests; otherwise, false. The default value is true.</returns>
		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x060023CB RID: 9163 RVA: 0x0008ED09 File Offset: 0x0008CF09
		// (set) Token: 0x060023CC RID: 9164 RVA: 0x0008ED11 File Offset: 0x0008CF11
		public bool Expect100Continue
		{
			get
			{
				return this.SendContinue;
			}
			set
			{
				this.SendContinue = value;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that determines whether the Nagle algorithm is used on connections managed by this <see cref="T:System.Net.ServicePoint" /> object.</summary>
		/// <returns>true to use the Nagle algorithm; otherwise, false. The default value is true.</returns>
		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x060023CD RID: 9165 RVA: 0x0008ED1A File Offset: 0x0008CF1A
		// (set) Token: 0x060023CE RID: 9166 RVA: 0x0008ED22 File Offset: 0x0008CF22
		public bool UseNagleAlgorithm
		{
			get
			{
				return this.useNagle;
			}
			set
			{
				this.useNagle = value;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x060023CF RID: 9167 RVA: 0x0008ED2B File Offset: 0x0008CF2B
		// (set) Token: 0x060023D0 RID: 9168 RVA: 0x0008ED57 File Offset: 0x0008CF57
		internal bool SendContinue
		{
			get
			{
				return this.sendContinue && (this.protocolVersion == null || this.protocolVersion == HttpVersion.Version11);
			}
			set
			{
				this.sendContinue = value;
			}
		}

		/// <summary>Enables or disables the keep-alive option on a TCP connection.</summary>
		/// <param name="enabled">If set to true, then the TCP keep-alive option on a TCP connection will be enabled using the specified <paramref name="keepAliveTime " />and <paramref name="keepAliveInterval" /> values. If set to false, then the TCP keep-alive option is disabled and the remaining parameters are ignored.The default value is false.</param>
		/// <param name="keepAliveTime">Specifies the timeout, in milliseconds, with no activity until the first keep-alive packet is sent. The value must be greater than 0.  If a value of less than or equal to zero is passed an <see cref="T:System.ArgumentOutOfRangeException" /> is thrown.</param>
		/// <param name="keepAliveInterval">Specifies the interval, in milliseconds, between when successive keep-alive packets are sent if no acknowledgement is received.The value must be greater than 0.  If a value of less than or equal to zero is passed an <see cref="T:System.ArgumentOutOfRangeException" /> is thrown.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for <paramref name="keepAliveTime" /> or <paramref name="keepAliveInterval" /> parameter is less than or equal to 0.</exception>
		// Token: 0x060023D1 RID: 9169 RVA: 0x0008ED60 File Offset: 0x0008CF60
		public void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval)
		{
			if (enabled)
			{
				if (keepAliveTime <= 0)
				{
					throw new ArgumentOutOfRangeException("keepAliveTime", "Must be greater than 0");
				}
				if (keepAliveInterval <= 0)
				{
					throw new ArgumentOutOfRangeException("keepAliveInterval", "Must be greater than 0");
				}
			}
			this.tcp_keepalive = enabled;
			this.tcp_keepalive_time = keepAliveTime;
			this.tcp_keepalive_interval = keepAliveInterval;
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x0008EDB0 File Offset: 0x0008CFB0
		internal void KeepAliveSetup(Socket socket)
		{
			if (!this.tcp_keepalive)
			{
				return;
			}
			byte[] array = new byte[12];
			ServicePoint.PutBytes(array, this.tcp_keepalive ? 1U : 0U, 0);
			ServicePoint.PutBytes(array, (uint)this.tcp_keepalive_time, 4);
			ServicePoint.PutBytes(array, (uint)this.tcp_keepalive_interval, 8);
			socket.IOControl((IOControlCode)((ulong)(-1744830460)), array, null);
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x0008EE0C File Offset: 0x0008D00C
		private static void PutBytes(byte[] bytes, uint v, int offset)
		{
			if (BitConverter.IsLittleEndian)
			{
				bytes[offset] = (byte)(v & 255U);
				bytes[offset + 1] = (byte)((v & 65280U) >> 8);
				bytes[offset + 2] = (byte)((v & 16711680U) >> 16);
				bytes[offset + 3] = (byte)((v & 4278190080U) >> 24);
				return;
			}
			bytes[offset + 3] = (byte)(v & 255U);
			bytes[offset + 2] = (byte)((v & 65280U) >> 8);
			bytes[offset + 1] = (byte)((v & 16711680U) >> 16);
			bytes[offset] = (byte)((v & 4278190080U) >> 24);
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x060023D4 RID: 9172 RVA: 0x0008EE95 File Offset: 0x0008D095
		// (set) Token: 0x060023D5 RID: 9173 RVA: 0x0008EE9D File Offset: 0x0008D09D
		internal bool UsesProxy
		{
			get
			{
				return this.usesProxy;
			}
			set
			{
				this.usesProxy = value;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060023D6 RID: 9174 RVA: 0x0008EEA6 File Offset: 0x0008D0A6
		// (set) Token: 0x060023D7 RID: 9175 RVA: 0x0008EEAE File Offset: 0x0008D0AE
		internal bool UseConnect
		{
			get
			{
				return this.useConnect;
			}
			set
			{
				this.useConnect = value;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060023D8 RID: 9176 RVA: 0x0008EEB8 File Offset: 0x0008D0B8
		private bool HasTimedOut
		{
			get
			{
				int dnsRefreshTimeout = ServicePointManager.DnsRefreshTimeout;
				return dnsRefreshTimeout != -1 && this.lastDnsResolve + TimeSpan.FromMilliseconds((double)dnsRefreshTimeout) < DateTime.UtcNow;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060023D9 RID: 9177 RVA: 0x0008EEF0 File Offset: 0x0008D0F0
		internal IPHostEntry HostEntry
		{
			get
			{
				object obj = this.hostE;
				lock (obj)
				{
					string text = this.uri.Host;
					if (this.uri.HostNameType == UriHostNameType.IPv6 || this.uri.HostNameType == UriHostNameType.IPv4)
					{
						if (this.host != null)
						{
							return this.host;
						}
						if (this.uri.HostNameType == UriHostNameType.IPv6)
						{
							text = text.Substring(1, text.Length - 2);
						}
						this.host = new IPHostEntry();
						this.host.AddressList = new IPAddress[] { IPAddress.Parse(text) };
						return this.host;
					}
					else
					{
						if (!this.HasTimedOut && this.host != null)
						{
							return this.host;
						}
						this.lastDnsResolve = DateTime.UtcNow;
						try
						{
							this.host = Dns.GetHostEntry(text);
						}
						catch
						{
							return null;
						}
					}
				}
				return this.host;
			}
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x0008EFFC File Offset: 0x0008D1FC
		internal void SetVersion(Version version)
		{
			this.protocolVersion = version;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x0008F008 File Offset: 0x0008D208
		internal void SendRequest(WebOperation operation, string groupName)
		{
			lock (this)
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(typeof(ServicePoint).FullName);
				}
				this.Scheduler.SendRequest(operation, groupName);
			}
		}

		/// <summary>Removes the specified connection group from this <see cref="T:System.Net.ServicePoint" /> object.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value that indicates whether the connection group was closed.</returns>
		/// <param name="connectionGroupName">The name of the connection group that contains the connections to close and remove from this service point. </param>
		// Token: 0x060023DC RID: 9180 RVA: 0x0008F068 File Offset: 0x0008D268
		public bool CloseConnectionGroup(string connectionGroupName)
		{
			bool flag2;
			lock (this)
			{
				if (this.disposed)
				{
					flag2 = true;
				}
				else
				{
					flag2 = this.Scheduler.CloseConnectionGroup(connectionGroupName);
				}
			}
			return flag2;
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x0008F0B8 File Offset: 0x0008D2B8
		internal void FreeServicePoint()
		{
			this.disposed = true;
			this.Scheduler = null;
		}

		/// <summary>Gets the certificate received for this <see cref="T:System.Net.ServicePoint" /> object.</summary>
		/// <returns>An instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> class that contains the security certificate received for this <see cref="T:System.Net.ServicePoint" /> object.</returns>
		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060023DE RID: 9182 RVA: 0x0008F0C8 File Offset: 0x0008D2C8
		public X509Certificate Certificate
		{
			get
			{
				object serverCertificateOrBytes = this.m_ServerCertificateOrBytes;
				if (serverCertificateOrBytes != null && serverCertificateOrBytes.GetType() == typeof(byte[]))
				{
					return (X509Certificate)(this.m_ServerCertificateOrBytes = new X509Certificate((byte[])serverCertificateOrBytes));
				}
				return serverCertificateOrBytes as X509Certificate;
			}
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x0008F116 File Offset: 0x0008D316
		internal void UpdateServerCertificate(X509Certificate certificate)
		{
			if (certificate != null)
			{
				this.m_ServerCertificateOrBytes = certificate.GetRawCertData();
				return;
			}
			this.m_ServerCertificateOrBytes = null;
		}

		/// <summary>Gets the last client certificate sent to the server.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object that contains the public values of the last client certificate sent to the server.</returns>
		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060023E0 RID: 9184 RVA: 0x0008F130 File Offset: 0x0008D330
		public X509Certificate ClientCertificate
		{
			get
			{
				object clientCertificateOrBytes = this.m_ClientCertificateOrBytes;
				if (clientCertificateOrBytes != null && clientCertificateOrBytes.GetType() == typeof(byte[]))
				{
					return (X509Certificate)(this.m_ClientCertificateOrBytes = new X509Certificate((byte[])clientCertificateOrBytes));
				}
				return clientCertificateOrBytes as X509Certificate;
			}
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x0008F17E File Offset: 0x0008D37E
		internal void UpdateClientCertificate(X509Certificate certificate)
		{
			if (certificate != null)
			{
				this.m_ClientCertificateOrBytes = certificate.GetRawCertData();
				return;
			}
			this.m_ClientCertificateOrBytes = null;
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x0008F198 File Offset: 0x0008D398
		internal bool CallEndPointDelegate(Socket sock, IPEndPoint remote)
		{
			if (this.endPointCallback == null)
			{
				return true;
			}
			int num = 0;
			checked
			{
				for (;;)
				{
					IPEndPoint ipendPoint = null;
					try
					{
						ipendPoint = this.endPointCallback(this, remote, num);
					}
					catch
					{
						return false;
					}
					if (ipendPoint == null)
					{
						break;
					}
					try
					{
						sock.Bind(ipendPoint);
					}
					catch (SocketException)
					{
						num++;
						continue;
					}
					return true;
				}
				return true;
			}
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal ServicePoint()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400167A RID: 5754
		private readonly Uri uri;

		// Token: 0x0400167B RID: 5755
		private DateTime lastDnsResolve;

		// Token: 0x0400167C RID: 5756
		private Version protocolVersion;

		// Token: 0x0400167D RID: 5757
		private IPHostEntry host;

		// Token: 0x0400167E RID: 5758
		private bool usesProxy;

		// Token: 0x0400167F RID: 5759
		private bool sendContinue;

		// Token: 0x04001680 RID: 5760
		private bool useConnect;

		// Token: 0x04001681 RID: 5761
		private object hostE;

		// Token: 0x04001682 RID: 5762
		private bool useNagle;

		// Token: 0x04001683 RID: 5763
		private BindIPEndPoint endPointCallback;

		// Token: 0x04001684 RID: 5764
		private bool tcp_keepalive;

		// Token: 0x04001685 RID: 5765
		private int tcp_keepalive_time;

		// Token: 0x04001686 RID: 5766
		private int tcp_keepalive_interval;

		// Token: 0x04001687 RID: 5767
		private bool disposed;

		// Token: 0x04001688 RID: 5768
		private int connectionLeaseTimeout;

		// Token: 0x04001689 RID: 5769
		private int receiveBufferSize;

		// Token: 0x0400168C RID: 5772
		private int connectionLimit;

		// Token: 0x0400168D RID: 5773
		private int maxIdleTime;

		// Token: 0x0400168E RID: 5774
		private object m_ServerCertificateOrBytes;

		// Token: 0x0400168F RID: 5775
		private object m_ClientCertificateOrBytes;
	}
}
