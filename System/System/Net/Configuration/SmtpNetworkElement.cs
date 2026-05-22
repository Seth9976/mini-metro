using System;
using System.Configuration;
using Unity;

namespace System.Net.Configuration
{
	/// <summary>Represents the network element in the SMTP configuration file. This class cannot be inherited.</summary>
	// Token: 0x020005A8 RID: 1448
	public sealed class SmtpNetworkElement : ConfigurationElement
	{
		/// <summary>Determines whether or not default user credentials are used to access an SMTP server. The default value is false.</summary>
		/// <returns>true indicates that default user credentials will be used to access the SMTP server; otherwise, false.</returns>
		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06002693 RID: 9875 RVA: 0x000991BE File Offset: 0x000973BE
		// (set) Token: 0x06002694 RID: 9876 RVA: 0x000991D0 File Offset: 0x000973D0
		[ConfigurationProperty("defaultCredentials", DefaultValue = "False")]
		public bool DefaultCredentials
		{
			get
			{
				return (bool)base["defaultCredentials"];
			}
			set
			{
				base["defaultCredentials"] = value;
			}
		}

		/// <summary>Gets or sets the name of the SMTP server.</summary>
		/// <returns>A string that represents the name of the SMTP server to connect to.</returns>
		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06002695 RID: 9877 RVA: 0x000991E3 File Offset: 0x000973E3
		// (set) Token: 0x06002696 RID: 9878 RVA: 0x000991F5 File Offset: 0x000973F5
		[ConfigurationProperty("host")]
		public string Host
		{
			get
			{
				return (string)base["host"];
			}
			set
			{
				base["host"] = value;
			}
		}

		/// <summary>Gets or sets the user password to use to connect to an SMTP mail server.</summary>
		/// <returns>A string that represents the password to use to connect to an SMTP mail server.</returns>
		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06002697 RID: 9879 RVA: 0x00099203 File Offset: 0x00097403
		// (set) Token: 0x06002698 RID: 9880 RVA: 0x00099215 File Offset: 0x00097415
		[ConfigurationProperty("password")]
		public string Password
		{
			get
			{
				return (string)base["password"];
			}
			set
			{
				base["password"] = value;
			}
		}

		/// <summary>Gets or sets the port that SMTP clients use to connect to an SMTP mail server. The default value is 25.</summary>
		/// <returns>A string that represents the port to connect to an SMTP mail server.</returns>
		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06002699 RID: 9881 RVA: 0x00099223 File Offset: 0x00097423
		// (set) Token: 0x0600269A RID: 9882 RVA: 0x00099235 File Offset: 0x00097435
		[ConfigurationProperty("port", DefaultValue = "25")]
		public int Port
		{
			get
			{
				return (int)base["port"];
			}
			set
			{
				base["port"] = value;
			}
		}

		/// <summary>Gets or sets the user name to connect to an SMTP mail server.</summary>
		/// <returns>A string that represents the user name to connect to an SMTP mail server.</returns>
		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x0600269B RID: 9883 RVA: 0x00099248 File Offset: 0x00097448
		// (set) Token: 0x0600269C RID: 9884 RVA: 0x0009925A File Offset: 0x0009745A
		[ConfigurationProperty("userName", DefaultValue = null)]
		public string UserName
		{
			get
			{
				return (string)base["userName"];
			}
			set
			{
				base["userName"] = value;
			}
		}

		/// <summary>Gets or sets the Service Provider Name (SPN) to use for authentication when using extended protection to connect to an SMTP mail server.</summary>
		/// <returns>A string that represents the SPN to use for authentication when using extended protection to connect to an SMTP mail server.</returns>
		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x0600269D RID: 9885 RVA: 0x00099268 File Offset: 0x00097468
		// (set) Token: 0x0600269E RID: 9886 RVA: 0x0009927A File Offset: 0x0009747A
		[ConfigurationProperty("targetName", DefaultValue = null)]
		public string TargetName
		{
			get
			{
				return (string)base["targetName"];
			}
			set
			{
				base["targetName"] = value;
			}
		}

		/// <summary>Gets or sets whether SSL is used to access an SMTP mail server. The default value is false.</summary>
		/// <returns>true indicates that SSL will be used to access the SMTP mail server; otherwise, false.</returns>
		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x0600269F RID: 9887 RVA: 0x00099288 File Offset: 0x00097488
		// (set) Token: 0x060026A0 RID: 9888 RVA: 0x0009929A File Offset: 0x0009749A
		[ConfigurationProperty("enableSsl", DefaultValue = false)]
		public bool EnableSsl
		{
			get
			{
				return (bool)base["enableSsl"];
			}
			set
			{
				base["enableSsl"] = value;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x060026A1 RID: 9889 RVA: 0x00020BA7 File Offset: 0x0001EDA7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return base.Properties;
			}
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x0000306C File Offset: 0x0000126C
		protected override void PostDeserialize()
		{
		}

		/// <summary>Gets or sets the client domain name used in the initial SMTP protocol request to connect to an SMTP mail server.</summary>
		/// <returns>A string that represents the client domain name used in the initial SMTP protocol request to connect to an SMTP mail server.</returns>
		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x060026A4 RID: 9892 RVA: 0x00021CAC File Offset: 0x0001FEAC
		// (set) Token: 0x060026A5 RID: 9893 RVA: 0x00021D6C File Offset: 0x0001FF6C
		public string ClientDomain
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}
	}
}
