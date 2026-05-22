using System;

namespace System.Net
{
	// Token: 0x020004F8 RID: 1272
	internal class DigestHeaderParser
	{
		// Token: 0x060020FA RID: 8442 RVA: 0x00083DD8 File Offset: 0x00081FD8
		public DigestHeaderParser(string header)
		{
			this.header = header.Trim();
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060020FB RID: 8443 RVA: 0x00083DFE File Offset: 0x00081FFE
		public string Realm
		{
			get
			{
				return this.values[0];
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060020FC RID: 8444 RVA: 0x00083E08 File Offset: 0x00082008
		public string Opaque
		{
			get
			{
				return this.values[1];
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060020FD RID: 8445 RVA: 0x00083E12 File Offset: 0x00082012
		public string Nonce
		{
			get
			{
				return this.values[2];
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x060020FE RID: 8446 RVA: 0x00083E1C File Offset: 0x0008201C
		public string Algorithm
		{
			get
			{
				return this.values[3];
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x060020FF RID: 8447 RVA: 0x00083E26 File Offset: 0x00082026
		public string QOP
		{
			get
			{
				return this.values[4];
			}
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x00083E30 File Offset: 0x00082030
		public bool Parse()
		{
			if (!this.header.ToLower().StartsWith("digest "))
			{
				return false;
			}
			this.pos = 6;
			this.length = this.header.Length;
			while (this.pos < this.length)
			{
				string text;
				string text2;
				if (!this.GetKeywordAndValue(out text, out text2))
				{
					return false;
				}
				this.SkipWhitespace();
				if (this.pos < this.length && this.header[this.pos] == ',')
				{
					this.pos++;
				}
				int num = Array.IndexOf<string>(DigestHeaderParser.keywords, text);
				if (num != -1)
				{
					if (this.values[num] != null)
					{
						return false;
					}
					this.values[num] = text2;
				}
			}
			return this.Realm != null && this.Nonce != null;
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x00083EFC File Offset: 0x000820FC
		private void SkipWhitespace()
		{
			char c = ' ';
			while (this.pos < this.length && (c == ' ' || c == '\t' || c == '\r' || c == '\n'))
			{
				string text = this.header;
				int num = this.pos;
				this.pos = num + 1;
				c = text[num];
			}
			this.pos--;
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x00083F5C File Offset: 0x0008215C
		private string GetKey()
		{
			this.SkipWhitespace();
			int num = this.pos;
			while (this.pos < this.length && this.header[this.pos] != '=')
			{
				this.pos++;
			}
			return this.header.Substring(num, this.pos - num).Trim().ToLower();
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x00083FC8 File Offset: 0x000821C8
		private bool GetKeywordAndValue(out string key, out string value)
		{
			key = null;
			value = null;
			key = this.GetKey();
			if (this.pos >= this.length)
			{
				return false;
			}
			this.SkipWhitespace();
			if (this.pos + 1 < this.length)
			{
				string text = this.header;
				int num = this.pos;
				this.pos = num + 1;
				if (text[num] == '=')
				{
					this.SkipWhitespace();
					if (this.pos + 1 >= this.length)
					{
						return false;
					}
					bool flag = false;
					if (this.header[this.pos] == '"')
					{
						this.pos++;
						flag = true;
					}
					int num2 = this.pos;
					if (flag)
					{
						this.pos = this.header.IndexOf('"', this.pos);
						if (this.pos == -1)
						{
							return false;
						}
					}
					else
					{
						do
						{
							char c = this.header[this.pos];
							if (c == ',' || c == ' ' || c == '\t' || c == '\r' || c == '\n')
							{
								break;
							}
							num = this.pos + 1;
							this.pos = num;
						}
						while (num < this.length);
						if (this.pos >= this.length && num2 == this.pos)
						{
							return false;
						}
					}
					value = this.header.Substring(num2, this.pos - num2);
					this.pos += (flag ? 2 : 1);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400150E RID: 5390
		private string header;

		// Token: 0x0400150F RID: 5391
		private int length;

		// Token: 0x04001510 RID: 5392
		private int pos;

		// Token: 0x04001511 RID: 5393
		private static string[] keywords = new string[] { "realm", "opaque", "nonce", "algorithm", "qop" };

		// Token: 0x04001512 RID: 5394
		private string[] values = new string[DigestHeaderParser.keywords.Length];
	}
}
