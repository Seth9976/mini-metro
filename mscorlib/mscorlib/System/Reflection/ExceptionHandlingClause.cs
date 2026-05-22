using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	/// <summary>Represents a clause in a structured exception-handling block.</summary>
	// Token: 0x0200062F RID: 1583
	[ComVisible(true)]
	[StructLayout(0)]
	public class ExceptionHandlingClause
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.ExceptionHandlingClause" /> class.</summary>
		// Token: 0x06002F94 RID: 12180 RVA: 0x00003C4D File Offset: 0x00001E4D
		protected ExceptionHandlingClause()
		{
		}

		/// <summary>A string representation of the exception-handling clause.</summary>
		/// <returns>A string that lists appropriate property values for the filter clause type.</returns>
		// Token: 0x06002F95 RID: 12181 RVA: 0x000B4690 File Offset: 0x000B2890
		public override string ToString()
		{
			string text = string.Format("Flags={0}, TryOffset={1}, TryLength={2}, HandlerOffset={3}, HandlerLength={4}", new object[] { this.flags, this.try_offset, this.try_length, this.handler_offset, this.handler_length });
			if (this.catch_type != null)
			{
				text = string.Format("{0}, CatchType={1}", text, this.catch_type);
			}
			if (this.flags == ExceptionHandlingClauseOptions.Filter)
			{
				text = string.Format("{0}, FilterOffset={1}", text, this.filter_offset);
			}
			return text;
		}

		// Token: 0x04001915 RID: 6421
		internal Type catch_type;

		// Token: 0x04001916 RID: 6422
		internal int filter_offset;

		// Token: 0x04001917 RID: 6423
		internal ExceptionHandlingClauseOptions flags;

		// Token: 0x04001918 RID: 6424
		internal int try_offset;

		// Token: 0x04001919 RID: 6425
		internal int try_length;

		// Token: 0x0400191A RID: 6426
		internal int handler_offset;

		// Token: 0x0400191B RID: 6427
		internal int handler_length;
	}
}
