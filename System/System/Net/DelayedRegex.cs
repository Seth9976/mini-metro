using System;
using System.Text.RegularExpressions;

namespace System.Net
{
	// Token: 0x02000494 RID: 1172
	[Serializable]
	internal class DelayedRegex
	{
		// Token: 0x06001E2A RID: 7722 RVA: 0x00078650 File Offset: 0x00076850
		internal DelayedRegex(string regexString)
		{
			if (regexString == null)
			{
				throw new ArgumentNullException("regexString");
			}
			this._AsString = regexString;
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x0007866D File Offset: 0x0007686D
		internal DelayedRegex(Regex regex)
		{
			if (regex == null)
			{
				throw new ArgumentNullException("regex");
			}
			this._AsRegex = regex;
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x0007868A File Offset: 0x0007688A
		internal Regex AsRegex
		{
			get
			{
				if (this._AsRegex == null)
				{
					this._AsRegex = new Regex(this._AsString + "[/]?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);
				}
				return this._AsRegex;
			}
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x000786BC File Offset: 0x000768BC
		public override string ToString()
		{
			if (this._AsString == null)
			{
				return this._AsString = this._AsRegex.ToString();
			}
			return this._AsString;
		}

		// Token: 0x0400132F RID: 4911
		private Regex _AsRegex;

		// Token: 0x04001330 RID: 4912
		private string _AsString;
	}
}
