using System;

namespace System.Collections.Specialized
{
	// Token: 0x0200037A RID: 890
	internal class CaseSensitiveStringDictionary : StringDictionary
	{
		// Token: 0x170004ED RID: 1261
		public override string this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return (string)this.contents[key];
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				this.contents[key] = value;
			}
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x0005D46D File Offset: 0x0005B66D
		public override void Add(string key, string value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Add(key, value);
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x0005D48A File Offset: 0x0005B68A
		public override void Remove(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Remove(key);
		}
	}
}
