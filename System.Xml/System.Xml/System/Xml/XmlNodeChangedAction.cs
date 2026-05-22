using System;

namespace System.Xml
{
	/// <summary>Specifies the type of node change.</summary>
	// Token: 0x02000096 RID: 150
	public enum XmlNodeChangedAction
	{
		/// <summary>A node is being inserted in the tree.</summary>
		// Token: 0x040003F0 RID: 1008
		Insert,
		/// <summary>A node is being removed from the tree.</summary>
		// Token: 0x040003F1 RID: 1009
		Remove,
		/// <summary>A node value is being changed.</summary>
		// Token: 0x040003F2 RID: 1010
		Change
	}
}
