using System;

namespace System.Net.Cache
{
	// Token: 0x020005B5 RID: 1461
	internal class RequestCacheBinding
	{
		// Token: 0x060026EC RID: 9964 RVA: 0x0009996F File Offset: 0x00097B6F
		internal RequestCacheBinding(RequestCache requestCache, RequestCacheValidator cacheValidator, RequestCachePolicy policy)
		{
			this.m_RequestCache = requestCache;
			this.m_CacheValidator = cacheValidator;
			this.m_Policy = policy;
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x060026ED RID: 9965 RVA: 0x0009998C File Offset: 0x00097B8C
		internal RequestCache Cache
		{
			get
			{
				return this.m_RequestCache;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x060026EE RID: 9966 RVA: 0x00099994 File Offset: 0x00097B94
		internal RequestCacheValidator Validator
		{
			get
			{
				return this.m_CacheValidator;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x060026EF RID: 9967 RVA: 0x0009999C File Offset: 0x00097B9C
		internal RequestCachePolicy Policy
		{
			get
			{
				return this.m_Policy;
			}
		}

		// Token: 0x040018F7 RID: 6391
		private RequestCache m_RequestCache;

		// Token: 0x040018F8 RID: 6392
		private RequestCacheValidator m_CacheValidator;

		// Token: 0x040018F9 RID: 6393
		private RequestCachePolicy m_Policy;
	}
}
