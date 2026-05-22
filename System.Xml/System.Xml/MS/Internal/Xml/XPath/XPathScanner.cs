using System;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002E0 RID: 736
	internal sealed class XPathScanner
	{
		// Token: 0x060021ED RID: 8685 RVA: 0x000BB454 File Offset: 0x000B9654
		public XPathScanner(string xpathExpr)
		{
			if (xpathExpr == null)
			{
				throw XPathException.Create("'{0}' is an invalid expression.", string.Empty);
			}
			this._xpathExpr = xpathExpr;
			this.NextChar();
			this.NextLex();
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x000BB4A9 File Offset: 0x000B96A9
		public string SourceText
		{
			get
			{
				return this._xpathExpr;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x060021EF RID: 8687 RVA: 0x000BB4B1 File Offset: 0x000B96B1
		private char CurrentChar
		{
			get
			{
				return this._currentChar;
			}
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x000BB4BC File Offset: 0x000B96BC
		private bool NextChar()
		{
			if (this._xpathExprIndex < this._xpathExpr.Length)
			{
				string xpathExpr = this._xpathExpr;
				int xpathExprIndex = this._xpathExprIndex;
				this._xpathExprIndex = xpathExprIndex + 1;
				this._currentChar = xpathExpr[xpathExprIndex];
				return true;
			}
			this._currentChar = '\0';
			return false;
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x060021F1 RID: 8689 RVA: 0x000BB508 File Offset: 0x000B9708
		public XPathScanner.LexKind Kind
		{
			get
			{
				return this._kind;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x000BB510 File Offset: 0x000B9710
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x060021F3 RID: 8691 RVA: 0x000BB518 File Offset: 0x000B9718
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x060021F4 RID: 8692 RVA: 0x000BB520 File Offset: 0x000B9720
		public string StringValue
		{
			get
			{
				return this._stringValue;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x060021F5 RID: 8693 RVA: 0x000BB528 File Offset: 0x000B9728
		public double NumberValue
		{
			get
			{
				return this._numberValue;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x060021F6 RID: 8694 RVA: 0x000BB530 File Offset: 0x000B9730
		public bool CanBeFunction
		{
			get
			{
				return this._canBeFunction;
			}
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x000BB538 File Offset: 0x000B9738
		private void SkipSpace()
		{
			while (this._xmlCharType.IsWhiteSpace(this.CurrentChar) && this.NextChar())
			{
			}
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x000BB558 File Offset: 0x000B9758
		public bool NextLex()
		{
			this.SkipSpace();
			char currentChar = this.CurrentChar;
			if (currentChar <= '@')
			{
				if (currentChar == '\0')
				{
					this._kind = XPathScanner.LexKind.Eof;
					return false;
				}
				switch (currentChar)
				{
				case '!':
					this._kind = XPathScanner.LexKind.Bang;
					this.NextChar();
					if (this.CurrentChar == '=')
					{
						this._kind = XPathScanner.LexKind.Ne;
						this.NextChar();
						return true;
					}
					return true;
				case '"':
				case '\'':
					this._kind = XPathScanner.LexKind.String;
					this._stringValue = this.ScanString();
					return true;
				case '#':
				case '$':
				case '(':
				case ')':
				case '*':
				case '+':
				case ',':
				case '-':
				case '=':
				case '@':
					break;
				case '%':
				case '&':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
				case ':':
				case ';':
				case '?':
					goto IL_021D;
				case '.':
					this._kind = XPathScanner.LexKind.Dot;
					this.NextChar();
					if (this.CurrentChar == '.')
					{
						this._kind = XPathScanner.LexKind.DotDot;
						this.NextChar();
						return true;
					}
					if (XmlCharType.IsDigit(this.CurrentChar))
					{
						this._kind = XPathScanner.LexKind.Number;
						this._numberValue = this.ScanFraction();
						return true;
					}
					return true;
				case '/':
					this._kind = XPathScanner.LexKind.Slash;
					this.NextChar();
					if (this.CurrentChar == '/')
					{
						this._kind = XPathScanner.LexKind.SlashSlash;
						this.NextChar();
						return true;
					}
					return true;
				case '<':
					this._kind = XPathScanner.LexKind.Lt;
					this.NextChar();
					if (this.CurrentChar == '=')
					{
						this._kind = XPathScanner.LexKind.Le;
						this.NextChar();
						return true;
					}
					return true;
				case '>':
					this._kind = XPathScanner.LexKind.Gt;
					this.NextChar();
					if (this.CurrentChar == '=')
					{
						this._kind = XPathScanner.LexKind.Ge;
						this.NextChar();
						return true;
					}
					return true;
				default:
					goto IL_021D;
				}
			}
			else if (currentChar != '[' && currentChar != ']' && currentChar != '|')
			{
				goto IL_021D;
			}
			this._kind = (XPathScanner.LexKind)Convert.ToInt32(this.CurrentChar, CultureInfo.InvariantCulture);
			this.NextChar();
			return true;
			IL_021D:
			if (XmlCharType.IsDigit(this.CurrentChar))
			{
				this._kind = XPathScanner.LexKind.Number;
				this._numberValue = this.ScanNumber();
			}
			else
			{
				if (!this._xmlCharType.IsStartNCNameSingleChar(this.CurrentChar))
				{
					throw XPathException.Create("'{0}' has an invalid token.", this.SourceText);
				}
				this._kind = XPathScanner.LexKind.Name;
				this._name = this.ScanName();
				this._prefix = string.Empty;
				if (this.CurrentChar == ':')
				{
					this.NextChar();
					if (this.CurrentChar == ':')
					{
						this.NextChar();
						this._kind = XPathScanner.LexKind.Axe;
					}
					else
					{
						this._prefix = this._name;
						if (this.CurrentChar == '*')
						{
							this.NextChar();
							this._name = "*";
						}
						else
						{
							if (!this._xmlCharType.IsStartNCNameSingleChar(this.CurrentChar))
							{
								throw XPathException.Create("'{0}' has an invalid qualified name.", this.SourceText);
							}
							this._name = this.ScanName();
						}
					}
				}
				else
				{
					this.SkipSpace();
					if (this.CurrentChar == ':')
					{
						this.NextChar();
						if (this.CurrentChar != ':')
						{
							throw XPathException.Create("'{0}' has an invalid qualified name.", this.SourceText);
						}
						this.NextChar();
						this._kind = XPathScanner.LexKind.Axe;
					}
				}
				this.SkipSpace();
				this._canBeFunction = this.CurrentChar == '(';
			}
			return true;
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x000BB8D8 File Offset: 0x000B9AD8
		private double ScanNumber()
		{
			int num = this._xpathExprIndex - 1;
			int num2 = 0;
			while (XmlCharType.IsDigit(this.CurrentChar))
			{
				this.NextChar();
				num2++;
			}
			if (this.CurrentChar == '.')
			{
				this.NextChar();
				num2++;
				while (XmlCharType.IsDigit(this.CurrentChar))
				{
					this.NextChar();
					num2++;
				}
			}
			return XmlConvert.ToXPathDouble(this._xpathExpr.Substring(num, num2));
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x000BB94C File Offset: 0x000B9B4C
		private double ScanFraction()
		{
			int num = this._xpathExprIndex - 2;
			int num2 = 1;
			while (XmlCharType.IsDigit(this.CurrentChar))
			{
				this.NextChar();
				num2++;
			}
			return XmlConvert.ToXPathDouble(this._xpathExpr.Substring(num, num2));
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x000BB990 File Offset: 0x000B9B90
		private string ScanString()
		{
			char currentChar = this.CurrentChar;
			this.NextChar();
			int num = this._xpathExprIndex - 1;
			int num2 = 0;
			while (this.CurrentChar != currentChar)
			{
				if (!this.NextChar())
				{
					throw XPathException.Create("This is an unclosed string.");
				}
				num2++;
			}
			this.NextChar();
			return this._xpathExpr.Substring(num, num2);
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x000BB9EC File Offset: 0x000B9BEC
		private string ScanName()
		{
			int num = this._xpathExprIndex - 1;
			int num2 = 0;
			while (this._xmlCharType.IsNCNameSingleChar(this.CurrentChar))
			{
				this.NextChar();
				num2++;
			}
			return this._xpathExpr.Substring(num, num2);
		}

		// Token: 0x04000FB8 RID: 4024
		private string _xpathExpr;

		// Token: 0x04000FB9 RID: 4025
		private int _xpathExprIndex;

		// Token: 0x04000FBA RID: 4026
		private XPathScanner.LexKind _kind;

		// Token: 0x04000FBB RID: 4027
		private char _currentChar;

		// Token: 0x04000FBC RID: 4028
		private string _name;

		// Token: 0x04000FBD RID: 4029
		private string _prefix;

		// Token: 0x04000FBE RID: 4030
		private string _stringValue;

		// Token: 0x04000FBF RID: 4031
		private double _numberValue = double.NaN;

		// Token: 0x04000FC0 RID: 4032
		private bool _canBeFunction;

		// Token: 0x04000FC1 RID: 4033
		private XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x020002E1 RID: 737
		public enum LexKind
		{
			// Token: 0x04000FC3 RID: 4035
			Comma = 44,
			// Token: 0x04000FC4 RID: 4036
			Slash = 47,
			// Token: 0x04000FC5 RID: 4037
			At = 64,
			// Token: 0x04000FC6 RID: 4038
			Dot = 46,
			// Token: 0x04000FC7 RID: 4039
			LParens = 40,
			// Token: 0x04000FC8 RID: 4040
			RParens,
			// Token: 0x04000FC9 RID: 4041
			LBracket = 91,
			// Token: 0x04000FCA RID: 4042
			RBracket = 93,
			// Token: 0x04000FCB RID: 4043
			Star = 42,
			// Token: 0x04000FCC RID: 4044
			Plus,
			// Token: 0x04000FCD RID: 4045
			Minus = 45,
			// Token: 0x04000FCE RID: 4046
			Eq = 61,
			// Token: 0x04000FCF RID: 4047
			Lt = 60,
			// Token: 0x04000FD0 RID: 4048
			Gt = 62,
			// Token: 0x04000FD1 RID: 4049
			Bang = 33,
			// Token: 0x04000FD2 RID: 4050
			Dollar = 36,
			// Token: 0x04000FD3 RID: 4051
			Apos = 39,
			// Token: 0x04000FD4 RID: 4052
			Quote = 34,
			// Token: 0x04000FD5 RID: 4053
			Union = 124,
			// Token: 0x04000FD6 RID: 4054
			Ne = 78,
			// Token: 0x04000FD7 RID: 4055
			Le = 76,
			// Token: 0x04000FD8 RID: 4056
			Ge = 71,
			// Token: 0x04000FD9 RID: 4057
			And = 65,
			// Token: 0x04000FDA RID: 4058
			Or = 79,
			// Token: 0x04000FDB RID: 4059
			DotDot = 68,
			// Token: 0x04000FDC RID: 4060
			SlashSlash = 83,
			// Token: 0x04000FDD RID: 4061
			Name = 110,
			// Token: 0x04000FDE RID: 4062
			String = 115,
			// Token: 0x04000FDF RID: 4063
			Number = 100,
			// Token: 0x04000FE0 RID: 4064
			Axe = 97,
			// Token: 0x04000FE1 RID: 4065
			Eof = 69
		}
	}
}
