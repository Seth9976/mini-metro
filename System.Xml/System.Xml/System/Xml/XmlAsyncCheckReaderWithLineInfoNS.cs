using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x0200003B RID: 59
	internal class XmlAsyncCheckReaderWithLineInfoNS : XmlAsyncCheckReaderWithLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x0000660C File Offset: 0x0000480C
		public XmlAsyncCheckReaderWithLineInfoNS(XmlReader reader)
			: base(reader)
		{
			this.readerAsIXmlNamespaceResolver = (IXmlNamespaceResolver)reader;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00006621 File Offset: 0x00004821
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.readerAsIXmlNamespaceResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000662F File Offset: 0x0000482F
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.readerAsIXmlNamespaceResolver.LookupNamespace(prefix);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000663D File Offset: 0x0000483D
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.readerAsIXmlNamespaceResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x040000AB RID: 171
		private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver;
	}
}
