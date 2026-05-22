using System;

namespace System.Reflection
{
	/// <summary>Specifies that the assembly is not fully signed when created.</summary>
	// Token: 0x020005DF RID: 1503
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyDelaySignAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyDelaySignAttribute" /> class.</summary>
		/// <param name="delaySign">true if the feature this attribute represents is activated; otherwise, false. </param>
		// Token: 0x06002CE1 RID: 11489 RVA: 0x000B0A17 File Offset: 0x000AEC17
		public AssemblyDelaySignAttribute(bool delaySign)
		{
			this.<DelaySign>k__BackingField = delaySign;
		}
	}
}
