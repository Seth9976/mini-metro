using System;
using System.Security.Cryptography;
using System.Text;

namespace System.Net
{
	// Token: 0x020004F9 RID: 1273
	internal class DigestSession
	{
		// Token: 0x06002106 RID: 8454 RVA: 0x00084161 File Offset: 0x00082361
		public DigestSession()
		{
			this._nc = 1;
			this.lastUse = DateTime.UtcNow;
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06002107 RID: 8455 RVA: 0x0008417B File Offset: 0x0008237B
		public string Algorithm
		{
			get
			{
				return this.parser.Algorithm;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x00084188 File Offset: 0x00082388
		public string Realm
		{
			get
			{
				return this.parser.Realm;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06002109 RID: 8457 RVA: 0x00084195 File Offset: 0x00082395
		public string Nonce
		{
			get
			{
				return this.parser.Nonce;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x000841A2 File Offset: 0x000823A2
		public string Opaque
		{
			get
			{
				return this.parser.Opaque;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x0600210B RID: 8459 RVA: 0x000841AF File Offset: 0x000823AF
		public string QOP
		{
			get
			{
				return this.parser.QOP;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x000841BC File Offset: 0x000823BC
		public string CNonce
		{
			get
			{
				if (this._cnonce == null)
				{
					byte[] array = new byte[15];
					DigestSession.rng.GetBytes(array);
					this._cnonce = Convert.ToBase64String(array);
					Array.Clear(array, 0, array.Length);
				}
				return this._cnonce;
			}
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x00084200 File Offset: 0x00082400
		public bool Parse(string challenge)
		{
			this.parser = new DigestHeaderParser(challenge);
			if (!this.parser.Parse())
			{
				return false;
			}
			if (this.parser.Algorithm == null || this.parser.Algorithm.ToUpper().StartsWith("MD5"))
			{
				this.hash = MD5.Create();
			}
			return true;
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x00084260 File Offset: 0x00082460
		private string HashToHexString(string toBeHashed)
		{
			if (this.hash == null)
			{
				return null;
			}
			this.hash.Initialize();
			byte[] array = this.hash.ComputeHash(Encoding.ASCII.GetBytes(toBeHashed));
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in array)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x000842CC File Offset: 0x000824CC
		private string HA1(string username, string password)
		{
			string text = string.Format("{0}:{1}:{2}", username, this.Realm, password);
			if (this.Algorithm != null && this.Algorithm.ToLower() == "md5-sess")
			{
				text = string.Format("{0}:{1}:{2}", this.HashToHexString(text), this.Nonce, this.CNonce);
			}
			return this.HashToHexString(text);
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x00084330 File Offset: 0x00082530
		private string HA2(HttpWebRequest webRequest)
		{
			string text = string.Format("{0}:{1}", webRequest.Method, webRequest.RequestUri.PathAndQuery);
			this.QOP == "auth-int";
			return this.HashToHexString(text);
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x00084374 File Offset: 0x00082574
		private string Response(string username, string password, HttpWebRequest webRequest)
		{
			string text = string.Format("{0}:{1}:", this.HA1(username, password), this.Nonce);
			if (this.QOP != null)
			{
				text += string.Format("{0}:{1}:{2}:", this._nc.ToString("X8"), this.CNonce, this.QOP);
			}
			text += this.HA2(webRequest);
			return this.HashToHexString(text);
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x000843E4 File Offset: 0x000825E4
		public Authorization Authenticate(WebRequest webRequest, ICredentials credentials)
		{
			if (this.parser == null)
			{
				throw new InvalidOperationException();
			}
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			if (httpWebRequest == null)
			{
				return null;
			}
			this.lastUse = DateTime.UtcNow;
			NetworkCredential credential = credentials.GetCredential(httpWebRequest.RequestUri, "digest");
			if (credential == null)
			{
				return null;
			}
			string userName = credential.UserName;
			if (userName == null || userName == "")
			{
				return null;
			}
			string password = credential.Password;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("Digest username=\"{0}\", ", userName);
			stringBuilder.AppendFormat("realm=\"{0}\", ", this.Realm);
			stringBuilder.AppendFormat("nonce=\"{0}\", ", this.Nonce);
			stringBuilder.AppendFormat("uri=\"{0}\", ", httpWebRequest.Address.PathAndQuery);
			if (this.Algorithm != null)
			{
				stringBuilder.AppendFormat("algorithm=\"{0}\", ", this.Algorithm);
			}
			stringBuilder.AppendFormat("response=\"{0}\", ", this.Response(userName, password, httpWebRequest));
			if (this.QOP != null)
			{
				stringBuilder.AppendFormat("qop=\"{0}\", ", this.QOP);
			}
			lock (this)
			{
				if (this.QOP != null)
				{
					stringBuilder.AppendFormat("nc={0:X8}, ", this._nc);
					this._nc++;
				}
			}
			if (this.CNonce != null)
			{
				stringBuilder.AppendFormat("cnonce=\"{0}\", ", this.CNonce);
			}
			if (this.Opaque != null)
			{
				stringBuilder.AppendFormat("opaque=\"{0}\", ", this.Opaque);
			}
			stringBuilder.Length -= 2;
			return new Authorization(stringBuilder.ToString());
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06002113 RID: 8467 RVA: 0x00084598 File Offset: 0x00082798
		public DateTime LastUse
		{
			get
			{
				return this.lastUse;
			}
		}

		// Token: 0x04001513 RID: 5395
		private static RandomNumberGenerator rng = RandomNumberGenerator.Create();

		// Token: 0x04001514 RID: 5396
		private DateTime lastUse;

		// Token: 0x04001515 RID: 5397
		private int _nc;

		// Token: 0x04001516 RID: 5398
		private HashAlgorithm hash;

		// Token: 0x04001517 RID: 5399
		private DigestHeaderParser parser;

		// Token: 0x04001518 RID: 5400
		private string _cnonce;
	}
}
