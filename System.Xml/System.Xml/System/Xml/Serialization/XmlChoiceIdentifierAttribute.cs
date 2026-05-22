using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the member can be further detected by using an enumeration.</summary>
	// Token: 0x02000152 RID: 338
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = false)]
	public class XmlChoiceIdentifierAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlChoiceIdentifierAttribute" /> class.</summary>
		// Token: 0x060010BF RID: 4287 RVA: 0x00043937 File Offset: 0x00041B37
		public XmlChoiceIdentifierAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlChoiceIdentifierAttribute" /> class.</summary>
		/// <param name="name">The member name that returns the enumeration used to detect a choice. </param>
		// Token: 0x060010C0 RID: 4288 RVA: 0x0004B47D File Offset: 0x0004967D
		public XmlChoiceIdentifierAttribute(string name)
		{
			this.name = name;
		}

		/// <summary>Gets or sets the name of the field that returns the enumeration to use when detecting types.</summary>
		/// <returns>The name of a field that returns an enumeration.</returns>
		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0004B48C File Offset: 0x0004968C
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x0004B4A2 File Offset: 0x000496A2
		public string MemberName
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0004B4AB File Offset: 0x000496AB
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x0004B4B3 File Offset: 0x000496B3
		internal MemberInfo MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
			set
			{
				this.memberInfo = value;
			}
		}

		// Token: 0x04000703 RID: 1795
		private string name;

		// Token: 0x04000704 RID: 1796
		private MemberInfo memberInfo;
	}
}
