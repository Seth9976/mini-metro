using System;
using System.IO;

namespace Mono.Security.X509
{
	// Token: 0x02000027 RID: 39
	public class X509Stores
	{
		// Token: 0x0600019C RID: 412 RVA: 0x0000B6A7 File Offset: 0x000098A7
		internal X509Stores(string path, bool newFormat)
		{
			this._storePath = path;
			this._newFormat = newFormat;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000B6C0 File Offset: 0x000098C0
		public X509Store Personal
		{
			get
			{
				if (this._personal == null)
				{
					string text = Path.Combine(this._storePath, "My");
					this._personal = new X509Store(text, false, false);
				}
				return this._personal;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000B6FC File Offset: 0x000098FC
		public X509Store OtherPeople
		{
			get
			{
				if (this._other == null)
				{
					string text = Path.Combine(this._storePath, "AddressBook");
					this._other = new X509Store(text, false, false);
				}
				return this._other;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000B738 File Offset: 0x00009938
		public X509Store IntermediateCA
		{
			get
			{
				if (this._intermediate == null)
				{
					string text = Path.Combine(this._storePath, "CA");
					this._intermediate = new X509Store(text, true, this._newFormat);
				}
				return this._intermediate;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000B778 File Offset: 0x00009978
		public X509Store TrustedRoot
		{
			get
			{
				if (this._trusted == null)
				{
					string text = Path.Combine(this._storePath, "Trust");
					this._trusted = new X509Store(text, true, this._newFormat);
				}
				return this._trusted;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000B7B8 File Offset: 0x000099B8
		public X509Store Untrusted
		{
			get
			{
				if (this._untrusted == null)
				{
					string text = Path.Combine(this._storePath, "Disallowed");
					this._untrusted = new X509Store(text, false, this._newFormat);
				}
				return this._untrusted;
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000B7F8 File Offset: 0x000099F8
		public void Clear()
		{
			if (this._personal != null)
			{
				this._personal.Clear();
			}
			this._personal = null;
			if (this._other != null)
			{
				this._other.Clear();
			}
			this._other = null;
			if (this._intermediate != null)
			{
				this._intermediate.Clear();
			}
			this._intermediate = null;
			if (this._trusted != null)
			{
				this._trusted.Clear();
			}
			this._trusted = null;
			if (this._untrusted != null)
			{
				this._untrusted.Clear();
			}
			this._untrusted = null;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000B888 File Offset: 0x00009A88
		public X509Store Open(string storeName, bool create)
		{
			if (storeName == null)
			{
				throw new ArgumentNullException("storeName");
			}
			string text = Path.Combine(this._storePath, storeName);
			if (!create && !Directory.Exists(text))
			{
				return null;
			}
			return new X509Store(text, true, false);
		}

		// Token: 0x040000BE RID: 190
		private string _storePath;

		// Token: 0x040000BF RID: 191
		private bool _newFormat;

		// Token: 0x040000C0 RID: 192
		private X509Store _personal;

		// Token: 0x040000C1 RID: 193
		private X509Store _other;

		// Token: 0x040000C2 RID: 194
		private X509Store _intermediate;

		// Token: 0x040000C3 RID: 195
		private X509Store _trusted;

		// Token: 0x040000C4 RID: 196
		private X509Store _untrusted;

		// Token: 0x02000028 RID: 40
		public class Names
		{
			// Token: 0x040000C5 RID: 197
			public const string Personal = "My";

			// Token: 0x040000C6 RID: 198
			public const string OtherPeople = "AddressBook";

			// Token: 0x040000C7 RID: 199
			public const string IntermediateCA = "CA";

			// Token: 0x040000C8 RID: 200
			public const string TrustedRoot = "Trust";

			// Token: 0x040000C9 RID: 201
			public const string Untrusted = "Disallowed";
		}
	}
}
