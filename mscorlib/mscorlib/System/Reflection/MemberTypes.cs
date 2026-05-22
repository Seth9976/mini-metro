using System;

namespace System.Reflection
{
	/// <summary>Marks each type of member that is defined as a derived class of MemberInfo.</summary>
	// Token: 0x02000600 RID: 1536
	[Flags]
	public enum MemberTypes
	{
		/// <summary>Specifies that the member is a constructor, representing a <see cref="T:System.Reflection.ConstructorInfo" /> member. Hexadecimal value of 0x01.</summary>
		// Token: 0x040017ED RID: 6125
		Constructor = 1,
		/// <summary>Specifies that the member is an event, representing an <see cref="T:System.Reflection.EventInfo" /> member. Hexadecimal value of 0x02.</summary>
		// Token: 0x040017EE RID: 6126
		Event = 2,
		/// <summary>Specifies that the member is a field, representing a <see cref="T:System.Reflection.FieldInfo" /> member. Hexadecimal value of 0x04.</summary>
		// Token: 0x040017EF RID: 6127
		Field = 4,
		/// <summary>Specifies that the member is a method, representing a <see cref="T:System.Reflection.MethodInfo" /> member. Hexadecimal value of 0x08.</summary>
		// Token: 0x040017F0 RID: 6128
		Method = 8,
		/// <summary>Specifies that the member is a property, representing a <see cref="T:System.Reflection.PropertyInfo" /> member. Hexadecimal value of 0x10.</summary>
		// Token: 0x040017F1 RID: 6129
		Property = 16,
		/// <summary>Specifies that the member is a type, representing a <see cref="F:System.Reflection.MemberTypes.TypeInfo" /> member. Hexadecimal value of 0x20.</summary>
		// Token: 0x040017F2 RID: 6130
		TypeInfo = 32,
		/// <summary>Specifies that the member is a custom member type. Hexadecimal value of 0x40.</summary>
		// Token: 0x040017F3 RID: 6131
		Custom = 64,
		/// <summary>Specifies that the member is a nested type, extending <see cref="T:System.Reflection.MemberInfo" />.</summary>
		// Token: 0x040017F4 RID: 6132
		NestedType = 128,
		/// <summary>Specifies all member types.</summary>
		// Token: 0x040017F5 RID: 6133
		All = 191
	}
}
