using System;

namespace System.Reflection
{
	/// <summary>Specifies flags for the attributes of a method implementation.</summary>
	// Token: 0x02000603 RID: 1539
	public enum MethodImplAttributes
	{
		/// <summary>Specifies flags about code type.</summary>
		// Token: 0x04001810 RID: 6160
		CodeTypeMask = 3,
		/// <summary>Specifies that the method implementation is in Microsoft intermediate language (MSIL).</summary>
		// Token: 0x04001811 RID: 6161
		IL = 0,
		/// <summary>Specifies that the method implementation is native.</summary>
		// Token: 0x04001812 RID: 6162
		Native,
		/// <summary>Specifies that the method implementation is in Optimized Intermediate Language (OPTIL).</summary>
		// Token: 0x04001813 RID: 6163
		OPTIL,
		/// <summary>Specifies that the method implementation is provided by the runtime.</summary>
		// Token: 0x04001814 RID: 6164
		Runtime,
		/// <summary>Specifies whether the method is implemented in managed or unmanaged code.</summary>
		// Token: 0x04001815 RID: 6165
		ManagedMask,
		/// <summary>Specifies that the method is implemented in unmanaged code.</summary>
		// Token: 0x04001816 RID: 6166
		Unmanaged = 4,
		/// <summary>Specifies that the method is implemented in managed code. </summary>
		// Token: 0x04001817 RID: 6167
		Managed = 0,
		/// <summary>Specifies that the method is not defined.</summary>
		// Token: 0x04001818 RID: 6168
		ForwardRef = 16,
		/// <summary>Specifies that the method signature is exported exactly as declared.</summary>
		// Token: 0x04001819 RID: 6169
		PreserveSig = 128,
		/// <summary>Specifies an internal call.</summary>
		// Token: 0x0400181A RID: 6170
		InternalCall = 4096,
		/// <summary>Specifies that the method is single-threaded through the body. Static methods (Shared in Visual Basic) lock on the type, whereas instance methods lock on the instance. You can also use the C# lock statement or the Visual Basic SyncLock statement for this purpose. </summary>
		// Token: 0x0400181B RID: 6171
		Synchronized = 32,
		/// <summary>Specifies that the method cannot be inlined.</summary>
		// Token: 0x0400181C RID: 6172
		NoInlining = 8,
		/// <summary>Specifies that the method should be inlined wherever possible.</summary>
		// Token: 0x0400181D RID: 6173
		AggressiveInlining = 256,
		/// <summary>Specifies that the method is not optimized by the just-in-time (JIT) compiler or by native code generation (see Ngen.exe) when debugging possible code generation problems.</summary>
		// Token: 0x0400181E RID: 6174
		NoOptimization = 64,
		/// <summary>Specifies a range check value.</summary>
		// Token: 0x0400181F RID: 6175
		MaxMethodImplVal = 65535,
		// Token: 0x04001820 RID: 6176
		SecurityMitigations = 1024
	}
}
