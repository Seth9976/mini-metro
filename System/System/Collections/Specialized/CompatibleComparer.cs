using System;
using System.Globalization;

namespace System.Collections.Specialized
{
	// Token: 0x0200037F RID: 895
	[Serializable]
	internal class CompatibleComparer : IEqualityComparer
	{
		// Token: 0x06001700 RID: 5888 RVA: 0x0005DFAB File Offset: 0x0005C1AB
		internal CompatibleComparer(IComparer comparer, IHashCodeProvider hashCodeProvider)
		{
			this._comparer = comparer;
			this._hcp = hashCodeProvider;
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x0005DFC4 File Offset: 0x0005C1C4
		public bool Equals(object a, object b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			try
			{
				if (this._comparer != null)
				{
					return this._comparer.Compare(a, b) == 0;
				}
				IComparable comparable = a as IComparable;
				if (comparable != null)
				{
					return comparable.CompareTo(b) == 0;
				}
			}
			catch (ArgumentException)
			{
				return false;
			}
			return a.Equals(b);
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x0005E034 File Offset: 0x0005C234
		public int GetHashCode(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (this._hcp != null)
			{
				return this._hcp.GetHashCode(obj);
			}
			return obj.GetHashCode();
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x0005E05F File Offset: 0x0005C25F
		public IComparer Comparer
		{
			get
			{
				return this._comparer;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001704 RID: 5892 RVA: 0x0005E067 File Offset: 0x0005C267
		public IHashCodeProvider HashCodeProvider
		{
			get
			{
				return this._hcp;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x0005E06F File Offset: 0x0005C26F
		public static IComparer DefaultComparer
		{
			get
			{
				if (CompatibleComparer.defaultComparer == null)
				{
					CompatibleComparer.defaultComparer = new CaseInsensitiveComparer(CultureInfo.InvariantCulture);
				}
				return CompatibleComparer.defaultComparer;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001706 RID: 5894 RVA: 0x0005E092 File Offset: 0x0005C292
		public static IHashCodeProvider DefaultHashCodeProvider
		{
			get
			{
				if (CompatibleComparer.defaultHashProvider == null)
				{
					CompatibleComparer.defaultHashProvider = new CaseInsensitiveHashCodeProvider(CultureInfo.InvariantCulture);
				}
				return CompatibleComparer.defaultHashProvider;
			}
		}

		// Token: 0x04000CE9 RID: 3305
		private IComparer _comparer;

		// Token: 0x04000CEA RID: 3306
		private static volatile IComparer defaultComparer;

		// Token: 0x04000CEB RID: 3307
		private IHashCodeProvider _hcp;

		// Token: 0x04000CEC RID: 3308
		private static volatile IHashCodeProvider defaultHashProvider;
	}
}
