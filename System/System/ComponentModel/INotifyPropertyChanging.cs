using System;

namespace System.ComponentModel
{
	/// <summary>Notifies clients that a property value is changing.</summary>
	// Token: 0x02000324 RID: 804
	public interface INotifyPropertyChanging
	{
		/// <summary>Occurs when a property value is changing.</summary>
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060013E8 RID: 5096
		// (remove) Token: 0x060013E9 RID: 5097
		event PropertyChangingEventHandler PropertyChanging;
	}
}
