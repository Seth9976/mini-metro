using System;

namespace System.Xml
{
	/// <summary>Specifies the type of node.</summary>
	// Token: 0x020000DA RID: 218
	public enum XmlNodeType
	{
		/// <summary>This is returned by the <see cref="T:System.Xml.XmlReader" /> if a Read method has not been called.</summary>
		// Token: 0x0400050C RID: 1292
		None,
		/// <summary>An element (for example, &lt;item&gt; ).</summary>
		// Token: 0x0400050D RID: 1293
		Element,
		/// <summary>An attribute (for example, id='123' ).</summary>
		// Token: 0x0400050E RID: 1294
		Attribute,
		/// <summary>The text content of a node.</summary>
		// Token: 0x0400050F RID: 1295
		Text,
		/// <summary>A CDATA section (for example, &lt;![CDATA[my escaped text]]&gt; ).</summary>
		// Token: 0x04000510 RID: 1296
		CDATA,
		/// <summary>A reference to an entity (for example, &amp;num; ).</summary>
		// Token: 0x04000511 RID: 1297
		EntityReference,
		/// <summary>An entity declaration (for example, &lt;!ENTITY...&gt; ).</summary>
		// Token: 0x04000512 RID: 1298
		Entity,
		/// <summary>A processing instruction (for example, &lt;?pi test?&gt; ).</summary>
		// Token: 0x04000513 RID: 1299
		ProcessingInstruction,
		/// <summary>A comment (for example, &lt;!-- my comment --&gt; ).</summary>
		// Token: 0x04000514 RID: 1300
		Comment,
		/// <summary>A document object that, as the root of the document tree, provides access to the entire XML document.</summary>
		// Token: 0x04000515 RID: 1301
		Document,
		/// <summary>The document type declaration, indicated by the following tag (for example, &lt;!DOCTYPE...&gt; ).</summary>
		// Token: 0x04000516 RID: 1302
		DocumentType,
		/// <summary>A document fragment.</summary>
		// Token: 0x04000517 RID: 1303
		DocumentFragment,
		/// <summary>A notation in the document type declaration (for example, &lt;!NOTATION...&gt; ).</summary>
		// Token: 0x04000518 RID: 1304
		Notation,
		/// <summary>White space between markup.</summary>
		// Token: 0x04000519 RID: 1305
		Whitespace,
		/// <summary>White space between markup in a mixed content model or white space within the xml:space="preserve" scope.</summary>
		// Token: 0x0400051A RID: 1306
		SignificantWhitespace,
		/// <summary>An end element tag (for example, &lt;/item&gt; ).</summary>
		// Token: 0x0400051B RID: 1307
		EndElement,
		/// <summary>Returned when XmlReader gets to the end of the entity replacement as a result of a call to <see cref="M:System.Xml.XmlReader.ResolveEntity" />.</summary>
		// Token: 0x0400051C RID: 1308
		EndEntity,
		/// <summary>The XML declaration (for example, &lt;?xml version='1.0'?&gt; ).</summary>
		// Token: 0x0400051D RID: 1309
		XmlDeclaration
	}
}
