using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	/// <summary>Discovers the attributes of a local variable and provides access to local variable metadata.</summary>
	// Token: 0x02000630 RID: 1584
	[ComVisible(true)]
	[StructLayout(0)]
	public class LocalVariableInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.LocalVariableInfo" /> class.</summary>
		// Token: 0x06002F96 RID: 12182 RVA: 0x00003C4D File Offset: 0x00001E4D
		protected LocalVariableInfo()
		{
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether the object referred to by the local variable is pinned in memory.</summary>
		/// <returns>true if the object referred to by the variable is pinned in memory; otherwise, false.</returns>
		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x000B4735 File Offset: 0x000B2935
		public virtual bool IsPinned
		{
			get
			{
				return this.is_pinned;
			}
		}

		/// <summary>Gets the index of the local variable within the method body.</summary>
		/// <returns>An integer value that represents the order of declaration of the local variable within the method body.</returns>
		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06002F98 RID: 12184 RVA: 0x000B473D File Offset: 0x000B293D
		public virtual int LocalIndex
		{
			get
			{
				return (int)this.position;
			}
		}

		/// <summary>Gets the type of the local variable.</summary>
		/// <returns>The type of the local variable.</returns>
		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x000B4745 File Offset: 0x000B2945
		public virtual Type LocalType
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>Returns a user-readable string that describes the local variable.</summary>
		/// <returns>A string that displays information about the local variable, including the type name, index, and pinned status.</returns>
		// Token: 0x06002F9A RID: 12186 RVA: 0x000B4750 File Offset: 0x000B2950
		public override string ToString()
		{
			if (this.is_pinned)
			{
				return string.Format("{0} ({1}) (pinned)", this.type, this.position);
			}
			return string.Format("{0} ({1})", this.type, this.position);
		}

		// Token: 0x0400191C RID: 6428
		internal Type type;

		// Token: 0x0400191D RID: 6429
		internal bool is_pinned;

		// Token: 0x0400191E RID: 6430
		internal ushort position;
	}
}
