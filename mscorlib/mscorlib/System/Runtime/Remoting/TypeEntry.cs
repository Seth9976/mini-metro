using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting
{
	/// <summary>Implements a base class that holds the configuration information used to activate an instance of a remote type.</summary>
	// Token: 0x02000433 RID: 1075
	[ComVisible(true)]
	public class TypeEntry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.TypeEntry" /> class.</summary>
		// Token: 0x06002422 RID: 9250 RVA: 0x00003C4D File Offset: 0x00001E4D
		protected TypeEntry()
		{
		}

		/// <summary>Gets the assembly name of the object type configured to be a remote-activated type.</summary>
		/// <returns>The assembly name of the object type configured to be a remote-activated type.</returns>
		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06002423 RID: 9251 RVA: 0x000927F2 File Offset: 0x000909F2
		// (set) Token: 0x06002424 RID: 9252 RVA: 0x000927FA File Offset: 0x000909FA
		public string AssemblyName
		{
			get
			{
				return this.assembly_name;
			}
			set
			{
				this.assembly_name = value;
			}
		}

		/// <summary>Gets the full type name of the object type configured to be a remote-activated type.</summary>
		/// <returns>The full type name of the object type configured to be a remote-activated type.</returns>
		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06002425 RID: 9253 RVA: 0x00092803 File Offset: 0x00090A03
		// (set) Token: 0x06002426 RID: 9254 RVA: 0x0009280B File Offset: 0x00090A0B
		public string TypeName
		{
			get
			{
				return this.type_name;
			}
			set
			{
				this.type_name = value;
			}
		}

		// Token: 0x04001224 RID: 4644
		private string assembly_name;

		// Token: 0x04001225 RID: 4645
		private string type_name;
	}
}
