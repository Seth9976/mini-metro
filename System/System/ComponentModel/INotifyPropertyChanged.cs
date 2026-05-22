using System;

namespace System.ComponentModel
{
	/// <summary>Notifies clients that a property value has changed.</summary>
	// Token: 0x02000323 RID: 803
	public interface INotifyPropertyChanged
	{
		/// <summary>Occurs when a property value changes.</summary>
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060013E6 RID: 5094
		// (remove) Token: 0x060013E7 RID: 5095
		event PropertyChangedEventHandler PropertyChanged;
	}
}
