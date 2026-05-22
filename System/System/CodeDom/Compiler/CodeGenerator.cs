using System;

namespace System.CodeDom.Compiler
{
	/// <summary>Provides an example implementation of the <see cref="T:System.CodeDom.Compiler.ICodeGenerator" /> interface. This class is abstract.</summary>
	// Token: 0x02000275 RID: 629
	public abstract class CodeGenerator
	{
		/// <summary>Gets a value indicating whether the specified string is a valid identifier.</summary>
		/// <returns>true if the specified string is a valid identifier; otherwise, false.</returns>
		/// <param name="value">The string to test for validity. </param>
		// Token: 0x06000EA1 RID: 3745 RVA: 0x000406ED File Offset: 0x0003E8ED
		public static bool IsValidLanguageIndependentIdentifier(string value)
		{
			return CSharpHelpers.IsValidTypeNameOrIdentifier(value, false);
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x000406F6 File Offset: 0x0003E8F6
		internal static bool IsValidLanguageIndependentTypeName(string value)
		{
			return CSharpHelpers.IsValidTypeNameOrIdentifier(value, true);
		}

		/// <summary>Attempts to validate each identifier field contained in the specified <see cref="T:System.CodeDom.CodeObject" /> or <see cref="N:System.CodeDom" /> tree.</summary>
		/// <param name="e">An object to test for invalid identifiers. </param>
		/// <exception cref="T:System.ArgumentException">The specified <see cref="T:System.CodeDom.CodeObject" /> contains an invalid identifier. </exception>
		// Token: 0x06000EA3 RID: 3747 RVA: 0x000406FF File Offset: 0x0003E8FF
		public static void ValidateIdentifiers(CodeObject e)
		{
			new CodeValidator().ValidateIdentifiers(e);
		}
	}
}
