using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x020002FD RID: 765
	internal class StyleVariableContext
	{
		// Token: 0x0600156F RID: 5487 RVA: 0x0005C154 File Offset: 0x0005A354
		public void Add(StyleVariable sv)
		{
			StyleVariableContext.<>c__DisplayClass7_0 CS$<>8__locals1;
			CS$<>8__locals1.hash = sv.GetHashCode();
			int num = this.m_SortedHash.BinarySearch(CS$<>8__locals1.hash);
			bool flag = num >= 0;
			if (flag)
			{
				int i = this.m_Variables.Count - 1;
				bool flag2 = this.m_UnsortedHash[i] == CS$<>8__locals1.hash;
				if (flag2)
				{
					return;
				}
				for (i--; i >= 0; i--)
				{
					bool flag3 = this.m_UnsortedHash[i] == CS$<>8__locals1.hash;
					if (flag3)
					{
						this.m_VariableHash ^= StyleVariableContext.<Add>g__ComputeOrderSensitiveHash|7_0(i, ref CS$<>8__locals1);
						this.m_Variables.RemoveAt(i);
						this.m_UnsortedHash.RemoveAt(i);
						break;
					}
				}
			}
			else
			{
				this.m_SortedHash.Insert(~num, CS$<>8__locals1.hash);
			}
			this.m_VariableHash ^= StyleVariableContext.<Add>g__ComputeOrderSensitiveHash|7_0(this.m_Variables.Count, ref CS$<>8__locals1);
			this.m_Variables.Add(sv);
			this.m_UnsortedHash.Add(CS$<>8__locals1.hash);
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x0005C280 File Offset: 0x0005A480
		public void AddInitialRange(StyleVariableContext other)
		{
			bool flag = other.m_Variables.Count > 0;
			if (flag)
			{
				Debug.Assert(this.m_Variables.Count == 0);
				this.m_VariableHash = other.m_VariableHash;
				this.m_Variables.AddRange(other.m_Variables);
				this.m_SortedHash.AddRange(other.m_SortedHash);
				this.m_UnsortedHash.AddRange(other.m_UnsortedHash);
			}
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x0005C2F8 File Offset: 0x0005A4F8
		public void Clear()
		{
			bool flag = this.m_Variables.Count > 0;
			if (flag)
			{
				this.m_Variables.Clear();
				this.m_VariableHash = 0;
				this.m_SortedHash.Clear();
				this.m_UnsortedHash.Clear();
			}
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0005C345 File Offset: 0x0005A545
		public StyleVariableContext()
		{
			this.m_Variables = new List<StyleVariable>();
			this.m_VariableHash = 0;
			this.m_SortedHash = new List<int>();
			this.m_UnsortedHash = new List<int>();
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x0005C378 File Offset: 0x0005A578
		public StyleVariableContext(StyleVariableContext other)
		{
			this.m_Variables = new List<StyleVariable>(other.m_Variables);
			this.m_VariableHash = other.m_VariableHash;
			this.m_SortedHash = new List<int>(other.m_SortedHash);
			this.m_UnsortedHash = new List<int>(other.m_UnsortedHash);
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x0005C3CC File Offset: 0x0005A5CC
		public bool TryFindVariable(string name, out StyleVariable v)
		{
			for (int i = this.m_Variables.Count - 1; i >= 0; i--)
			{
				bool flag = this.m_Variables[i].name == name;
				if (flag)
				{
					v = this.m_Variables[i];
					return true;
				}
			}
			v = default(StyleVariable);
			return false;
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x0005C43C File Offset: 0x0005A63C
		public int GetVariableHash()
		{
			return this.m_VariableHash;
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x0005C460 File Offset: 0x0005A660
		[CompilerGenerated]
		internal static int <Add>g__ComputeOrderSensitiveHash|7_0(int index, ref StyleVariableContext.<>c__DisplayClass7_0 A_1)
		{
			return (index + 1) * A_1.hash;
		}

		// Token: 0x04000ABB RID: 2747
		public static readonly StyleVariableContext none = new StyleVariableContext();

		// Token: 0x04000ABC RID: 2748
		private int m_VariableHash;

		// Token: 0x04000ABD RID: 2749
		private List<StyleVariable> m_Variables;

		// Token: 0x04000ABE RID: 2750
		private List<int> m_SortedHash;

		// Token: 0x04000ABF RID: 2751
		private List<int> m_UnsortedHash;
	}
}
