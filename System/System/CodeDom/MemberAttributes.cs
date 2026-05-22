using System;

namespace System.CodeDom
{
	/// <summary>Defines member attribute identifiers for class members.</summary>
	// Token: 0x02000270 RID: 624
	public enum MemberAttributes
	{
		/// <summary>An abstract member.</summary>
		// Token: 0x04000A29 RID: 2601
		Abstract = 1,
		/// <summary>A member that cannot be overridden in a derived class.</summary>
		// Token: 0x04000A2A RID: 2602
		Final,
		/// <summary>A static member. In Visual Basic, this is equivalent to the Shared keyword.</summary>
		// Token: 0x04000A2B RID: 2603
		Static,
		/// <summary>A member that overrides a base class member.</summary>
		// Token: 0x04000A2C RID: 2604
		Override,
		/// <summary>A constant member.</summary>
		// Token: 0x04000A2D RID: 2605
		Const,
		/// <summary>A new member.</summary>
		// Token: 0x04000A2E RID: 2606
		New = 16,
		/// <summary>An overloaded member. Some languages, such as Visual Basic, require overloaded members to be explicitly indicated.</summary>
		// Token: 0x04000A2F RID: 2607
		Overloaded = 256,
		/// <summary>A member that is accessible to any class within the same assembly.</summary>
		// Token: 0x04000A30 RID: 2608
		Assembly = 4096,
		/// <summary>A member that is accessible within its class, and derived classes in the same assembly.</summary>
		// Token: 0x04000A31 RID: 2609
		FamilyAndAssembly = 8192,
		/// <summary>A member that is accessible within the family of its class and derived classes.</summary>
		// Token: 0x04000A32 RID: 2610
		Family = 12288,
		/// <summary>A member that is accessible within its class, its derived classes in any assembly, and any class in the same assembly.</summary>
		// Token: 0x04000A33 RID: 2611
		FamilyOrAssembly = 16384,
		/// <summary>A private member.</summary>
		// Token: 0x04000A34 RID: 2612
		Private = 20480,
		/// <summary>A public member.</summary>
		// Token: 0x04000A35 RID: 2613
		Public = 24576,
		/// <summary>An access mask.</summary>
		// Token: 0x04000A36 RID: 2614
		AccessMask = 61440,
		/// <summary>A scope mask.</summary>
		// Token: 0x04000A37 RID: 2615
		ScopeMask = 15,
		/// <summary>A VTable mask.</summary>
		// Token: 0x04000A38 RID: 2616
		VTableMask = 240
	}
}
