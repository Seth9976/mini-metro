using System;

namespace System.Xml
{
	/// <summary>Represents the content of an XML comment.</summary>
	// Token: 0x0200008D RID: 141
	public class XmlComment : XmlCharacterData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlComment" /> class.</summary>
		/// <param name="comment">The content of the comment element.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x06000827 RID: 2087 RVA: 0x000261A8 File Offset: 0x000243A8
		protected internal XmlComment(string comment, XmlDocument doc)
			: base(comment, doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For comment nodes, the value is #comment.</returns>
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00026440 File Offset: 0x00024640
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strCommentName;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For comment nodes, the value is #comment.</returns>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00026440 File Offset: 0x00024640
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strCommentName;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For comment nodes, the value is XmlNodeType.Comment.</returns>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x0002644D File Offset: 0x0002464D
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Comment;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <returns>The cloned node.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself. Because comment nodes do not have children, the cloned node always includes the text content, regardless of the parameter setting. </param>
		// Token: 0x0600082B RID: 2091 RVA: 0x00026450 File Offset: 0x00024650
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateComment(this.Data);
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x0600082C RID: 2092 RVA: 0x00026463 File Offset: 0x00024663
		public override void WriteTo(XmlWriter w)
		{
			w.WriteComment(this.Data);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. Because comment nodes do not have children, this method has no effect.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x0600082D RID: 2093 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteContentTo(XmlWriter w)
		{
		}
	}
}
