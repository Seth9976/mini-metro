using System;

namespace System.Xml.XPath
{
	/// <summary>Defines the XPath node types that can be returned from the <see cref="T:System.Xml.XPath.XPathNavigator" /> class.</summary>
	// Token: 0x020000E9 RID: 233
	public enum XPathNodeType
	{
		/// <summary>The root node of the XML document or node tree.</summary>
		// Token: 0x04000546 RID: 1350
		Root,
		/// <summary>An element, such as &lt;element&gt;.</summary>
		// Token: 0x04000547 RID: 1351
		Element,
		/// <summary>An attribute, such as id='123'.</summary>
		// Token: 0x04000548 RID: 1352
		Attribute,
		/// <summary>A namespace, such as xmlns="namespace".</summary>
		// Token: 0x04000549 RID: 1353
		Namespace,
		/// <summary>The text content of a node. Equivalent to the Document Object Model (DOM) Text and CDATA node types. Contains at least one character.</summary>
		// Token: 0x0400054A RID: 1354
		Text,
		/// <summary>A node with white space characters and xml:space set to preserve.</summary>
		// Token: 0x0400054B RID: 1355
		SignificantWhitespace,
		/// <summary>A node with only white space characters and no significant white space. White space characters are #x20, #x9, #xD, or #xA.</summary>
		// Token: 0x0400054C RID: 1356
		Whitespace,
		/// <summary>A processing instruction, such as &lt;?pi test?&gt;. This does not include XML declarations, which are not visible to the <see cref="T:System.Xml.XPath.XPathNavigator" /> class. </summary>
		// Token: 0x0400054D RID: 1357
		ProcessingInstruction,
		/// <summary>A comment, such as &lt;!-- my comment --&gt;</summary>
		// Token: 0x0400054E RID: 1358
		Comment,
		/// <summary>Any of the <see cref="T:System.Xml.XPath.XPathNodeType" /> node types.</summary>
		// Token: 0x0400054F RID: 1359
		All
	}
}
