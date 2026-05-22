using System;

namespace System
{
	/// <summary>Specifies the application elements on which it is valid to apply an attribute.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000C0 RID: 192
	[Flags]
	public enum AttributeTargets
	{
		/// <summary>Attribute can be applied to an assembly.</summary>
		// Token: 0x040002AE RID: 686
		Assembly = 1,
		/// <summary>Attribute can be applied to a module.</summary>
		// Token: 0x040002AF RID: 687
		Module = 2,
		/// <summary>Attribute can be applied to a class.</summary>
		// Token: 0x040002B0 RID: 688
		Class = 4,
		/// <summary>Attribute can be applied to a structure; that is, a value type.</summary>
		// Token: 0x040002B1 RID: 689
		Struct = 8,
		/// <summary>Attribute can be applied to an enumeration.</summary>
		// Token: 0x040002B2 RID: 690
		Enum = 16,
		/// <summary>Attribute can be applied to a constructor.</summary>
		// Token: 0x040002B3 RID: 691
		Constructor = 32,
		/// <summary>Attribute can be applied to a method.</summary>
		// Token: 0x040002B4 RID: 692
		Method = 64,
		/// <summary>Attribute can be applied to a property.</summary>
		// Token: 0x040002B5 RID: 693
		Property = 128,
		/// <summary>Attribute can be applied to a field.</summary>
		// Token: 0x040002B6 RID: 694
		Field = 256,
		/// <summary>Attribute can be applied to an event.</summary>
		// Token: 0x040002B7 RID: 695
		Event = 512,
		/// <summary>Attribute can be applied to an interface.</summary>
		// Token: 0x040002B8 RID: 696
		Interface = 1024,
		/// <summary>Attribute can be applied to a parameter.</summary>
		// Token: 0x040002B9 RID: 697
		Parameter = 2048,
		/// <summary>Attribute can be applied to a delegate.</summary>
		// Token: 0x040002BA RID: 698
		Delegate = 4096,
		/// <summary>Attribute can be applied to a return value.</summary>
		// Token: 0x040002BB RID: 699
		ReturnValue = 8192,
		/// <summary>Attribute can be applied to a generic parameter.</summary>
		// Token: 0x040002BC RID: 700
		GenericParameter = 16384,
		/// <summary>Attribute can be applied to any application element.</summary>
		// Token: 0x040002BD RID: 701
		All = 32767
	}
}
