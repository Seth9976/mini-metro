using System;
using System.Collections;

namespace System
{
	// Token: 0x020001D4 RID: 468
	internal class ByteMatcher
	{
		// Token: 0x06001223 RID: 4643 RVA: 0x0004AE3E File Offset: 0x0004903E
		public void AddMapping(TermInfoStrings key, byte[] val)
		{
			if (val.Length == 0)
			{
				return;
			}
			this.map[val] = key;
			this.starts[(int)val[0]] = true;
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Sort()
		{
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x0004AE70 File Offset: 0x00049070
		public bool StartsWith(int c)
		{
			return this.starts[c] != null;
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x0004AE88 File Offset: 0x00049088
		public TermInfoStrings Match(char[] buffer, int offset, int length, out int used)
		{
			foreach (object obj in this.map.Keys)
			{
				byte[] array = (byte[])obj;
				int num = 0;
				while (num < array.Length && num < length && (char)array[num] == buffer[offset + num])
				{
					if (array.Length - 1 == num)
					{
						used = array.Length;
						return (TermInfoStrings)this.map[array];
					}
					num++;
				}
			}
			used = 0;
			return (TermInfoStrings)(-1);
		}

		// Token: 0x040007C9 RID: 1993
		private Hashtable map = new Hashtable();

		// Token: 0x040007CA RID: 1994
		private Hashtable starts = new Hashtable();
	}
}
