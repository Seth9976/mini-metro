using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	/// <summary>Creates or associates parameter information.</summary>
	// Token: 0x02000673 RID: 1651
	[ComDefaultInterface(typeof(_ParameterBuilder))]
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.None)]
	[StructLayout(0)]
	public class ParameterBuilder : _ParameterBuilder
	{
		// Token: 0x060033C9 RID: 13257 RVA: 0x000C1040 File Offset: 0x000BF240
		internal ParameterBuilder(MethodBase mb, int pos, ParameterAttributes attributes, string strParamName)
		{
			this.name = strParamName;
			this.position = pos;
			this.attrs = attributes;
			this.methodb = mb;
			if (mb is DynamicMethod)
			{
				this.table_idx = 0;
				return;
			}
			this.table_idx = mb.get_next_table_index(this, 8, 1);
		}

		/// <summary>Retrieves the attributes for this parameter.</summary>
		/// <returns>Read-only. Retrieves the attributes for this parameter.</returns>
		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x060033CA RID: 13258 RVA: 0x000C108F File Offset: 0x000BF28F
		public virtual int Attributes
		{
			get
			{
				return (int)this.attrs;
			}
		}

		/// <summary>Retrieves the name of this parameter.</summary>
		/// <returns>Read-only. Retrieves the name of this parameter.</returns>
		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x060033CB RID: 13259 RVA: 0x000C1097 File Offset: 0x000BF297
		public virtual string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Retrieves the signature position for this parameter.</summary>
		/// <returns>Read-only. Retrieves the signature position for this parameter.</returns>
		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x060033CC RID: 13260 RVA: 0x000C109F File Offset: 0x000BF29F
		public virtual int Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal ParameterBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001BAC RID: 7084
		private MethodBase methodb;

		// Token: 0x04001BAD RID: 7085
		private string name;

		// Token: 0x04001BAE RID: 7086
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x04001BAF RID: 7087
		private UnmanagedMarshal marshal_info;

		// Token: 0x04001BB0 RID: 7088
		private ParameterAttributes attrs;

		// Token: 0x04001BB1 RID: 7089
		private int position;

		// Token: 0x04001BB2 RID: 7090
		private int table_idx;

		// Token: 0x04001BB3 RID: 7091
		private object def_value;
	}
}
