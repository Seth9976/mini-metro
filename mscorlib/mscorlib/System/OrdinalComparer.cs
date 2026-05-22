using System;
using System.Globalization;

namespace System
{
	// Token: 0x02000139 RID: 313
	[Serializable]
	public class OrdinalComparer : StringComparer
	{
		// Token: 0x06000AB2 RID: 2738 RVA: 0x00031511 File Offset: 0x0002F711
		internal OrdinalComparer(bool ignoreCase)
		{
			this._ignoreCase = ignoreCase;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00031520 File Offset: 0x0002F720
		public override int Compare(string x, string y)
		{
			if (x == y)
			{
				return 0;
			}
			if (x == null)
			{
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			if (this._ignoreCase)
			{
				return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
			}
			return string.CompareOrdinal(x, y);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0003154A File Offset: 0x0002F74A
		public override bool Equals(string x, string y)
		{
			if (x == y)
			{
				return true;
			}
			if (x == null || y == null)
			{
				return false;
			}
			if (this._ignoreCase)
			{
				return x.Length == y.Length && string.Compare(x, y, StringComparison.OrdinalIgnoreCase) == 0;
			}
			return x.Equals(y);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00031585 File Offset: 0x0002F785
		public override int GetHashCode(string obj)
		{
			if (obj == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.obj);
			}
			if (this._ignoreCase)
			{
				return CompareInfo.GetIgnoreCaseHash(obj);
			}
			return obj.GetHashCode();
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x000315A8 File Offset: 0x0002F7A8
		public override bool Equals(object obj)
		{
			OrdinalComparer ordinalComparer = obj as OrdinalComparer;
			return ordinalComparer != null && this._ignoreCase == ordinalComparer._ignoreCase;
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x000315D0 File Offset: 0x0002F7D0
		public override int GetHashCode()
		{
			int hashCode = "OrdinalComparer".GetHashCode();
			if (!this._ignoreCase)
			{
				return hashCode;
			}
			return ~hashCode;
		}

		// Token: 0x0400048D RID: 1165
		private readonly bool _ignoreCase;
	}
}
