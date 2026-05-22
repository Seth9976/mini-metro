using System;
using Unity.Properties.Internal;

namespace Unity.Properties
{
	// Token: 0x02000020 RID: 32
	public abstract class PropertyBag<TContainer> : IPropertyBag<TContainer>, IPropertyBag, IPropertyBagRegister, IConstructor<TContainer>, IConstructor
	{
		// Token: 0x0600004C RID: 76 RVA: 0x000027D8 File Offset: 0x000009D8
		static PropertyBag()
		{
			bool flag = !TypeTraits.IsContainer(typeof(TContainer));
			if (flag)
			{
				throw new InvalidOperationException(string.Format("Failed to create a property bag for Type=[{0}]. The type is not a valid container type.", typeof(TContainer)));
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002817 File Offset: 0x00000A17
		void IPropertyBagRegister.Register()
		{
			PropertyBagStore.AddPropertyBag<TContainer>(this);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002824 File Offset: 0x00000A24
		public void Accept(ITypeVisitor visitor)
		{
			bool flag = visitor == null;
			if (flag)
			{
				throw new ArgumentNullException("visitor");
			}
			visitor.Visit<TContainer>();
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004F RID: 79 RVA: 0x0000284D File Offset: 0x00000A4D
		InstantiationKind IConstructor.InstantiationKind
		{
			get
			{
				return this.InstantiationKind;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002858 File Offset: 0x00000A58
		TContainer IConstructor<TContainer>.Instantiate()
		{
			return this.Instantiate();
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002870 File Offset: 0x00000A70
		protected virtual InstantiationKind InstantiationKind { get; } = InstantiationKind.Activator;

		// Token: 0x06000052 RID: 82 RVA: 0x00002878 File Offset: 0x00000A78
		protected virtual TContainer Instantiate()
		{
			return default(TContainer);
		}
	}
}
