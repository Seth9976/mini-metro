using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000654 RID: 1620
	[StructLayout(0)]
	internal class PointerType : SymbolType
	{
		// Token: 0x060031C6 RID: 12742 RVA: 0x000B9A25 File Offset: 0x000B7C25
		internal PointerType(Type elementType)
			: base(elementType)
		{
		}

		// Token: 0x060031C7 RID: 12743 RVA: 0x000B9A76 File Offset: 0x000B7C76
		internal override Type InternalResolve()
		{
			return this.m_baseType.InternalResolve().MakePointerType();
		}

		// Token: 0x060031C8 RID: 12744 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected override bool IsPointerImpl()
		{
			return true;
		}

		// Token: 0x060031C9 RID: 12745 RVA: 0x000B9A88 File Offset: 0x000B7C88
		internal override string FormatName(string elementName)
		{
			if (elementName == null)
			{
				return null;
			}
			return elementName + "*";
		}
	}
}
