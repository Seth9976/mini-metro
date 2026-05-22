using System;

namespace System
{
	// Token: 0x020001DD RID: 477
	internal class TypeIdentifiers
	{
		// Token: 0x06001240 RID: 4672 RVA: 0x0004B366 File Offset: 0x00049566
		internal static TypeIdentifier FromDisplay(string displayName)
		{
			return new TypeIdentifiers.Display(displayName);
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x0004B36E File Offset: 0x0004956E
		internal static TypeIdentifier FromInternal(string internalName)
		{
			return new TypeIdentifiers.Internal(internalName);
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x0004B376 File Offset: 0x00049576
		internal static TypeIdentifier FromInternal(string internalNameSpace, TypeIdentifier typeName)
		{
			return new TypeIdentifiers.Internal(internalNameSpace, typeName);
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x0004B37F File Offset: 0x0004957F
		internal static TypeIdentifier WithoutEscape(string simpleName)
		{
			return new TypeIdentifiers.NoEscape(simpleName);
		}

		// Token: 0x020001DE RID: 478
		private class Display : TypeNames.ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName>
		{
			// Token: 0x06001244 RID: 4676 RVA: 0x0004B387 File Offset: 0x00049587
			internal Display(string displayName)
			{
				this.displayName = displayName;
				this.internal_name = null;
			}

			// Token: 0x170001D6 RID: 470
			// (get) Token: 0x06001245 RID: 4677 RVA: 0x0004B39D File Offset: 0x0004959D
			public override string DisplayName
			{
				get
				{
					return this.displayName;
				}
			}

			// Token: 0x170001D7 RID: 471
			// (get) Token: 0x06001246 RID: 4678 RVA: 0x0004B3A5 File Offset: 0x000495A5
			public string InternalName
			{
				get
				{
					if (this.internal_name == null)
					{
						this.internal_name = this.GetInternalName();
					}
					return this.internal_name;
				}
			}

			// Token: 0x06001247 RID: 4679 RVA: 0x0004B3C1 File Offset: 0x000495C1
			private string GetInternalName()
			{
				return TypeSpec.UnescapeInternalName(this.displayName);
			}

			// Token: 0x06001248 RID: 4680 RVA: 0x0004B3CE File Offset: 0x000495CE
			public override TypeName NestedName(TypeIdentifier innerName)
			{
				return TypeNames.FromDisplay(this.DisplayName + "+" + innerName.DisplayName);
			}

			// Token: 0x04000981 RID: 2433
			private string displayName;

			// Token: 0x04000982 RID: 2434
			private string internal_name;
		}

		// Token: 0x020001DF RID: 479
		private class Internal : TypeNames.ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName>
		{
			// Token: 0x06001249 RID: 4681 RVA: 0x0004B3EB File Offset: 0x000495EB
			internal Internal(string internalName)
			{
				this.internalName = internalName;
				this.display_name = null;
			}

			// Token: 0x0600124A RID: 4682 RVA: 0x0004B401 File Offset: 0x00049601
			internal Internal(string nameSpaceInternal, TypeIdentifier typeName)
			{
				this.internalName = nameSpaceInternal + "." + typeName.InternalName;
				this.display_name = null;
			}

			// Token: 0x170001D8 RID: 472
			// (get) Token: 0x0600124B RID: 4683 RVA: 0x0004B427 File Offset: 0x00049627
			public override string DisplayName
			{
				get
				{
					if (this.display_name == null)
					{
						this.display_name = this.GetDisplayName();
					}
					return this.display_name;
				}
			}

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x0600124C RID: 4684 RVA: 0x0004B443 File Offset: 0x00049643
			public string InternalName
			{
				get
				{
					return this.internalName;
				}
			}

			// Token: 0x0600124D RID: 4685 RVA: 0x0004B44B File Offset: 0x0004964B
			private string GetDisplayName()
			{
				return TypeSpec.EscapeDisplayName(this.internalName);
			}

			// Token: 0x0600124E RID: 4686 RVA: 0x0004B3CE File Offset: 0x000495CE
			public override TypeName NestedName(TypeIdentifier innerName)
			{
				return TypeNames.FromDisplay(this.DisplayName + "+" + innerName.DisplayName);
			}

			// Token: 0x04000983 RID: 2435
			private string internalName;

			// Token: 0x04000984 RID: 2436
			private string display_name;
		}

		// Token: 0x020001E0 RID: 480
		private class NoEscape : TypeNames.ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName>
		{
			// Token: 0x0600124F RID: 4687 RVA: 0x0004B458 File Offset: 0x00049658
			internal NoEscape(string simpleName)
			{
				this.simpleName = simpleName;
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x06001250 RID: 4688 RVA: 0x0004B467 File Offset: 0x00049667
			public override string DisplayName
			{
				get
				{
					return this.simpleName;
				}
			}

			// Token: 0x170001DB RID: 475
			// (get) Token: 0x06001251 RID: 4689 RVA: 0x0004B467 File Offset: 0x00049667
			public string InternalName
			{
				get
				{
					return this.simpleName;
				}
			}

			// Token: 0x06001252 RID: 4690 RVA: 0x0004B3CE File Offset: 0x000495CE
			public override TypeName NestedName(TypeIdentifier innerName)
			{
				return TypeNames.FromDisplay(this.DisplayName + "+" + innerName.DisplayName);
			}

			// Token: 0x04000985 RID: 2437
			private string simpleName;
		}
	}
}
