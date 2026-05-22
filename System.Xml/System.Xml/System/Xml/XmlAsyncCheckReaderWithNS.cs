using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x02000039 RID: 57
	internal class XmlAsyncCheckReaderWithNS : XmlAsyncCheckReader, IXmlNamespaceResolver
	{
		// Token: 0x060001BE RID: 446 RVA: 0x00006591 File Offset: 0x00004791
		public XmlAsyncCheckReaderWithNS(XmlReader reader)
			: base(reader)
		{
			this.readerAsIXmlNamespaceResolver = (IXmlNamespaceResolver)reader;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000065A6 File Offset: 0x000047A6
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.readerAsIXmlNamespaceResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000065B4 File Offset: 0x000047B4
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.readerAsIXmlNamespaceResolver.LookupNamespace(prefix);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000065C2 File Offset: 0x000047C2
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.readerAsIXmlNamespaceResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x040000A9 RID: 169
		private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver;
	}
}
