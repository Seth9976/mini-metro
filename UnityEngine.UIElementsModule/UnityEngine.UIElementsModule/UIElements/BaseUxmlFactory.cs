using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000355 RID: 853
	public abstract class BaseUxmlFactory<TCreatedType, TTraits> where TCreatedType : new() where TTraits : BaseUxmlTraits, new()
	{
		// Token: 0x06001792 RID: 6034 RVA: 0x00063A09 File Offset: 0x00061C09
		protected BaseUxmlFactory()
		{
			this.m_Traits = new TTraits();
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001793 RID: 6035 RVA: 0x00063A20 File Offset: 0x00061C20
		public virtual string uxmlName
		{
			get
			{
				return typeof(TCreatedType).Name;
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x00063A44 File Offset: 0x00061C44
		public virtual string uxmlNamespace
		{
			get
			{
				return typeof(TCreatedType).Namespace ?? string.Empty;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001795 RID: 6037 RVA: 0x00063A70 File Offset: 0x00061C70
		public virtual string uxmlQualifiedName
		{
			get
			{
				return typeof(TCreatedType).FullName;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001796 RID: 6038 RVA: 0x00063A91 File Offset: 0x00061C91
		public virtual Type uxmlType
		{
			get
			{
				return typeof(TCreatedType);
			}
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x00063AA0 File Offset: 0x00061CA0
		public virtual bool AcceptsAttributeBag(IUxmlAttributes bag, CreationContext cc)
		{
			return true;
		}

		// Token: 0x04000B8C RID: 2956
		internal TTraits m_Traits;
	}
}
