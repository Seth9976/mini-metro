using System;
using System.Configuration;
using System.Net.Cache;
using System.Xml;

namespace System.Net.Configuration
{
	/// <summary>Represents the default FTP cache policy for network resources. This class cannot be inherited.</summary>
	// Token: 0x02000597 RID: 1431
	public sealed class FtpCachePolicyElement : ConfigurationElement
	{
		// Token: 0x0600261A RID: 9754 RVA: 0x000981D1 File Offset: 0x000963D1
		static FtpCachePolicyElement()
		{
			FtpCachePolicyElement.properties.Add(FtpCachePolicyElement.policyLevelProp);
		}

		/// <summary>Gets or sets FTP caching behavior for the local machine.</summary>
		/// <returns>A <see cref="T:System.Net.Cache.RequestCacheLevel" /> value that specifies the cache behavior.</returns>
		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x0600261C RID: 9756 RVA: 0x0009820B File Offset: 0x0009640B
		// (set) Token: 0x0600261D RID: 9757 RVA: 0x0009821D File Offset: 0x0009641D
		[ConfigurationProperty("policyLevel", DefaultValue = "Default")]
		public RequestCacheLevel PolicyLevel
		{
			get
			{
				return (RequestCacheLevel)base[FtpCachePolicyElement.policyLevelProp];
			}
			set
			{
				base[FtpCachePolicyElement.policyLevelProp] = value;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x0600261E RID: 9758 RVA: 0x00098230 File Offset: 0x00096430
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FtpCachePolicyElement.properties;
			}
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x0000AA5B File Offset: 0x00008C5B
		[MonoTODO]
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x0000AA5B File Offset: 0x00008C5B
		[MonoTODO]
		protected override void Reset(ConfigurationElement parentElement)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040018A9 RID: 6313
		private static ConfigurationProperty policyLevelProp = new ConfigurationProperty("policyLevel", typeof(RequestCacheLevel), RequestCacheLevel.Default);

		// Token: 0x040018AA RID: 6314
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();
	}
}
