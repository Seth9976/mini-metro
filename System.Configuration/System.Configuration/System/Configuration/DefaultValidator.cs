using System;

namespace System.Configuration
{
	/// <summary>Provides validation of an object. This class cannot be inherited.</summary>
	// Token: 0x0200002E RID: 46
	public sealed class DefaultValidator : ConfigurationValidatorBase
	{
		/// <summary>Determines whether an object can be validated, based on type.</summary>
		/// <returns>true for all types being validated. </returns>
		/// <param name="type">The object type.</param>
		// Token: 0x06000156 RID: 342 RVA: 0x00004081 File Offset: 0x00002281
		public override bool CanValidate(Type type)
		{
			return true;
		}

		/// <summary>Determines whether the value of an object is valid. </summary>
		/// <param name="value">The object value.</param>
		// Token: 0x06000157 RID: 343 RVA: 0x00002EAB File Offset: 0x000010AB
		public override void Validate(object value)
		{
		}
	}
}
