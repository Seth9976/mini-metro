using System;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net
{
	// Token: 0x020003EC RID: 1004
	internal class NTAuthentication
	{
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x00068386 File Offset: 0x00066586
		internal bool IsCompleted
		{
			get
			{
				return this._isCompleted;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060019E2 RID: 6626 RVA: 0x0006838E File Offset: 0x0006658E
		internal bool IsValidContext
		{
			get
			{
				return this._securityContext != null && !this._securityContext.IsInvalid;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x000683A8 File Offset: 0x000665A8
		internal string Package
		{
			get
			{
				return this._package;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060019E4 RID: 6628 RVA: 0x000683B0 File Offset: 0x000665B0
		internal bool IsServer
		{
			get
			{
				return this._isServer;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x000683B8 File Offset: 0x000665B8
		internal string ClientSpecifiedSpn
		{
			get
			{
				if (this._clientSpecifiedSpn == null)
				{
					this._clientSpecifiedSpn = this.GetClientSpecifiedSpn();
				}
				return this._clientSpecifiedSpn;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060019E6 RID: 6630 RVA: 0x000683D4 File Offset: 0x000665D4
		internal string ProtocolName
		{
			get
			{
				if (this._protocolName == null)
				{
					string text = null;
					if (this.IsValidContext)
					{
						text = NegotiateStreamPal.QueryContextAuthenticationPackage(this._securityContext);
						if (this.IsCompleted)
						{
							this._protocolName = text;
						}
					}
					return text ?? string.Empty;
				}
				return this._protocolName;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x0006841F File Offset: 0x0006661F
		internal bool IsKerberos
		{
			get
			{
				if (this._lastProtocolName == null)
				{
					this._lastProtocolName = this.ProtocolName;
				}
				return this._lastProtocolName == "Kerberos";
			}
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x00068442 File Offset: 0x00066642
		internal NTAuthentication(bool isServer, string package, NetworkCredential credential, string spn, ContextFlagsPal requestedContextFlags, ChannelBinding channelBinding)
		{
			this.Initialize(isServer, package, credential, spn, requestedContextFlags, channelBinding);
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x0006845C File Offset: 0x0006665C
		private void Initialize(bool isServer, string package, NetworkCredential credential, string spn, ContextFlagsPal requestedContextFlags, ChannelBinding channelBinding)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Enter(this, package, spn, requestedContextFlags, "Initialize");
			}
			this._tokenSize = NegotiateStreamPal.QueryMaxTokenSize(package);
			this._isServer = isServer;
			this._spn = spn;
			this._securityContext = null;
			this._requestedContextFlags = requestedContextFlags;
			this._package = package;
			this._channelBinding = channelBinding;
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, FormattableStringFactory.Create("Peer SPN-> '{0}'", new object[] { this._spn }), "Initialize");
			}
			if (credential == CredentialCache.DefaultCredentials)
			{
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, "using DefaultCredentials", "Initialize");
				}
				this._credentialsHandle = NegotiateStreamPal.AcquireDefaultCredential(package, this._isServer);
				return;
			}
			this._credentialsHandle = NegotiateStreamPal.AcquireCredentialsHandle(package, this._isServer, credential);
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x00068530 File Offset: 0x00066730
		internal SafeDeleteContext GetContext(out SecurityStatusPal status)
		{
			status = new SecurityStatusPal(SecurityStatusPalErrorCode.OK, null);
			if (!this.IsCompleted || !this.IsValidContext)
			{
				NetEventSource.Fail(this, "Should be called only when completed with success, currently is not!", "GetContext");
			}
			if (!this.IsServer)
			{
				NetEventSource.Fail(this, "The method must not be called by the client side!", "GetContext");
			}
			if (!this.IsValidContext)
			{
				status = new SecurityStatusPal(SecurityStatusPalErrorCode.InvalidHandle, null);
				return null;
			}
			return this._securityContext;
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x000685A0 File Offset: 0x000667A0
		internal void CloseContext()
		{
			if (this._securityContext != null && !this._securityContext.IsClosed)
			{
				this._securityContext.Dispose();
			}
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000685C2 File Offset: 0x000667C2
		internal int VerifySignature(byte[] buffer, int offset, int count)
		{
			return NegotiateStreamPal.VerifySignature(this._securityContext, buffer, offset, count);
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x000685D2 File Offset: 0x000667D2
		internal int MakeSignature(byte[] buffer, int offset, int count, ref byte[] output)
		{
			return NegotiateStreamPal.MakeSignature(this._securityContext, buffer, offset, count, ref output);
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x000685E4 File Offset: 0x000667E4
		internal string GetOutgoingBlob(string incomingBlob)
		{
			byte[] array = null;
			if (incomingBlob != null && incomingBlob.Length > 0)
			{
				array = Convert.FromBase64String(incomingBlob);
			}
			byte[] array2 = null;
			if ((this.IsValidContext || this.IsCompleted) && array == null)
			{
				this._isCompleted = true;
			}
			else
			{
				SecurityStatusPal securityStatusPal;
				array2 = this.GetOutgoingBlob(array, true, out securityStatusPal);
			}
			string text = null;
			if (array2 != null && array2.Length != 0)
			{
				text = Convert.ToBase64String(array2);
			}
			if (this.IsCompleted)
			{
				this.CloseContext();
			}
			return text;
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00068650 File Offset: 0x00066850
		internal byte[] GetOutgoingBlob(byte[] incomingBlob, bool thrownOnError)
		{
			SecurityStatusPal securityStatusPal;
			return this.GetOutgoingBlob(incomingBlob, thrownOnError, out securityStatusPal);
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x00068668 File Offset: 0x00066868
		internal byte[] GetOutgoingBlob(byte[] incomingBlob, bool throwOnError, out SecurityStatusPal statusCode)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Enter(this, incomingBlob, "GetOutgoingBlob");
			}
			SecurityBuffer[] array = null;
			if (incomingBlob != null && this._channelBinding != null)
			{
				array = new SecurityBuffer[]
				{
					new SecurityBuffer(incomingBlob, SecurityBufferType.SECBUFFER_TOKEN),
					new SecurityBuffer(this._channelBinding)
				};
			}
			else if (incomingBlob != null)
			{
				array = new SecurityBuffer[]
				{
					new SecurityBuffer(incomingBlob, SecurityBufferType.SECBUFFER_TOKEN)
				};
			}
			else if (this._channelBinding != null)
			{
				array = new SecurityBuffer[]
				{
					new SecurityBuffer(this._channelBinding)
				};
			}
			SecurityBuffer securityBuffer = new SecurityBuffer(this._tokenSize, SecurityBufferType.SECBUFFER_TOKEN);
			bool flag = this._securityContext == null;
			try
			{
				if (!this._isServer)
				{
					statusCode = NegotiateStreamPal.InitializeSecurityContext(this._credentialsHandle, ref this._securityContext, this._spn, this._requestedContextFlags, array, securityBuffer, ref this._contextFlags);
					if (NetEventSource.IsEnabled)
					{
						NetEventSource.Info(this, FormattableStringFactory.Create("SSPIWrapper.InitializeSecurityContext() returns statusCode:0x{0:x8} ({1})", new object[]
						{
							(int)statusCode.ErrorCode,
							statusCode
						}), "GetOutgoingBlob");
					}
					if (statusCode.ErrorCode == SecurityStatusPalErrorCode.CompleteNeeded)
					{
						statusCode = NegotiateStreamPal.CompleteAuthToken(ref this._securityContext, new SecurityBuffer[] { securityBuffer });
						if (NetEventSource.IsEnabled)
						{
							NetEventSource.Info(this, FormattableStringFactory.Create("SSPIWrapper.CompleteAuthToken() returns statusCode:0x{0:x8} ({1})", new object[]
							{
								(int)statusCode.ErrorCode,
								statusCode
							}), "GetOutgoingBlob");
						}
						securityBuffer.token = null;
					}
				}
				else
				{
					statusCode = NegotiateStreamPal.AcceptSecurityContext(this._credentialsHandle, ref this._securityContext, this._requestedContextFlags, array, securityBuffer, ref this._contextFlags);
					if (NetEventSource.IsEnabled)
					{
						NetEventSource.Info(this, FormattableStringFactory.Create("SSPIWrapper.AcceptSecurityContext() returns statusCode:0x{0:x8} ({1})", new object[]
						{
							(int)statusCode.ErrorCode,
							statusCode
						}), "GetOutgoingBlob");
					}
				}
			}
			finally
			{
				if (flag && this._credentialsHandle != null)
				{
					this._credentialsHandle.Dispose();
				}
			}
			if (statusCode.ErrorCode < SecurityStatusPalErrorCode.OutOfMemory)
			{
				if (flag && this._credentialsHandle != null)
				{
					SSPIHandleCache.CacheCredential(this._credentialsHandle);
				}
				if (statusCode.ErrorCode == SecurityStatusPalErrorCode.OK)
				{
					this._isCompleted = true;
				}
				else if (NetEventSource.IsEnabled && NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, FormattableStringFactory.Create("need continue statusCode:0x{0:x8} ({1}) _securityContext:{2}", new object[]
					{
						(int)statusCode.ErrorCode,
						statusCode,
						this._securityContext
					}), "GetOutgoingBlob");
				}
				if (NetEventSource.IsEnabled && NetEventSource.IsEnabled)
				{
					NetEventSource.Exit(this, FormattableStringFactory.Create("IsCompleted: {0}", new object[] { this.IsCompleted }), "GetOutgoingBlob");
				}
				return securityBuffer.token;
			}
			this.CloseContext();
			this._isCompleted = true;
			if (throwOnError)
			{
				Exception ex = NegotiateStreamPal.CreateExceptionFromError(statusCode);
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Exit(this, ex, "GetOutgoingBlob");
				}
				throw ex;
			}
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Exit(this, FormattableStringFactory.Create("null statusCode:0x{0:x8} ({1})", new object[]
				{
					(int)statusCode.ErrorCode,
					statusCode
				}), "GetOutgoingBlob");
			}
			return null;
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x000689AC File Offset: 0x00066BAC
		private string GetClientSpecifiedSpn()
		{
			if (!this.IsValidContext || !this.IsCompleted)
			{
				NetEventSource.Fail(this, "Trying to get the client SPN before handshaking is done!", "GetClientSpecifiedSpn");
			}
			string text = NegotiateStreamPal.QueryContextClientSpecifiedSpn(this._securityContext);
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, FormattableStringFactory.Create("The client specified SPN is [{0}]", new object[] { text }), "GetClientSpecifiedSpn");
			}
			return text;
		}

		// Token: 0x04000EC8 RID: 3784
		private bool _isServer;

		// Token: 0x04000EC9 RID: 3785
		private SafeFreeCredentials _credentialsHandle;

		// Token: 0x04000ECA RID: 3786
		private SafeDeleteContext _securityContext;

		// Token: 0x04000ECB RID: 3787
		private string _spn;

		// Token: 0x04000ECC RID: 3788
		private int _tokenSize;

		// Token: 0x04000ECD RID: 3789
		private ContextFlagsPal _requestedContextFlags;

		// Token: 0x04000ECE RID: 3790
		private ContextFlagsPal _contextFlags;

		// Token: 0x04000ECF RID: 3791
		private bool _isCompleted;

		// Token: 0x04000ED0 RID: 3792
		private string _package;

		// Token: 0x04000ED1 RID: 3793
		private string _lastProtocolName;

		// Token: 0x04000ED2 RID: 3794
		private string _protocolName;

		// Token: 0x04000ED3 RID: 3795
		private string _clientSpecifiedSpn;

		// Token: 0x04000ED4 RID: 3796
		private ChannelBinding _channelBinding;
	}
}
