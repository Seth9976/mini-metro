using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	/// <summary>Stores sink provider data for sink providers.</summary>
	// Token: 0x02000469 RID: 1129
	[ComVisible(true)]
	public class SinkProviderData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Channels.SinkProviderData" /> class.</summary>
		/// <param name="name">The name of the sink provider that the data in the current <see cref="T:System.Runtime.Remoting.Channels.SinkProviderData" /> object is associated with. </param>
		// Token: 0x06002519 RID: 9497 RVA: 0x00095AC1 File Offset: 0x00093CC1
		public SinkProviderData(string name)
		{
			this.sinkName = name;
			this.children = new ArrayList();
			this.properties = new Hashtable();
		}

		/// <summary>Gets a list of the child <see cref="T:System.Runtime.Remoting.Channels.SinkProviderData" /> nodes.</summary>
		/// <returns>A <see cref="T:System.Collections.IList" /> of the child <see cref="T:System.Runtime.Remoting.Channels.SinkProviderData" /> nodes.</returns>
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x0600251A RID: 9498 RVA: 0x00095AE6 File Offset: 0x00093CE6
		public IList Children
		{
			get
			{
				return this.children;
			}
		}

		/// <summary>Gets a dictionary through which properties on the sink provider can be accessed.</summary>
		/// <returns>A dictionary through which properties on the sink provider can be accessed.</returns>
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x0600251B RID: 9499 RVA: 0x00095AEE File Offset: 0x00093CEE
		public IDictionary Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x0400128B RID: 4747
		private string sinkName;

		// Token: 0x0400128C RID: 4748
		private ArrayList children;

		// Token: 0x0400128D RID: 4749
		private Hashtable properties;
	}
}
