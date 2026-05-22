using System;

namespace System.Reflection
{
	/// <summary>Specifies type attributes.</summary>
	// Token: 0x0200061D RID: 1565
	[Flags]
	public enum TypeAttributes
	{
		/// <summary>Specifies type visibility information.</summary>
		// Token: 0x04001861 RID: 6241
		VisibilityMask = 7,
		/// <summary>Specifies that the class is not public.</summary>
		// Token: 0x04001862 RID: 6242
		NotPublic = 0,
		/// <summary>Specifies that the class is public.</summary>
		// Token: 0x04001863 RID: 6243
		Public = 1,
		/// <summary>Specifies that the class is nested with public visibility.</summary>
		// Token: 0x04001864 RID: 6244
		NestedPublic = 2,
		/// <summary>Specifies that the class is nested with private visibility.</summary>
		// Token: 0x04001865 RID: 6245
		NestedPrivate = 3,
		/// <summary>Specifies that the class is nested with family visibility, and is thus accessible only by methods within its own type and any derived types.</summary>
		// Token: 0x04001866 RID: 6246
		NestedFamily = 4,
		/// <summary>Specifies that the class is nested with assembly visibility, and is thus accessible only by methods within its assembly.</summary>
		// Token: 0x04001867 RID: 6247
		NestedAssembly = 5,
		/// <summary>Specifies that the class is nested with assembly and family visibility, and is thus accessible only by methods lying in the intersection of its family and assembly.</summary>
		// Token: 0x04001868 RID: 6248
		NestedFamANDAssem = 6,
		/// <summary>Specifies that the class is nested with family or assembly visibility, and is thus accessible only by methods lying in the union of its family and assembly.</summary>
		// Token: 0x04001869 RID: 6249
		NestedFamORAssem = 7,
		/// <summary>Specifies class layout information.</summary>
		// Token: 0x0400186A RID: 6250
		LayoutMask = 24,
		/// <summary>Specifies that class fields are automatically laid out by the common language runtime.</summary>
		// Token: 0x0400186B RID: 6251
		AutoLayout = 0,
		/// <summary>Specifies that class fields are laid out sequentially, in the order that the fields were emitted to the metadata.</summary>
		// Token: 0x0400186C RID: 6252
		SequentialLayout = 8,
		/// <summary>Specifies that class fields are laid out at the specified offsets.</summary>
		// Token: 0x0400186D RID: 6253
		ExplicitLayout = 16,
		/// <summary>Specifies class semantics information; the current class is contextful (else agile).</summary>
		// Token: 0x0400186E RID: 6254
		ClassSemanticsMask = 32,
		/// <summary>Specifies that the type is a class.</summary>
		// Token: 0x0400186F RID: 6255
		Class = 0,
		/// <summary>Specifies that the type is an interface.</summary>
		// Token: 0x04001870 RID: 6256
		Interface = 32,
		/// <summary>Specifies that the type is abstract.</summary>
		// Token: 0x04001871 RID: 6257
		Abstract = 128,
		/// <summary>Specifies that the class is concrete and cannot be extended.</summary>
		// Token: 0x04001872 RID: 6258
		Sealed = 256,
		/// <summary>Specifies that the class is special in a way denoted by the name.</summary>
		// Token: 0x04001873 RID: 6259
		SpecialName = 1024,
		/// <summary>Specifies that the class or interface is imported from another module.</summary>
		// Token: 0x04001874 RID: 6260
		Import = 4096,
		/// <summary>Specifies that the class can be serialized.</summary>
		// Token: 0x04001875 RID: 6261
		Serializable = 8192,
		/// <summary>Specifies a Windows Runtime type.</summary>
		// Token: 0x04001876 RID: 6262
		WindowsRuntime = 16384,
		/// <summary>Used to retrieve string information for native interoperability.</summary>
		// Token: 0x04001877 RID: 6263
		StringFormatMask = 196608,
		/// <summary>LPTSTR is interpreted as ANSI.</summary>
		// Token: 0x04001878 RID: 6264
		AnsiClass = 0,
		/// <summary>LPTSTR is interpreted as UNICODE.</summary>
		// Token: 0x04001879 RID: 6265
		UnicodeClass = 65536,
		/// <summary>LPTSTR is interpreted automatically.</summary>
		// Token: 0x0400187A RID: 6266
		AutoClass = 131072,
		/// <summary>LPSTR is interpreted by some implementation-specific means, which includes the possibility of throwing a <see cref="T:System.NotSupportedException" />. Not used in the Microsoft implementation of the .NET Framework.</summary>
		// Token: 0x0400187B RID: 6267
		CustomFormatClass = 196608,
		/// <summary>Used to retrieve non-standard encoding information for native interop. The meaning of the values of these 2 bits is unspecified. Not used in the Microsoft implementation of the .NET Framework.</summary>
		// Token: 0x0400187C RID: 6268
		CustomFormatMask = 12582912,
		/// <summary>Specifies that calling static methods of the type does not force the system to initialize the type.</summary>
		// Token: 0x0400187D RID: 6269
		BeforeFieldInit = 1048576,
		/// <summary>Runtime should check name encoding.</summary>
		// Token: 0x0400187E RID: 6270
		RTSpecialName = 2048,
		/// <summary>Type has security associate with it.</summary>
		// Token: 0x0400187F RID: 6271
		HasSecurity = 262144,
		/// <summary>Attributes reserved for runtime use.</summary>
		// Token: 0x04001880 RID: 6272
		ReservedMask = 264192
	}
}
