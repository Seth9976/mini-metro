using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	/// <summary>Represents a token that represents a string.</summary>
	// Token: 0x02000678 RID: 1656
	[ComVisible(true)]
	[Serializable]
	public readonly struct StringToken : IEquatable<StringToken>
	{
		// Token: 0x060033F3 RID: 13299 RVA: 0x000C1519 File Offset: 0x000BF719
		internal StringToken(int val)
		{
			this.tokValue = val;
		}

		/// <summary>Checks if the given object is an instance of StringToken and is equal to this instance.</summary>
		/// <returns>true if <paramref name="obj" /> is an instance of StringToken and is equal to this object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with this StringToken. </param>
		// Token: 0x060033F4 RID: 13300 RVA: 0x000C1524 File Offset: 0x000BF724
		public override bool Equals(object obj)
		{
			bool flag = obj is StringToken;
			if (flag)
			{
				StringToken stringToken = (StringToken)obj;
				flag = this.tokValue == stringToken.tokValue;
			}
			return flag;
		}

		/// <summary>Indicates whether the current instance is equal to the specified <see cref="T:System.Reflection.Emit.StringToken" />.</summary>
		/// <returns>true if the value of <paramref name="obj" /> is equal to the value of the current instance; otherwise, false.</returns>
		/// <param name="obj">The <see cref="T:System.Reflection.Emit.StringToken" /> to compare to the current instance.</param>
		// Token: 0x060033F5 RID: 13301 RVA: 0x000C1555 File Offset: 0x000BF755
		public bool Equals(StringToken obj)
		{
			return this.tokValue == obj.tokValue;
		}

		/// <summary>Returns the hash code for this string.</summary>
		/// <returns>Returns the underlying string token.</returns>
		// Token: 0x060033F6 RID: 13302 RVA: 0x000C1565 File Offset: 0x000BF765
		public override int GetHashCode()
		{
			return this.tokValue;
		}

		// Token: 0x04001BD1 RID: 7121
		internal readonly int tokValue;
	}
}
