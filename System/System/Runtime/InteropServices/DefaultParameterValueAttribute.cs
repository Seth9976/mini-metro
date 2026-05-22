using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Sets the default value of a parameter when called from a language that supports default parameters. This class cannot be inherited. </summary>
	// Token: 0x0200011F RID: 287
	[AttributeUsage(AttributeTargets.Parameter)]
	public sealed class DefaultParameterValueAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.DefaultParameterValueAttribute" /> class with the default value of a parameter.</summary>
		/// <param name="value">An object that represents the default value of a parameter.</param>
		// Token: 0x06000585 RID: 1413 RVA: 0x0001CA3E File Offset: 0x0001AC3E
		public DefaultParameterValueAttribute(object value)
		{
			this.value = value;
		}

		/// <summary>Gets the default value of a parameter.</summary>
		/// <returns>An object that represents the default value of a parameter.</returns>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0001CA4D File Offset: 0x0001AC4D
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x04000519 RID: 1305
		private object value;
	}
}
