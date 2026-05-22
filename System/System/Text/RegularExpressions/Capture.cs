using System;
using Unity;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the results from a single successful subexpression capture. </summary>
	// Token: 0x0200016F RID: 367
	public class Capture
	{
		// Token: 0x0600075F RID: 1887 RVA: 0x00021CB4 File Offset: 0x0001FEB4
		internal Capture(string text, int index, int length)
		{
			this.Text = text;
			this.Index = index;
			this.Length = length;
		}

		/// <summary>The position in the original string where the first character of the captured substring is found.</summary>
		/// <returns>The zero-based starting position in the original string where the captured substring is found.</returns>
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00021CD1 File Offset: 0x0001FED1
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x00021CD9 File Offset: 0x0001FED9
		public int Index { get; private protected set; }

		/// <summary>Gets the length of the captured substring.</summary>
		/// <returns>The length of the captured substring.</returns>
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x00021CE2 File Offset: 0x0001FEE2
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x00021CEA File Offset: 0x0001FEEA
		public int Length { get; private protected set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00021CF3 File Offset: 0x0001FEF3
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x00021CFB File Offset: 0x0001FEFB
		protected internal string Text { internal get; private protected set; }

		/// <summary>Gets the captured substring from the input string.</summary>
		/// <returns>The substring that is captured by the match.</returns>
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00021D04 File Offset: 0x0001FF04
		public string Value
		{
			get
			{
				return this.Text.Substring(this.Index, this.Length);
			}
		}

		/// <summary>Retrieves the captured substring from the input string by calling the <see cref="P:System.Text.RegularExpressions.Capture.Value" /> property. </summary>
		/// <returns>The substring that was captured by the match.</returns>
		// Token: 0x06000767 RID: 1895 RVA: 0x00021D1D File Offset: 0x0001FF1D
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00021D25 File Offset: 0x0001FF25
		internal ReadOnlySpan<char> GetLeftSubstring()
		{
			return this.Text.AsSpan(0, this.Index);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00021D39 File Offset: 0x0001FF39
		internal ReadOnlySpan<char> GetRightSubstring()
		{
			return this.Text.AsSpan(this.Index + this.Length, this.Text.Length - this.Index - this.Length);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal Capture()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
