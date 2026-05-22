using System;
using System.Configuration;
using System.Net.Sockets;
using Unity;

namespace System.Net.Configuration
{
	/// <summary>Represents information used to configure <see cref="T:System.Net.Sockets.Socket" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020005AB RID: 1451
	public sealed class SocketElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.SocketElement" /> class. </summary>
		// Token: 0x060026B5 RID: 9909 RVA: 0x00099398 File Offset: 0x00097598
		public SocketElement()
		{
			SocketElement.alwaysUseCompletionPortsForAcceptProp = new ConfigurationProperty("alwaysUseCompletionPortsForAccept", typeof(bool), false);
			SocketElement.alwaysUseCompletionPortsForConnectProp = new ConfigurationProperty("alwaysUseCompletionPortsForConnect", typeof(bool), false);
			SocketElement.properties = new ConfigurationPropertyCollection();
			SocketElement.properties.Add(SocketElement.alwaysUseCompletionPortsForAcceptProp);
			SocketElement.properties.Add(SocketElement.alwaysUseCompletionPortsForConnectProp);
		}

		/// <summary>Gets or sets a Boolean value that specifies whether completion ports are used when accepting connections.</summary>
		/// <returns>true to use completion ports; otherwise, false.</returns>
		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x060026B6 RID: 9910 RVA: 0x00099411 File Offset: 0x00097611
		// (set) Token: 0x060026B7 RID: 9911 RVA: 0x00099423 File Offset: 0x00097623
		[ConfigurationProperty("alwaysUseCompletionPortsForAccept", DefaultValue = "False")]
		public bool AlwaysUseCompletionPortsForAccept
		{
			get
			{
				return (bool)base[SocketElement.alwaysUseCompletionPortsForAcceptProp];
			}
			set
			{
				base[SocketElement.alwaysUseCompletionPortsForAcceptProp] = value;
			}
		}

		/// <summary>Gets or sets a Boolean value that specifies whether completion ports are used when making connections.</summary>
		/// <returns>true to use completion ports; otherwise, false.</returns>
		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x060026B8 RID: 9912 RVA: 0x00099436 File Offset: 0x00097636
		// (set) Token: 0x060026B9 RID: 9913 RVA: 0x00099448 File Offset: 0x00097648
		[ConfigurationProperty("alwaysUseCompletionPortsForConnect", DefaultValue = "False")]
		public bool AlwaysUseCompletionPortsForConnect
		{
			get
			{
				return (bool)base[SocketElement.alwaysUseCompletionPortsForConnectProp];
			}
			set
			{
				base[SocketElement.alwaysUseCompletionPortsForConnectProp] = value;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x0009945B File Offset: 0x0009765B
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SocketElement.properties;
			}
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x0000306C File Offset: 0x0000126C
		[MonoTODO]
		protected override void PostDeserialize()
		{
		}

		/// <summary>Gets or sets a value that specifies the default <see cref="T:System.Net.Sockets.IPProtectionLevel" /> to use for a socket.</summary>
		/// <returns>The value of the <see cref="T:System.Net.Sockets.IPProtectionLevel" /> for the current instance.</returns>
		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x060026BC RID: 9916 RVA: 0x00099464 File Offset: 0x00097664
		// (set) Token: 0x060026BD RID: 9917 RVA: 0x00021D6C File Offset: 0x0001FF6C
		public IPProtectionLevel IPProtectionLevel
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return (IPProtectionLevel)0;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x040018E4 RID: 6372
		private static ConfigurationPropertyCollection properties;

		// Token: 0x040018E5 RID: 6373
		private static ConfigurationProperty alwaysUseCompletionPortsForAcceptProp;

		// Token: 0x040018E6 RID: 6374
		private static ConfigurationProperty alwaysUseCompletionPortsForConnectProp;
	}
}
