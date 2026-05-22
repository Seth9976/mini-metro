using System;
using System.Security.Policy;

namespace System.Security
{
	/// <summary>Supports the methods that convert permission object state to and from an XML element representation.</summary>
	// Token: 0x02000300 RID: 768
	public interface ISecurityPolicyEncodable
	{
		/// <summary>Reconstructs a security object with a specified state from an XML encoding.</summary>
		/// <param name="e">The XML encoding to use to reconstruct the security object. </param>
		/// <param name="level">The policy-level context to resolve named permission set references. </param>
		// Token: 0x06001B55 RID: 6997
		void FromXml(SecurityElement e, PolicyLevel level);
	}
}
