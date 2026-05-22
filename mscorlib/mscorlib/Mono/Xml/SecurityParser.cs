using System;
using System.Collections;
using System.IO;
using System.Security;

namespace Mono.Xml
{
	// Token: 0x02000047 RID: 71
	internal class SecurityParser : SmallXmlParser, SmallXmlParser.IContentHandler
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00002BB9 File Offset: 0x00000DB9
		public SecurityParser()
		{
			this.stack = new Stack();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002BCC File Offset: 0x00000DCC
		public void LoadXml(string xml)
		{
			this.root = null;
			this.stack.Clear();
			base.Parse(new StringReader(xml), this);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002BED File Offset: 0x00000DED
		public SecurityElement ToXml()
		{
			return this.root;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void OnStartParsing(SmallXmlParser parser)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void OnProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void OnIgnorableWhitespace(string s)
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002BF8 File Offset: 0x00000DF8
		public void OnStartElement(string name, SmallXmlParser.IAttrList attrs)
		{
			SecurityElement securityElement = new SecurityElement(name);
			if (this.root == null)
			{
				this.root = securityElement;
				this.current = securityElement;
			}
			else
			{
				((SecurityElement)this.stack.Peek()).AddChild(securityElement);
			}
			this.stack.Push(securityElement);
			this.current = securityElement;
			int length = attrs.Length;
			for (int i = 0; i < length; i++)
			{
				this.current.AddAttribute(attrs.GetName(i), SecurityElement.Escape(attrs.GetValue(i)));
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002C7E File Offset: 0x00000E7E
		public void OnEndElement(string name)
		{
			this.current = (SecurityElement)this.stack.Pop();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002C96 File Offset: 0x00000E96
		public void OnChars(string ch)
		{
			this.current.Text = SecurityElement.Escape(ch);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void OnEndParsing(SmallXmlParser parser)
		{
		}

		// Token: 0x04000128 RID: 296
		private SecurityElement root;

		// Token: 0x04000129 RID: 297
		private SecurityElement current;

		// Token: 0x0400012A RID: 298
		private Stack stack;
	}
}
