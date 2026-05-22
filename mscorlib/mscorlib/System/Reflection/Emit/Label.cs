using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	/// <summary>Represents a label in the instruction stream. Label is used in conjunction with the <see cref="T:System.Reflection.Emit.ILGenerator" /> class.</summary>
	// Token: 0x02000668 RID: 1640
	[ComVisible(true)]
	[Serializable]
	public readonly struct Label : IEquatable<Label>
	{
		// Token: 0x060032E5 RID: 13029 RVA: 0x000BCD44 File Offset: 0x000BAF44
		internal Label(int val)
		{
			this.label = val;
		}

		/// <summary>Checks if the given object is an instance of Label and is equal to this instance.</summary>
		/// <returns>Returns true if <paramref name="obj" /> is an instance of Label and is equal to this object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with this Label instance. </param>
		// Token: 0x060032E6 RID: 13030 RVA: 0x000BCD50 File Offset: 0x000BAF50
		public override bool Equals(object obj)
		{
			bool flag = obj is Label;
			if (flag)
			{
				Label label = (Label)obj;
				flag = this.label == label.label;
			}
			return flag;
		}

		/// <summary>Indicates whether the current instance is equal to the specified <see cref="T:System.Reflection.Emit.Label" />.</summary>
		/// <returns>true if the value of <paramref name="obj" /> is equal to the value of the current instance; otherwise, false.</returns>
		/// <param name="obj">The <see cref="T:System.Reflection.Emit.Label" /> to compare to the current instance.</param>
		// Token: 0x060032E7 RID: 13031 RVA: 0x000BCD81 File Offset: 0x000BAF81
		public bool Equals(Label obj)
		{
			return this.label == obj.label;
		}

		/// <summary>Generates a hash code for this instance.</summary>
		/// <returns>Returns a hash code for this instance.</returns>
		// Token: 0x060032E8 RID: 13032 RVA: 0x000BCD91 File Offset: 0x000BAF91
		public override int GetHashCode()
		{
			return this.label.GetHashCode();
		}

		// Token: 0x04001A73 RID: 6771
		internal readonly int label;
	}
}
