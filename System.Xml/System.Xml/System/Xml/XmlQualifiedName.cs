using System;
using System.Reflection;

namespace System.Xml
{
	/// <summary>Represents an XML qualified name.</summary>
	// Token: 0x020000DB RID: 219
	[Serializable]
	public class XmlQualifiedName
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlQualifiedName" /> class.</summary>
		// Token: 0x06000C14 RID: 3092 RVA: 0x00036EB2 File Offset: 0x000350B2
		public XmlQualifiedName()
			: this(string.Empty, string.Empty)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlQualifiedName" /> class with the specified name.</summary>
		/// <param name="name">The local name to use as the name of the <see cref="T:System.Xml.XmlQualifiedName" /> object. </param>
		// Token: 0x06000C15 RID: 3093 RVA: 0x00036EC4 File Offset: 0x000350C4
		public XmlQualifiedName(string name)
			: this(name, string.Empty)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlQualifiedName" /> class with the specified name and namespace.</summary>
		/// <param name="name">The local name to use as the name of the <see cref="T:System.Xml.XmlQualifiedName" /> object. </param>
		/// <param name="ns">The namespace for the <see cref="T:System.Xml.XmlQualifiedName" /> object. </param>
		// Token: 0x06000C16 RID: 3094 RVA: 0x00036ED2 File Offset: 0x000350D2
		public XmlQualifiedName(string name, string ns)
		{
			this.ns = ((ns == null) ? string.Empty : ns);
			this.name = ((name == null) ? string.Empty : name);
		}

		/// <summary>Gets a string representation of the namespace of the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <returns>A string representation of the namespace or String.Empty if a namespace is not defined for the object.</returns>
		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x00036EFC File Offset: 0x000350FC
		public string Namespace
		{
			get
			{
				return this.ns;
			}
		}

		/// <summary>Gets a string representation of the qualified name of the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <returns>A string representation of the qualified name or String.Empty if a name is not defined for the object.</returns>
		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x00036F04 File Offset: 0x00035104
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Returns the hash code for the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <returns>A hash code for this object.</returns>
		// Token: 0x06000C19 RID: 3097 RVA: 0x00036F0C File Offset: 0x0003510C
		public override int GetHashCode()
		{
			if (this.hash == 0)
			{
				if (XmlQualifiedName.hashCodeDelegate == null)
				{
					XmlQualifiedName.hashCodeDelegate = XmlQualifiedName.GetHashCodeDelegate();
				}
				this.hash = XmlQualifiedName.hashCodeDelegate(this.Name, this.Name.Length, 0L);
			}
			return this.hash;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Xml.XmlQualifiedName" /> is empty.</summary>
		/// <returns>true if name and namespace are empty strings; otherwise, false.</returns>
		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x00036F5B File Offset: 0x0003515B
		public bool IsEmpty
		{
			get
			{
				return this.Name.Length == 0 && this.Namespace.Length == 0;
			}
		}

		/// <summary>Returns the string value of the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <returns>The string value of the <see cref="T:System.Xml.XmlQualifiedName" /> in the format of namespace:localname. If the object does not have a namespace defined, this method returns just the local name.</returns>
		// Token: 0x06000C1B RID: 3099 RVA: 0x00036F7A File Offset: 0x0003517A
		public override string ToString()
		{
			if (this.Namespace.Length != 0)
			{
				return this.Namespace + ":" + this.Name;
			}
			return this.Name;
		}

		/// <summary>Determines whether the specified <see cref="T:System.Xml.XmlQualifiedName" /> object is equal to the current <see cref="T:System.Xml.XmlQualifiedName" /> object. </summary>
		/// <returns>true if the two are the same instance object; otherwise, false.</returns>
		/// <param name="other">The <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		// Token: 0x06000C1C RID: 3100 RVA: 0x00036FA8 File Offset: 0x000351A8
		public override bool Equals(object other)
		{
			if (this == other)
			{
				return true;
			}
			XmlQualifiedName xmlQualifiedName = other as XmlQualifiedName;
			return xmlQualifiedName != null && this.Name == xmlQualifiedName.Name && this.Namespace == xmlQualifiedName.Namespace;
		}

		/// <summary>Compares two <see cref="T:System.Xml.XmlQualifiedName" /> objects.</summary>
		/// <returns>true if the two objects have the same name and namespace values; otherwise, false.</returns>
		/// <param name="a">An <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		/// <param name="b">An <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		// Token: 0x06000C1D RID: 3101 RVA: 0x00036FF3 File Offset: 0x000351F3
		public static bool operator ==(XmlQualifiedName a, XmlQualifiedName b)
		{
			return a == b || (a != null && b != null && a.Name == b.Name && a.Namespace == b.Namespace);
		}

		/// <summary>Compares two <see cref="T:System.Xml.XmlQualifiedName" /> objects.</summary>
		/// <returns>true if the name and namespace values for the two objects differ; otherwise, false.</returns>
		/// <param name="a">An <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		/// <param name="b">An <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		// Token: 0x06000C1E RID: 3102 RVA: 0x00037029 File Offset: 0x00035229
		public static bool operator !=(XmlQualifiedName a, XmlQualifiedName b)
		{
			return !(a == b);
		}

		/// <summary>Returns the string value of the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <returns>The string value of the <see cref="T:System.Xml.XmlQualifiedName" /> in the format of namespace:localname. If the object does not have a namespace defined, this method returns just the local name.</returns>
		/// <param name="name">The name of the object. </param>
		/// <param name="ns">The namespace of the object. </param>
		// Token: 0x06000C1F RID: 3103 RVA: 0x00037035 File Offset: 0x00035235
		public static string ToString(string name, string ns)
		{
			if (ns != null && ns.Length != 0)
			{
				return ns + ":" + name;
			}
			return name;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00037050 File Offset: 0x00035250
		private static XmlQualifiedName.HashCodeOfStringDelegate GetHashCodeDelegate()
		{
			if (!XmlQualifiedName.IsRandomizedHashingDisabled())
			{
				MethodInfo method = typeof(string).GetMethod("InternalMarvin32HashString", BindingFlags.Static | BindingFlags.NonPublic);
				if (method != null)
				{
					return (XmlQualifiedName.HashCodeOfStringDelegate)Delegate.CreateDelegate(typeof(XmlQualifiedName.HashCodeOfStringDelegate), method);
				}
			}
			return new XmlQualifiedName.HashCodeOfStringDelegate(XmlQualifiedName.GetHashCodeOfString);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00004CFD File Offset: 0x00002EFD
		private static bool IsRandomizedHashingDisabled()
		{
			return false;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x000370A6 File Offset: 0x000352A6
		private static int GetHashCodeOfString(string s, int length, long additionalEntropy)
		{
			return s.GetHashCode();
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x000370AE File Offset: 0x000352AE
		internal void Init(string name, string ns)
		{
			this.name = name;
			this.ns = ns;
			this.hash = 0;
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x000370C5 File Offset: 0x000352C5
		internal void SetNamespace(string ns)
		{
			this.ns = ns;
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x000370CE File Offset: 0x000352CE
		internal void Verify()
		{
			XmlConvert.VerifyNCName(this.name);
			if (this.ns.Length != 0)
			{
				XmlConvert.ToUri(this.ns);
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000370F5 File Offset: 0x000352F5
		internal void Atomize(XmlNameTable nameTable)
		{
			this.name = nameTable.Add(this.name);
			this.ns = nameTable.Add(this.ns);
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0003711C File Offset: 0x0003531C
		internal static XmlQualifiedName Parse(string s, IXmlNamespaceResolver nsmgr, out string prefix)
		{
			string text;
			ValidateNames.ParseQNameThrow(s, out prefix, out text);
			string text2 = nsmgr.LookupNamespace(prefix);
			if (text2 == null)
			{
				if (prefix.Length != 0)
				{
					throw new XmlException("'{0}' is an undeclared prefix.", prefix);
				}
				text2 = string.Empty;
			}
			return new XmlQualifiedName(text, text2);
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00037161 File Offset: 0x00035361
		internal XmlQualifiedName Clone()
		{
			return (XmlQualifiedName)base.MemberwiseClone();
		}

		// Token: 0x0400051E RID: 1310
		private static XmlQualifiedName.HashCodeOfStringDelegate hashCodeDelegate = null;

		// Token: 0x0400051F RID: 1311
		private string name;

		// Token: 0x04000520 RID: 1312
		private string ns;

		// Token: 0x04000521 RID: 1313
		[NonSerialized]
		private int hash;

		/// <summary>Provides an empty <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		// Token: 0x04000522 RID: 1314
		public static readonly XmlQualifiedName Empty = new XmlQualifiedName(string.Empty);

		// Token: 0x020000DC RID: 220
		// (Invoke) Token: 0x06000C2B RID: 3115
		private delegate int HashCodeOfStringDelegate(string s, int sLen, long additionalEntropy);
	}
}
