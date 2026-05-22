using System;

namespace Mono.Net
{
	// Token: 0x02000064 RID: 100
	internal class CFProxy
	{
		// Token: 0x06000100 RID: 256 RVA: 0x00004338 File Offset: 0x00002538
		static CFProxy()
		{
			IntPtr intPtr = CFObject.dlopen("/System/Library/Frameworks/CoreServices.framework/Frameworks/CFNetwork.framework/CFNetwork", 0);
			CFProxy.kCFProxyAutoConfigurationJavaScriptKey = CFObject.GetCFObjectHandle(intPtr, "kCFProxyAutoConfigurationJavaScriptKey");
			CFProxy.kCFProxyAutoConfigurationURLKey = CFObject.GetCFObjectHandle(intPtr, "kCFProxyAutoConfigurationURLKey");
			CFProxy.kCFProxyHostNameKey = CFObject.GetCFObjectHandle(intPtr, "kCFProxyHostNameKey");
			CFProxy.kCFProxyPasswordKey = CFObject.GetCFObjectHandle(intPtr, "kCFProxyPasswordKey");
			CFProxy.kCFProxyPortNumberKey = CFObject.GetCFObjectHandle(intPtr, "kCFProxyPortNumberKey");
			CFProxy.kCFProxyTypeKey = CFObject.GetCFObjectHandle(intPtr, "kCFProxyTypeKey");
			CFProxy.kCFProxyUsernameKey = CFObject.GetCFObjectHandle(intPtr, "kCFProxyUsernameKey");
			CFProxy.kCFProxyTypeAutoConfigurationURL = CFObject.GetCFObjectHandle(intPtr, "kCFProxyTypeAutoConfigurationURL");
			CFProxy.kCFProxyTypeAutoConfigurationJavaScript = CFObject.GetCFObjectHandle(intPtr, "kCFProxyTypeAutoConfigurationJavaScript");
			CFProxy.kCFProxyTypeFTP = CFObject.GetCFObjectHandle(intPtr, "kCFProxyTypeFTP");
			CFProxy.kCFProxyTypeHTTP = CFObject.GetCFObjectHandle(intPtr, "kCFProxyTypeHTTP");
			CFProxy.kCFProxyTypeHTTPS = CFObject.GetCFObjectHandle(intPtr, "kCFProxyTypeHTTPS");
			CFProxy.kCFProxyTypeSOCKS = CFObject.GetCFObjectHandle(intPtr, "kCFProxyTypeSOCKS");
			CFObject.dlclose(intPtr);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00004425 File Offset: 0x00002625
		internal CFProxy(CFDictionary settings)
		{
			this.settings = settings;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00004434 File Offset: 0x00002634
		private static CFProxyType CFProxyTypeToEnum(IntPtr type)
		{
			if (type == CFProxy.kCFProxyTypeAutoConfigurationJavaScript)
			{
				return CFProxyType.AutoConfigurationJavaScript;
			}
			if (type == CFProxy.kCFProxyTypeAutoConfigurationURL)
			{
				return CFProxyType.AutoConfigurationUrl;
			}
			if (type == CFProxy.kCFProxyTypeFTP)
			{
				return CFProxyType.FTP;
			}
			if (type == CFProxy.kCFProxyTypeHTTP)
			{
				return CFProxyType.HTTP;
			}
			if (type == CFProxy.kCFProxyTypeHTTPS)
			{
				return CFProxyType.HTTPS;
			}
			if (type == CFProxy.kCFProxyTypeSOCKS)
			{
				return CFProxyType.SOCKS;
			}
			if (CFString.Compare(type, CFProxy.kCFProxyTypeAutoConfigurationJavaScript, 0) == 0)
			{
				return CFProxyType.AutoConfigurationJavaScript;
			}
			if (CFString.Compare(type, CFProxy.kCFProxyTypeAutoConfigurationURL, 0) == 0)
			{
				return CFProxyType.AutoConfigurationUrl;
			}
			if (CFString.Compare(type, CFProxy.kCFProxyTypeFTP, 0) == 0)
			{
				return CFProxyType.FTP;
			}
			if (CFString.Compare(type, CFProxy.kCFProxyTypeHTTP, 0) == 0)
			{
				return CFProxyType.HTTP;
			}
			if (CFString.Compare(type, CFProxy.kCFProxyTypeHTTPS, 0) == 0)
			{
				return CFProxyType.HTTPS;
			}
			if (CFString.Compare(type, CFProxy.kCFProxyTypeSOCKS, 0) == 0)
			{
				return CFProxyType.SOCKS;
			}
			return CFProxyType.None;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000103 RID: 259 RVA: 0x000044FC File Offset: 0x000026FC
		public IntPtr AutoConfigurationJavaScript
		{
			get
			{
				if (CFProxy.kCFProxyAutoConfigurationJavaScriptKey == IntPtr.Zero)
				{
					return IntPtr.Zero;
				}
				return this.settings[CFProxy.kCFProxyAutoConfigurationJavaScriptKey];
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00004525 File Offset: 0x00002725
		public IntPtr AutoConfigurationUrl
		{
			get
			{
				if (CFProxy.kCFProxyAutoConfigurationURLKey == IntPtr.Zero)
				{
					return IntPtr.Zero;
				}
				return this.settings[CFProxy.kCFProxyAutoConfigurationURLKey];
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000454E File Offset: 0x0000274E
		public string HostName
		{
			get
			{
				if (CFProxy.kCFProxyHostNameKey == IntPtr.Zero)
				{
					return null;
				}
				return CFString.AsString(this.settings[CFProxy.kCFProxyHostNameKey]);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00004578 File Offset: 0x00002778
		public string Password
		{
			get
			{
				if (CFProxy.kCFProxyPasswordKey == IntPtr.Zero)
				{
					return null;
				}
				return CFString.AsString(this.settings[CFProxy.kCFProxyPasswordKey]);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000045A2 File Offset: 0x000027A2
		public int Port
		{
			get
			{
				if (CFProxy.kCFProxyPortNumberKey == IntPtr.Zero)
				{
					return 0;
				}
				return CFNumber.AsInt32(this.settings[CFProxy.kCFProxyPortNumberKey]);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000045CC File Offset: 0x000027CC
		public CFProxyType ProxyType
		{
			get
			{
				if (CFProxy.kCFProxyTypeKey == IntPtr.Zero)
				{
					return CFProxyType.None;
				}
				return CFProxy.CFProxyTypeToEnum(this.settings[CFProxy.kCFProxyTypeKey]);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000045F6 File Offset: 0x000027F6
		public string Username
		{
			get
			{
				if (CFProxy.kCFProxyUsernameKey == IntPtr.Zero)
				{
					return null;
				}
				return CFString.AsString(this.settings[CFProxy.kCFProxyUsernameKey]);
			}
		}

		// Token: 0x0400012F RID: 303
		private static IntPtr kCFProxyAutoConfigurationJavaScriptKey;

		// Token: 0x04000130 RID: 304
		private static IntPtr kCFProxyAutoConfigurationURLKey;

		// Token: 0x04000131 RID: 305
		private static IntPtr kCFProxyHostNameKey;

		// Token: 0x04000132 RID: 306
		private static IntPtr kCFProxyPasswordKey;

		// Token: 0x04000133 RID: 307
		private static IntPtr kCFProxyPortNumberKey;

		// Token: 0x04000134 RID: 308
		private static IntPtr kCFProxyTypeKey;

		// Token: 0x04000135 RID: 309
		private static IntPtr kCFProxyUsernameKey;

		// Token: 0x04000136 RID: 310
		private static IntPtr kCFProxyTypeAutoConfigurationURL;

		// Token: 0x04000137 RID: 311
		private static IntPtr kCFProxyTypeAutoConfigurationJavaScript;

		// Token: 0x04000138 RID: 312
		private static IntPtr kCFProxyTypeFTP;

		// Token: 0x04000139 RID: 313
		private static IntPtr kCFProxyTypeHTTP;

		// Token: 0x0400013A RID: 314
		private static IntPtr kCFProxyTypeHTTPS;

		// Token: 0x0400013B RID: 315
		private static IntPtr kCFProxyTypeSOCKS;

		// Token: 0x0400013C RID: 316
		private CFDictionary settings;
	}
}
