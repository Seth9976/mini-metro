using System;

namespace System.Reflection
{
	/// <summary>Attaches a modifier to parameters so that binding can work with parameter signatures in which the types have been modified.</summary>
	// Token: 0x0200060A RID: 1546
	[DefaultMember("Item")]
	public readonly struct ParameterModifier
	{
		// Token: 0x04001838 RID: 6200
		private readonly bool[] _byRef;
	}
}
