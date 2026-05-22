using System;
using System.Runtime.CompilerServices;

namespace System.CodeDom
{
	/// <summary>Represents a primitive data type value.</summary>
	// Token: 0x02000256 RID: 598
	[Serializable]
	public class CodePrimitiveExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodePrimitiveExpression" /> class.</summary>
		// Token: 0x06000E24 RID: 3620 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		public CodePrimitiveExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodePrimitiveExpression" /> class using the specified object.</summary>
		/// <param name="value">The object to represent. </param>
		// Token: 0x06000E25 RID: 3621 RVA: 0x0003FBE1 File Offset: 0x0003DDE1
		public CodePrimitiveExpression(object value)
		{
			this.Value = value;
		}

		/// <summary>Gets or sets the primitive data type to represent.</summary>
		/// <returns>The primitive data type instance to represent the value of.</returns>
		// Token: 0x17000306 RID: 774
		// (set) Token: 0x06000E26 RID: 3622 RVA: 0x0003FBF0 File Offset: 0x0003DDF0
		public object Value
		{
			[CompilerGenerated]
			set
			{
				this.<Value>k__BackingField = value;
			}
		}
	}
}
