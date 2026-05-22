using System;

namespace System.Security
{
	/// <summary>Indicates the set of security rules the common language runtime should enforce for an assembly.  </summary>
	// Token: 0x02000308 RID: 776
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	public sealed class SecurityRulesAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.SecurityRulesAttribute" /> class using the specified rule set value. </summary>
		/// <param name="ruleSet">One of the enumeration values that specifies the transparency rules set. </param>
		// Token: 0x06001B5E RID: 7006 RVA: 0x0006B078 File Offset: 0x00069278
		public SecurityRulesAttribute(SecurityRuleSet ruleSet)
		{
			this.m_ruleSet = ruleSet;
		}

		// Token: 0x04000D68 RID: 3432
		private SecurityRuleSet m_ruleSet;
	}
}
