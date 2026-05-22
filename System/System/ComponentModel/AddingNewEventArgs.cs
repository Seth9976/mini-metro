using System;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.BindingSource.AddingNew" /> event.</summary>
	// Token: 0x0200029A RID: 666
	public class AddingNewEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AddingNewEventArgs" /> class using no parameters.</summary>
		// Token: 0x06000FE0 RID: 4064 RVA: 0x00009BA1 File Offset: 0x00007DA1
		public AddingNewEventArgs()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AddingNewEventArgs" /> class using the specified object as the new item.</summary>
		/// <param name="newObject">An <see cref="T:System.Object" /> to use as the new item value.</param>
		// Token: 0x06000FE1 RID: 4065 RVA: 0x00043252 File Offset: 0x00041452
		public AddingNewEventArgs(object newObject)
		{
			this.NewObject = newObject;
		}

		/// <summary>Gets or sets the object to be added to the binding list. </summary>
		/// <returns>The <see cref="T:System.Object" /> to be added as a new item to the associated collection. </returns>
		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x00043261 File Offset: 0x00041461
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x00043269 File Offset: 0x00041469
		public object NewObject { get; set; }
	}
}
