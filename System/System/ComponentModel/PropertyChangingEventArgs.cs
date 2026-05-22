using System;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.INotifyPropertyChanging.PropertyChanging" /> event. </summary>
	// Token: 0x02000327 RID: 807
	public class PropertyChangingEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.PropertyChangingEventArgs" /> class. </summary>
		/// <param name="propertyName">The name of the property whose value is changing.</param>
		// Token: 0x060013F0 RID: 5104 RVA: 0x0004CCA3 File Offset: 0x0004AEA3
		public PropertyChangingEventArgs(string propertyName)
		{
			this._propertyName = propertyName;
		}

		/// <summary>Gets the name of the property whose value is changing.</summary>
		/// <returns>The name of the property whose value is changing.</returns>
		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x0004CCB2 File Offset: 0x0004AEB2
		public virtual string PropertyName
		{
			get
			{
				return this._propertyName;
			}
		}

		// Token: 0x04000BF5 RID: 3061
		private readonly string _propertyName;
	}
}
