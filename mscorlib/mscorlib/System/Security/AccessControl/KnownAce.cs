using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	/// <summary>Encapsulates all Access Control Entry (ACE) types currently defined by Microsoft Corporation. All <see cref="T:System.Security.AccessControl.KnownAce" /> objects contain a 32-bit access mask and a <see cref="T:System.Security.Principal.SecurityIdentifier" /> object.</summary>
	// Token: 0x02000401 RID: 1025
	public abstract class KnownAce : GenericAce
	{
		// Token: 0x060022D2 RID: 8914 RVA: 0x0008DD10 File Offset: 0x0008BF10
		internal KnownAce(AceType type, AceFlags flags)
			: base(type, flags)
		{
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x0008DD1A File Offset: 0x0008BF1A
		internal KnownAce(byte[] binaryForm, int offset)
			: base(binaryForm, offset)
		{
		}

		/// <summary>Gets or sets the access mask for this <see cref="T:System.Security.AccessControl.KnownAce" /> object.</summary>
		/// <returns>The access mask for this <see cref="T:System.Security.AccessControl.KnownAce" /> object.</returns>
		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060022D4 RID: 8916 RVA: 0x0008DD24 File Offset: 0x0008BF24
		// (set) Token: 0x060022D5 RID: 8917 RVA: 0x0008DD2C File Offset: 0x0008BF2C
		public int AccessMask
		{
			get
			{
				return this.access_mask;
			}
			set
			{
				this.access_mask = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Security.Principal.SecurityIdentifier" /> object associated with this <see cref="T:System.Security.AccessControl.KnownAce" /> object.</summary>
		/// <returns>The <see cref="T:System.Security.Principal.SecurityIdentifier" /> object associated with this <see cref="T:System.Security.AccessControl.KnownAce" /> object.</returns>
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060022D6 RID: 8918 RVA: 0x0008DD35 File Offset: 0x0008BF35
		// (set) Token: 0x060022D7 RID: 8919 RVA: 0x0008DD3D File Offset: 0x0008BF3D
		public SecurityIdentifier SecurityIdentifier
		{
			get
			{
				return this.identifier;
			}
			set
			{
				this.identifier = value;
			}
		}

		// Token: 0x04001192 RID: 4498
		private int access_mask;

		// Token: 0x04001193 RID: 4499
		private SecurityIdentifier identifier;
	}
}
