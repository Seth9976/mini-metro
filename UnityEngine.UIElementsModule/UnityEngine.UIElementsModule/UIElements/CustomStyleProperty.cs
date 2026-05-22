using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200027C RID: 636
	public struct CustomStyleProperty<T> : IEquatable<CustomStyleProperty<T>>
	{
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0004AE1F File Offset: 0x0004901F
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x0004AE27 File Offset: 0x00049027
		public string name { readonly get; private set; }

		// Token: 0x060010A5 RID: 4261 RVA: 0x0004AE30 File Offset: 0x00049030
		public CustomStyleProperty(string propertyName)
		{
			bool flag = !string.IsNullOrEmpty(propertyName) && !propertyName.StartsWith("--");
			if (flag)
			{
				throw new ArgumentException("Custom style property \"" + propertyName + "\" must start with \"--\" prefix.");
			}
			this.name = propertyName;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0004AE7C File Offset: 0x0004907C
		public override bool Equals(object obj)
		{
			bool flag = !(obj is CustomStyleProperty<T>);
			return !flag && this.Equals((CustomStyleProperty<T>)obj);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0004AEB0 File Offset: 0x000490B0
		public bool Equals(CustomStyleProperty<T> other)
		{
			return this.name == other.name;
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0004AED4 File Offset: 0x000490D4
		public override int GetHashCode()
		{
			return this.name.GetHashCode();
		}
	}
}
