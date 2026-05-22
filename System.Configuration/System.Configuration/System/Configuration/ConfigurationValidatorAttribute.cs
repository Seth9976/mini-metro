using System;

namespace System.Configuration
{
	/// <summary>Serves as the base class for the <see cref="N:System.Configuration" /> validator attribute types.</summary>
	// Token: 0x02000028 RID: 40
	[AttributeUsage(AttributeTargets.Property)]
	public class ConfigurationValidatorAttribute : Attribute
	{
		/// <summary>Gets the validator attribute instance.</summary>
		/// <returns>The current <see cref="T:System.Configuration.ConfigurationValidatorBase" />.</returns>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0000620B File Offset: 0x0000440B
		public virtual ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				if (this.instance == null)
				{
					this.instance = (ConfigurationValidatorBase)Activator.CreateInstance(this.validatorType);
				}
				return this.instance;
			}
		}

		// Token: 0x0400009C RID: 156
		private Type validatorType;

		// Token: 0x0400009D RID: 157
		private ConfigurationValidatorBase instance;
	}
}
