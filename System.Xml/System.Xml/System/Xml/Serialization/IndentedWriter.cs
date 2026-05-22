using System;
using System.IO;

namespace System.Xml.Serialization
{
	// Token: 0x02000199 RID: 409
	internal class IndentedWriter
	{
		// Token: 0x06001621 RID: 5665 RVA: 0x00080DFE File Offset: 0x0007EFFE
		internal IndentedWriter(TextWriter writer, bool compact)
		{
			this.writer = writer;
			this.compact = compact;
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x00080E14 File Offset: 0x0007F014
		// (set) Token: 0x06001623 RID: 5667 RVA: 0x00080E1C File Offset: 0x0007F01C
		internal int Indent
		{
			get
			{
				return this.indentLevel;
			}
			set
			{
				this.indentLevel = value;
			}
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x00080E25 File Offset: 0x0007F025
		internal void Write(string s)
		{
			if (this.needIndent)
			{
				this.WriteIndent();
			}
			this.writer.Write(s);
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x00080E41 File Offset: 0x0007F041
		internal void Write(char c)
		{
			if (this.needIndent)
			{
				this.WriteIndent();
			}
			this.writer.Write(c);
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00080E5D File Offset: 0x0007F05D
		internal void WriteLine(string s)
		{
			if (this.needIndent)
			{
				this.WriteIndent();
			}
			this.writer.WriteLine(s);
			this.needIndent = true;
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x00080E80 File Offset: 0x0007F080
		internal void WriteLine()
		{
			this.writer.WriteLine();
			this.needIndent = true;
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x00080E94 File Offset: 0x0007F094
		internal void WriteIndent()
		{
			this.needIndent = false;
			if (!this.compact)
			{
				for (int i = 0; i < this.indentLevel; i++)
				{
					this.writer.Write("    ");
				}
			}
		}

		// Token: 0x0400085B RID: 2139
		private TextWriter writer;

		// Token: 0x0400085C RID: 2140
		private bool needIndent;

		// Token: 0x0400085D RID: 2141
		private int indentLevel;

		// Token: 0x0400085E RID: 2142
		private bool compact;
	}
}
