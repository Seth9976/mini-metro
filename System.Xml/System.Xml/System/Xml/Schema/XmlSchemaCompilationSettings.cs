using System;

namespace System.Xml.Schema
{
	/// <summary>Provides schema compilation options for the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> class This class cannot be inherited.</summary>
	// Token: 0x02000264 RID: 612
	public sealed class XmlSchemaCompilationSettings
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaCompilationSettings" /> class. </summary>
		// Token: 0x06001CE3 RID: 7395 RVA: 0x000A5097 File Offset: 0x000A3297
		public XmlSchemaCompilationSettings()
		{
			this.enableUpaCheck = true;
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> should check for Unique Particle Attribution (UPA) violations.</summary>
		/// <returns>true if the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> should check for Unique Particle Attribution (UPA) violations; otherwise, false. The default is true.</returns>
		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x000A50A6 File Offset: 0x000A32A6
		public bool EnableUpaCheck
		{
			get
			{
				return this.enableUpaCheck;
			}
		}

		// Token: 0x04000CA0 RID: 3232
		private bool enableUpaCheck;
	}
}
