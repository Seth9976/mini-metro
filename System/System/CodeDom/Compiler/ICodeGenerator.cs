using System;

namespace System.CodeDom.Compiler
{
	/// <summary>Defines an interface for generating code.</summary>
	// Token: 0x0200027E RID: 638
	public interface ICodeGenerator
	{
		/// <summary>Creates an escaped identifier for the specified value.</summary>
		/// <returns>The escaped identifier for the value.</returns>
		/// <param name="value">The string to create an escaped identifier for. </param>
		// Token: 0x06000F32 RID: 3890
		string CreateEscapedIdentifier(string value);

		/// <summary>Gets a value indicating whether the generator provides support for the language features represented by the specified <see cref="T:System.CodeDom.Compiler.GeneratorSupport" /> object.</summary>
		/// <returns>true if the specified capabilities are supported; otherwise, false.</returns>
		/// <param name="supports">The capabilities to test the generator for. </param>
		// Token: 0x06000F33 RID: 3891
		bool Supports(GeneratorSupport supports);
	}
}
