using System;
using System.Globalization;
using System.Reflection;

namespace System.Net
{
	// Token: 0x02000473 RID: 1139
	internal class WebRequestPrefixElement
	{
		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x0007571C File Offset: 0x0007391C
		// (set) Token: 0x06001D6B RID: 7531 RVA: 0x0007579C File Offset: 0x0007399C
		public IWebRequestCreate Creator
		{
			get
			{
				if (this.creator == null && this.creatorType != null)
				{
					lock (this)
					{
						if (this.creator == null)
						{
							this.creator = (IWebRequestCreate)Activator.CreateInstance(this.creatorType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new object[0], CultureInfo.InvariantCulture);
						}
					}
				}
				return this.creator;
			}
			set
			{
				this.creator = value;
			}
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x000757A8 File Offset: 0x000739A8
		public WebRequestPrefixElement(string P, Type creatorType)
		{
			if (!typeof(IWebRequestCreate).IsAssignableFrom(creatorType))
			{
				throw new InvalidCastException(SR.GetString("Invalid cast from {0} to {1}.", new object[] { creatorType.AssemblyQualifiedName, "IWebRequestCreate" }));
			}
			this.Prefix = P;
			this.creatorType = creatorType;
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x00075802 File Offset: 0x00073A02
		public WebRequestPrefixElement(string P, IWebRequestCreate C)
		{
			this.Prefix = P;
			this.Creator = C;
		}

		// Token: 0x0400124D RID: 4685
		public string Prefix;

		// Token: 0x0400124E RID: 4686
		internal IWebRequestCreate creator;

		// Token: 0x0400124F RID: 4687
		internal Type creatorType;
	}
}
