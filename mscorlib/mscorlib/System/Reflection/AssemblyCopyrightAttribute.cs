using System;

namespace System.Reflection
{
	/// <summary>Defines a copyright custom attribute for an assembly manifest.</summary>
	// Token: 0x020005DD RID: 1501
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyCopyrightAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyCopyrightAttribute" /> class.</summary>
		/// <param name="copyright">The copyright information. </param>
		// Token: 0x06002CDF RID: 11487 RVA: 0x000B09F9 File Offset: 0x000AEBF9
		public AssemblyCopyrightAttribute(string copyright)
		{
			this.<Copyright>k__BackingField = copyright;
		}
	}
}
