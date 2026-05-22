using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	/// <summary>Specifies the base attribute class for declarative security from which <see cref="T:System.Security.Permissions.CodeAccessSecurityAttribute" /> is derived.</summary>
	// Token: 0x02000357 RID: 855
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public abstract class SecurityAttribute : Attribute
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Security.Permissions.SecurityAttribute" /> with the specified <see cref="T:System.Security.Permissions.SecurityAction" />.</summary>
		/// <param name="action">One of the <see cref="T:System.Security.Permissions.SecurityAction" /> values. </param>
		// Token: 0x06001D77 RID: 7543 RVA: 0x00074A74 File Offset: 0x00072C74
		protected SecurityAttribute(SecurityAction action)
		{
			this.Action = action;
		}

		/// <summary>When overridden in a derived class, creates a permission object that can then be serialized into binary form and persistently stored along with the <see cref="T:System.Security.Permissions.SecurityAction" /> in an assembly's metadata.</summary>
		/// <returns>A serializable permission object.</returns>
		// Token: 0x06001D78 RID: 7544
		public abstract IPermission CreatePermission();

		/// <summary>Gets or sets a value indicating whether full (unrestricted) permission to the resource protected by the attribute is declared.</summary>
		/// <returns>true if full permission to the protected resource is declared; otherwise, false.</returns>
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x00074A83 File Offset: 0x00072C83
		public bool Unrestricted
		{
			get
			{
				return this.m_Unrestricted;
			}
		}

		/// <summary>Gets or sets a security action.</summary>
		/// <returns>One of the <see cref="T:System.Security.Permissions.SecurityAction" /> values.</returns>
		// Token: 0x17000339 RID: 825
		// (set) Token: 0x06001D7A RID: 7546 RVA: 0x00074A8B File Offset: 0x00072C8B
		public SecurityAction Action
		{
			set
			{
				this.m_Action = value;
			}
		}

		// Token: 0x04000E84 RID: 3716
		private SecurityAction m_Action;

		// Token: 0x04000E85 RID: 3717
		private bool m_Unrestricted;
	}
}
