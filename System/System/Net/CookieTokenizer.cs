using System;

namespace System.Net
{
	// Token: 0x020004CF RID: 1231
	internal class CookieTokenizer
	{
		// Token: 0x06001FC3 RID: 8131 RVA: 0x0007EB40 File Offset: 0x0007CD40
		internal CookieTokenizer(string tokenStream)
		{
			this.m_length = tokenStream.Length;
			this.m_tokenStream = tokenStream;
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x0007EB5B File Offset: 0x0007CD5B
		// (set) Token: 0x06001FC5 RID: 8133 RVA: 0x0007EB63 File Offset: 0x0007CD63
		internal bool EndOfCookie
		{
			get
			{
				return this.m_eofCookie;
			}
			set
			{
				this.m_eofCookie = value;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x0007EB6C File Offset: 0x0007CD6C
		internal bool Eof
		{
			get
			{
				return this.m_index >= this.m_length;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x0007EB7F File Offset: 0x0007CD7F
		// (set) Token: 0x06001FC8 RID: 8136 RVA: 0x0007EB87 File Offset: 0x0007CD87
		internal string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x0007EB90 File Offset: 0x0007CD90
		// (set) Token: 0x06001FCA RID: 8138 RVA: 0x0007EB98 File Offset: 0x0007CD98
		internal bool Quoted
		{
			get
			{
				return this.m_quoted;
			}
			set
			{
				this.m_quoted = value;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x0007EBA1 File Offset: 0x0007CDA1
		// (set) Token: 0x06001FCC RID: 8140 RVA: 0x0007EBA9 File Offset: 0x0007CDA9
		internal CookieToken Token
		{
			get
			{
				return this.m_token;
			}
			set
			{
				this.m_token = value;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001FCD RID: 8141 RVA: 0x0007EBB2 File Offset: 0x0007CDB2
		// (set) Token: 0x06001FCE RID: 8142 RVA: 0x0007EBBA File Offset: 0x0007CDBA
		internal string Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x0007EBC4 File Offset: 0x0007CDC4
		internal string Extract()
		{
			string text = string.Empty;
			if (this.m_tokenLength != 0)
			{
				text = this.m_tokenStream.Substring(this.m_start, this.m_tokenLength);
				if (!this.Quoted)
				{
					text = text.Trim();
				}
			}
			return text;
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x0007EC08 File Offset: 0x0007CE08
		internal CookieToken FindNext(bool ignoreComma, bool ignoreEquals)
		{
			this.m_tokenLength = 0;
			this.m_start = this.m_index;
			while (this.m_index < this.m_length && char.IsWhiteSpace(this.m_tokenStream[this.m_index]))
			{
				this.m_index++;
				this.m_start++;
			}
			CookieToken cookieToken = CookieToken.End;
			int num = 1;
			if (!this.Eof)
			{
				if (this.m_tokenStream[this.m_index] == '"')
				{
					this.Quoted = true;
					this.m_index++;
					bool flag = false;
					while (this.m_index < this.m_length)
					{
						char c = this.m_tokenStream[this.m_index];
						if (!flag && c == '"')
						{
							break;
						}
						if (flag)
						{
							flag = false;
						}
						else if (c == '\\')
						{
							flag = true;
						}
						this.m_index++;
					}
					if (this.m_index < this.m_length)
					{
						this.m_index++;
					}
					this.m_tokenLength = this.m_index - this.m_start;
					num = 0;
					ignoreComma = false;
				}
				while (this.m_index < this.m_length && this.m_tokenStream[this.m_index] != ';' && (ignoreEquals || this.m_tokenStream[this.m_index] != '=') && (ignoreComma || this.m_tokenStream[this.m_index] != ','))
				{
					if (this.m_tokenStream[this.m_index] == ',')
					{
						this.m_start = this.m_index + 1;
						this.m_tokenLength = -1;
						ignoreComma = false;
					}
					this.m_index++;
					this.m_tokenLength += num;
				}
				if (!this.Eof)
				{
					char c2 = this.m_tokenStream[this.m_index];
					if (c2 != ';')
					{
						if (c2 != '=')
						{
							cookieToken = CookieToken.EndCookie;
						}
						else
						{
							cookieToken = CookieToken.Equals;
						}
					}
					else
					{
						cookieToken = CookieToken.EndToken;
					}
					this.m_index++;
				}
			}
			return cookieToken;
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x0007EE0C File Offset: 0x0007D00C
		internal CookieToken Next(bool first, bool parseResponseCookies)
		{
			this.Reset();
			CookieToken cookieToken = this.FindNext(false, false);
			if (cookieToken == CookieToken.EndCookie)
			{
				this.EndOfCookie = true;
			}
			if (cookieToken == CookieToken.End || cookieToken == CookieToken.EndCookie)
			{
				if ((this.Name = this.Extract()).Length != 0)
				{
					this.Token = this.TokenFromName(parseResponseCookies);
					return CookieToken.Attribute;
				}
				return cookieToken;
			}
			else
			{
				this.Name = this.Extract();
				if (first)
				{
					this.Token = CookieToken.CookieName;
				}
				else
				{
					this.Token = this.TokenFromName(parseResponseCookies);
				}
				if (cookieToken == CookieToken.Equals)
				{
					cookieToken = this.FindNext(!first && this.Token == CookieToken.Expires, true);
					if (cookieToken == CookieToken.EndCookie)
					{
						this.EndOfCookie = true;
					}
					this.Value = this.Extract();
					return CookieToken.NameValuePair;
				}
				return CookieToken.Attribute;
			}
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x0007EEBE File Offset: 0x0007D0BE
		internal void Reset()
		{
			this.m_eofCookie = false;
			this.m_name = string.Empty;
			this.m_quoted = false;
			this.m_start = this.m_index;
			this.m_token = CookieToken.Nothing;
			this.m_tokenLength = 0;
			this.m_value = string.Empty;
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x0007EF00 File Offset: 0x0007D100
		internal CookieToken TokenFromName(bool parseResponseCookies)
		{
			if (!parseResponseCookies)
			{
				for (int i = 0; i < CookieTokenizer.RecognizedServerAttributes.Length; i++)
				{
					if (CookieTokenizer.RecognizedServerAttributes[i].IsEqualTo(this.Name))
					{
						return CookieTokenizer.RecognizedServerAttributes[i].Token;
					}
				}
			}
			else
			{
				for (int j = 0; j < CookieTokenizer.RecognizedAttributes.Length; j++)
				{
					if (CookieTokenizer.RecognizedAttributes[j].IsEqualTo(this.Name))
					{
						return CookieTokenizer.RecognizedAttributes[j].Token;
					}
				}
			}
			return CookieToken.Unknown;
		}

		// Token: 0x04001466 RID: 5222
		private bool m_eofCookie;

		// Token: 0x04001467 RID: 5223
		private int m_index;

		// Token: 0x04001468 RID: 5224
		private int m_length;

		// Token: 0x04001469 RID: 5225
		private string m_name;

		// Token: 0x0400146A RID: 5226
		private bool m_quoted;

		// Token: 0x0400146B RID: 5227
		private int m_start;

		// Token: 0x0400146C RID: 5228
		private CookieToken m_token;

		// Token: 0x0400146D RID: 5229
		private int m_tokenLength;

		// Token: 0x0400146E RID: 5230
		private string m_tokenStream;

		// Token: 0x0400146F RID: 5231
		private string m_value;

		// Token: 0x04001470 RID: 5232
		private static CookieTokenizer.RecognizedAttribute[] RecognizedAttributes = new CookieTokenizer.RecognizedAttribute[]
		{
			new CookieTokenizer.RecognizedAttribute("Path", CookieToken.Path),
			new CookieTokenizer.RecognizedAttribute("Max-Age", CookieToken.MaxAge),
			new CookieTokenizer.RecognizedAttribute("Expires", CookieToken.Expires),
			new CookieTokenizer.RecognizedAttribute("Version", CookieToken.Version),
			new CookieTokenizer.RecognizedAttribute("Domain", CookieToken.Domain),
			new CookieTokenizer.RecognizedAttribute("Secure", CookieToken.Secure),
			new CookieTokenizer.RecognizedAttribute("Discard", CookieToken.Discard),
			new CookieTokenizer.RecognizedAttribute("Port", CookieToken.Port),
			new CookieTokenizer.RecognizedAttribute("Comment", CookieToken.Comment),
			new CookieTokenizer.RecognizedAttribute("CommentURL", CookieToken.CommentUrl),
			new CookieTokenizer.RecognizedAttribute("HttpOnly", CookieToken.HttpOnly)
		};

		// Token: 0x04001471 RID: 5233
		private static CookieTokenizer.RecognizedAttribute[] RecognizedServerAttributes = new CookieTokenizer.RecognizedAttribute[]
		{
			new CookieTokenizer.RecognizedAttribute("$Path", CookieToken.Path),
			new CookieTokenizer.RecognizedAttribute("$Version", CookieToken.Version),
			new CookieTokenizer.RecognizedAttribute("$Domain", CookieToken.Domain),
			new CookieTokenizer.RecognizedAttribute("$Port", CookieToken.Port),
			new CookieTokenizer.RecognizedAttribute("$HttpOnly", CookieToken.HttpOnly)
		};

		// Token: 0x020004D0 RID: 1232
		private struct RecognizedAttribute
		{
			// Token: 0x06001FD5 RID: 8149 RVA: 0x0007F0E0 File Offset: 0x0007D2E0
			internal RecognizedAttribute(string name, CookieToken token)
			{
				this.m_name = name;
				this.m_token = token;
			}

			// Token: 0x1700069F RID: 1695
			// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x0007F0F0 File Offset: 0x0007D2F0
			internal CookieToken Token
			{
				get
				{
					return this.m_token;
				}
			}

			// Token: 0x06001FD7 RID: 8151 RVA: 0x0007F0F8 File Offset: 0x0007D2F8
			internal bool IsEqualTo(string value)
			{
				return string.Compare(this.m_name, value, StringComparison.OrdinalIgnoreCase) == 0;
			}

			// Token: 0x04001472 RID: 5234
			private string m_name;

			// Token: 0x04001473 RID: 5235
			private CookieToken m_token;
		}
	}
}
