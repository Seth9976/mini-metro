using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200010A RID: 266
	internal class AttributeAccessor : Accessor
	{
		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0003DEF9 File Offset: 0x0003C0F9
		internal bool IsSpecialXmlNamespace
		{
			get
			{
				return this.isSpecial;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x0003DF01 File Offset: 0x0003C101
		// (set) Token: 0x06000DCF RID: 3535 RVA: 0x0003DF09 File Offset: 0x0003C109
		internal bool IsList
		{
			get
			{
				return this.isList;
			}
			set
			{
				this.isList = value;
			}
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0003DF14 File Offset: 0x0003C114
		internal void CheckSpecial()
		{
			if (this.Name.LastIndexOf(':') >= 0)
			{
				if (!this.Name.StartsWith("xml:", StringComparison.Ordinal))
				{
					throw new InvalidOperationException(Res.GetString("Invalid name character in '{0}'.", new object[] { this.Name }));
				}
				this.Name = this.Name.Substring("xml:".Length);
				base.Namespace = "http://www.w3.org/XML/1998/namespace";
				this.isSpecial = true;
			}
			else if (base.Namespace == "http://www.w3.org/XML/1998/namespace")
			{
				this.isSpecial = true;
			}
			else
			{
				this.isSpecial = false;
			}
			if (this.isSpecial)
			{
				base.Form = XmlSchemaForm.Qualified;
			}
		}

		// Token: 0x040005DB RID: 1499
		private bool isSpecial;

		// Token: 0x040005DC RID: 1500
		private bool isList;
	}
}
