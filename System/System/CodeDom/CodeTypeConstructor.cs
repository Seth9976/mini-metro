using System;

namespace System.CodeDom
{
	/// <summary>Represents a static constructor for a class.</summary>
	// Token: 0x02000264 RID: 612
	[Serializable]
	public class CodeTypeConstructor : CodeMemberMethod
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeConstructor" /> class.</summary>
		// Token: 0x06000E43 RID: 3651 RVA: 0x0003FD3C File Offset: 0x0003DF3C
		public CodeTypeConstructor()
		{
			base.Name = ".cctor";
		}
	}
}
