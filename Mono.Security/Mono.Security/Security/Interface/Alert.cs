using System;

namespace Mono.Security.Interface
{
	// Token: 0x0200004C RID: 76
	public class Alert
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000D7BC File Offset: 0x0000B9BC
		public AlertLevel Level
		{
			get
			{
				return this.level;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000D7C4 File Offset: 0x0000B9C4
		public AlertDescription Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000D7CC File Offset: 0x0000B9CC
		public Alert(AlertDescription description)
		{
			this.description = description;
			this.inferAlertLevel();
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000D7E4 File Offset: 0x0000B9E4
		private void inferAlertLevel()
		{
			AlertDescription alertDescription = this.description;
			if (alertDescription <= AlertDescription.ExportRestriction)
			{
				if (alertDescription <= AlertDescription.UnexpectedMessage)
				{
					if (alertDescription != AlertDescription.CloseNotify)
					{
						if (alertDescription != AlertDescription.UnexpectedMessage)
						{
							goto IL_00C5;
						}
						goto IL_00C5;
					}
				}
				else
				{
					if (alertDescription - AlertDescription.BadRecordMAC <= 2)
					{
						goto IL_00C5;
					}
					switch (alertDescription)
					{
					case AlertDescription.DecompressionFailure:
					case (AlertDescription)31:
					case (AlertDescription)32:
					case (AlertDescription)33:
					case (AlertDescription)34:
					case (AlertDescription)35:
					case (AlertDescription)36:
					case (AlertDescription)37:
					case (AlertDescription)38:
					case (AlertDescription)39:
					case AlertDescription.HandshakeFailure:
					case AlertDescription.NoCertificate_RESERVED:
					case AlertDescription.BadCertificate:
					case AlertDescription.UnsupportedCertificate:
					case AlertDescription.CertificateRevoked:
					case AlertDescription.CertificateExpired:
					case AlertDescription.CertificateUnknown:
					case AlertDescription.IlegalParameter:
					case AlertDescription.UnknownCA:
					case AlertDescription.AccessDenied:
					case AlertDescription.DecodeError:
					case AlertDescription.DecryptError:
						goto IL_00C5;
					default:
						if (alertDescription != AlertDescription.ExportRestriction)
						{
							goto IL_00C5;
						}
						goto IL_00C5;
					}
				}
			}
			else if (alertDescription <= AlertDescription.InternalError)
			{
				if (alertDescription - AlertDescription.ProtocolVersion > 1 && alertDescription != AlertDescription.InternalError)
				{
					goto IL_00C5;
				}
				goto IL_00C5;
			}
			else if (alertDescription != AlertDescription.UserCancelled && alertDescription != AlertDescription.NoRenegotiation)
			{
				if (alertDescription != AlertDescription.UnsupportedExtension)
				{
					goto IL_00C5;
				}
				goto IL_00C5;
			}
			this.level = AlertLevel.Warning;
			return;
			IL_00C5:
			this.level = AlertLevel.Fatal;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000D8BD File Offset: 0x0000BABD
		public override string ToString()
		{
			return string.Format("[Alert: {0}:{1}]", this.Level, this.Description);
		}

		// Token: 0x04000125 RID: 293
		private AlertLevel level;

		// Token: 0x04000126 RID: 294
		private AlertDescription description;
	}
}
