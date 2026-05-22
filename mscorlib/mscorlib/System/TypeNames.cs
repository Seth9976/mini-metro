using System;

namespace System
{
	// Token: 0x020001DA RID: 474
	internal class TypeNames
	{
		// Token: 0x06001236 RID: 4662 RVA: 0x0004B2F7 File Offset: 0x000494F7
		internal static TypeName FromDisplay(string displayName)
		{
			return new TypeNames.Display(displayName);
		}

		// Token: 0x020001DB RID: 475
		internal abstract class ATypeName : TypeName, IEquatable<TypeName>
		{
			// Token: 0x170001D4 RID: 468
			// (get) Token: 0x06001237 RID: 4663
			public abstract string DisplayName { get; }

			// Token: 0x06001238 RID: 4664
			public abstract TypeName NestedName(TypeIdentifier innerName);

			// Token: 0x06001239 RID: 4665 RVA: 0x0004B2FF File Offset: 0x000494FF
			public bool Equals(TypeName other)
			{
				return other != null && this.DisplayName == other.DisplayName;
			}

			// Token: 0x0600123A RID: 4666 RVA: 0x0004B317 File Offset: 0x00049517
			public override int GetHashCode()
			{
				return this.DisplayName.GetHashCode();
			}

			// Token: 0x0600123B RID: 4667 RVA: 0x0004B324 File Offset: 0x00049524
			public override bool Equals(object other)
			{
				return this.Equals(other as TypeName);
			}
		}

		// Token: 0x020001DC RID: 476
		private class Display : TypeNames.ATypeName
		{
			// Token: 0x0600123D RID: 4669 RVA: 0x0004B332 File Offset: 0x00049532
			internal Display(string displayName)
			{
				this.displayName = displayName;
			}

			// Token: 0x170001D5 RID: 469
			// (get) Token: 0x0600123E RID: 4670 RVA: 0x0004B341 File Offset: 0x00049541
			public override string DisplayName
			{
				get
				{
					return this.displayName;
				}
			}

			// Token: 0x0600123F RID: 4671 RVA: 0x0004B349 File Offset: 0x00049549
			public override TypeName NestedName(TypeIdentifier innerName)
			{
				return new TypeNames.Display(this.DisplayName + "+" + innerName.DisplayName);
			}

			// Token: 0x04000980 RID: 2432
			private string displayName;
		}
	}
}
