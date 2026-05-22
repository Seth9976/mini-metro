using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Provides different methods for preventing derivation.</summary>
	// Token: 0x0200026E RID: 622
	[Flags]
	public enum XmlSchemaDerivationMethod
	{
		/// <summary>Override default derivation method to allow any derivation.</summary>
		// Token: 0x04000CC5 RID: 3269
		[XmlEnum("")]
		Empty = 0,
		/// <summary>Refers to derivations by Substitution.</summary>
		// Token: 0x04000CC6 RID: 3270
		[XmlEnum("substitution")]
		Substitution = 1,
		/// <summary>Refers to derivations by Extension.</summary>
		// Token: 0x04000CC7 RID: 3271
		[XmlEnum("extension")]
		Extension = 2,
		/// <summary>Refers to derivations by Restriction.</summary>
		// Token: 0x04000CC8 RID: 3272
		[XmlEnum("restriction")]
		Restriction = 4,
		/// <summary>Refers to derivations by List.</summary>
		// Token: 0x04000CC9 RID: 3273
		[XmlEnum("list")]
		List = 8,
		/// <summary>Refers to derivations by Union.</summary>
		// Token: 0x04000CCA RID: 3274
		[XmlEnum("union")]
		Union = 16,
		/// <summary>#all. Refers to all derivation methods.</summary>
		// Token: 0x04000CCB RID: 3275
		[XmlEnum("#all")]
		All = 255,
		/// <summary>Accepts the default derivation method.</summary>
		// Token: 0x04000CCC RID: 3276
		[XmlIgnore]
		None = 256
	}
}
