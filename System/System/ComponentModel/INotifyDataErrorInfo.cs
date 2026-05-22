using System;
using System.Collections;

namespace System.ComponentModel
{
	/// <summary>Defines members that data entity classes can implement to provide custom synchronous and asynchronous validation support.</summary>
	// Token: 0x02000322 RID: 802
	public interface INotifyDataErrorInfo
	{
		/// <summary>Gets a value that indicates whether the entity has validation errors. </summary>
		/// <returns>true if the entity currently has validation errors; otherwise, false.</returns>
		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060013E2 RID: 5090
		bool HasErrors { get; }

		/// <summary>Gets the validation errors for a specified property or for the entire entity.</summary>
		/// <returns>The validation errors for the property or entity.</returns>
		/// <param name="propertyName">The name of the property to retrieve validation errors for; or null or <see cref="F:System.String.Empty" />, to retrieve entity-level errors.</param>
		// Token: 0x060013E3 RID: 5091
		IEnumerable GetErrors(string propertyName);

		/// <summary>Occurs when the validation errors have changed for a property or for the entire entity. </summary>
		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060013E4 RID: 5092
		// (remove) Token: 0x060013E5 RID: 5093
		event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;
	}
}
