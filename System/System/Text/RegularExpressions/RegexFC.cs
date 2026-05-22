using System;
using System.Globalization;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000189 RID: 393
	internal sealed class RegexFC
	{
		// Token: 0x060008C5 RID: 2245 RVA: 0x0002A1AF File Offset: 0x000283AF
		public RegexFC(bool nullable)
		{
			this._cc = new RegexCharClass();
			this._nullable = nullable;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0002A1CC File Offset: 0x000283CC
		public RegexFC(char ch, bool not, bool nullable, bool caseInsensitive)
		{
			this._cc = new RegexCharClass();
			if (not)
			{
				if (ch > '\0')
				{
					this._cc.AddRange('\0', ch - '\u0001');
				}
				if (ch < '\uffff')
				{
					this._cc.AddRange(ch + '\u0001', char.MaxValue);
				}
			}
			else
			{
				this._cc.AddRange(ch, ch);
			}
			this.CaseInsensitive = caseInsensitive;
			this._nullable = nullable;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0002A23B File Offset: 0x0002843B
		public RegexFC(string charClass, bool nullable, bool caseInsensitive)
		{
			this._cc = RegexCharClass.Parse(charClass);
			this._nullable = nullable;
			this.CaseInsensitive = caseInsensitive;
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0002A260 File Offset: 0x00028460
		public bool AddFC(RegexFC fc, bool concatenate)
		{
			if (!this._cc.CanMerge || !fc._cc.CanMerge)
			{
				return false;
			}
			if (concatenate)
			{
				if (!this._nullable)
				{
					return true;
				}
				if (!fc._nullable)
				{
					this._nullable = false;
				}
			}
			else if (fc._nullable)
			{
				this._nullable = true;
			}
			this.CaseInsensitive |= fc.CaseInsensitive;
			this._cc.AddCharClass(fc._cc);
			return true;
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x0002A2DB File Offset: 0x000284DB
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x0002A2E3 File Offset: 0x000284E3
		public bool CaseInsensitive { get; private set; }

		// Token: 0x060008CB RID: 2251 RVA: 0x0002A2EC File Offset: 0x000284EC
		public string GetFirstChars(CultureInfo culture)
		{
			if (this.CaseInsensitive)
			{
				this._cc.AddLowercase(culture);
			}
			return this._cc.ToStringClass();
		}

		// Token: 0x040006BE RID: 1726
		private RegexCharClass _cc;

		// Token: 0x040006BF RID: 1727
		public bool _nullable;
	}
}
