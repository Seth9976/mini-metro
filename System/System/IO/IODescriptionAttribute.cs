using System;
using System.ComponentModel;

namespace System.IO
{
	/// <summary>Sets the description visual designers can display when referencing an event, extender, or property.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020003B4 RID: 948
	[AttributeUsage(AttributeTargets.All)]
	public class IODescriptionAttribute : DescriptionAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.IODescriptionAttribute" /> class.</summary>
		/// <param name="description">The description to use. </param>
		// Token: 0x06001852 RID: 6226 RVA: 0x0001C7FC File Offset: 0x0001A9FC
		public IODescriptionAttribute(string description)
			: base(description)
		{
		}

		/// <summary>Gets the description.</summary>
		/// <returns>The description for the event, extender, or property.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x00042B02 File Offset: 0x00040D02
		public override string Description
		{
			get
			{
				return base.DescriptionValue;
			}
		}
	}
}
