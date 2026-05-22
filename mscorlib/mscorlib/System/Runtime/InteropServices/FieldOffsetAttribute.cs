using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates the physical position of fields within the unmanaged representation of a class or structure.</summary>
	// Token: 0x0200053C RID: 1340
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	public sealed class FieldOffsetAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.FieldOffsetAttribute" /> class with the offset in the structure to the beginning of the field.</summary>
		/// <param name="offset">The offset in bytes from the beginning of the structure to the beginning of the field. </param>
		// Token: 0x060029A8 RID: 10664 RVA: 0x000A7BDF File Offset: 0x000A5DDF
		public FieldOffsetAttribute(int offset)
		{
			this._val = offset;
		}

		// Token: 0x0400165C RID: 5724
		internal int _val;
	}
}
