using System;

namespace Mono.Net
{
	// Token: 0x02000065 RID: 101
	internal class CFProxySettings
	{
		// Token: 0x0600010A RID: 266 RVA: 0x00004620 File Offset: 0x00002820
		static CFProxySettings()
		{
			IntPtr intPtr = CFObject.dlopen("/System/Library/Frameworks/CoreServices.framework/Frameworks/CFNetwork.framework/CFNetwork", 0);
			CFProxySettings.kCFNetworkProxiesHTTPEnable = CFObject.GetCFObjectHandle(intPtr, "kCFNetworkProxiesHTTPEnable");
			CFProxySettings.kCFNetworkProxiesHTTPPort = CFObject.GetCFObjectHandle(intPtr, "kCFNetworkProxiesHTTPPort");
			CFProxySettings.kCFNetworkProxiesHTTPProxy = CFObject.GetCFObjectHandle(intPtr, "kCFNetworkProxiesHTTPProxy");
			CFProxySettings.kCFNetworkProxiesProxyAutoConfigEnable = CFObject.GetCFObjectHandle(intPtr, "kCFNetworkProxiesProxyAutoConfigEnable");
			CFProxySettings.kCFNetworkProxiesProxyAutoConfigJavaScript = CFObject.GetCFObjectHandle(intPtr, "kCFNetworkProxiesProxyAutoConfigJavaScript");
			CFProxySettings.kCFNetworkProxiesProxyAutoConfigURLString = CFObject.GetCFObjectHandle(intPtr, "kCFNetworkProxiesProxyAutoConfigURLString");
			CFObject.dlclose(intPtr);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000469D File Offset: 0x0000289D
		public CFProxySettings(CFDictionary settings)
		{
			this.settings = settings;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000046AC File Offset: 0x000028AC
		public CFDictionary Dictionary
		{
			get
			{
				return this.settings;
			}
		}

		// Token: 0x0400013D RID: 317
		private static IntPtr kCFNetworkProxiesHTTPEnable;

		// Token: 0x0400013E RID: 318
		private static IntPtr kCFNetworkProxiesHTTPPort;

		// Token: 0x0400013F RID: 319
		private static IntPtr kCFNetworkProxiesHTTPProxy;

		// Token: 0x04000140 RID: 320
		private static IntPtr kCFNetworkProxiesProxyAutoConfigEnable;

		// Token: 0x04000141 RID: 321
		private static IntPtr kCFNetworkProxiesProxyAutoConfigJavaScript;

		// Token: 0x04000142 RID: 322
		private static IntPtr kCFNetworkProxiesProxyAutoConfigURLString;

		// Token: 0x04000143 RID: 323
		private CFDictionary settings;
	}
}
