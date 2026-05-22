using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Controls accessibility of an individual managed type or member, or of all types within an assembly, to COM.</summary>
	// Token: 0x02000531 RID: 1329
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	public sealed class ComVisibleAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the ComVisibleAttribute class.</summary>
		/// <param name="visibility">true to indicate that the type is visible to COM; otherwise, false. The default is true. </param>
		// Token: 0x0600299A RID: 10650 RVA: 0x000A7A07 File Offset: 0x000A5C07
		public ComVisibleAttribute(bool visibility)
		{
			this._val = visibility;
		}

		/// <summary>Gets a value that indicates whether the COM type is visible.</summary>
		/// <returns>true if the type is visible; otherwise, false. The default value is true.</returns>
		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600299B RID: 10651 RVA: 0x000A7A16 File Offset: 0x000A5C16
		public bool Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x040015FC RID: 5628
		internal bool _val;
	}
}
