using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UI;
using UnityEngine;

// Token: 0x02000223 RID: 547
public class GeoFactory
{
	// Token: 0x060017E6 RID: 6118 RVA: 0x0009076C File Offset: 0x0008E96C
	public FGeoSprite GetSigilSprite(float size)
	{
		FBrush fbrush = new FSolidBrush(0.01f * size, -1f, -1f);
		FPath fpath = new FPath(false);
		fpath.AddPoint(new Vector2(-0.768019f, 0.173788f) * size);
		fpath.AddPoint(new Vector2(-0.741301f, 0.183112f) * size);
		fpath.AddPoint(new Vector2(-0.719153f, 0.194458f) * size);
		fpath.AddPoint(new Vector2(-0.701056f, 0.208145f) * size);
		fpath.AddPoint(new Vector2(-0.685049f, 0.222573f) * size);
		fpath.AddPoint(new Vector2(-0.670611f, 0.239504f) * size);
		fpath.AddPoint(new Vector2(-0.657223f, 0.259258f) * size);
		fpath.AddPoint(new Vector2(-0.644366f, 0.282155f) * size);
		fpath.AddPoint(new Vector2(-0.631519f, 0.308518f) * size);
		fpath.AddPoint(new Vector2(-0.631519f, -0.11013f) * size);
		fpath.AddPoint(new Vector2(-0.611813f, -0.085308f) * size);
		fpath.AddPoint(new Vector2(-0.58895f, -0.059889f) * size);
		fpath.AddPoint(new Vector2(-0.56262f, -0.03512f) * size);
		fpath.AddPoint(new Vector2(-0.548059f, -0.023369f) * size);
		fpath.AddPoint(new Vector2(-0.532515f, -0.012249f) * size);
		fpath.AddPoint(new Vector2(-0.515949f, -0.001915f) * size);
		fpath.AddPoint(new Vector2(-0.498324f, 0.007477f) * size);
		fpath.AddPoint(new Vector2(-0.479601f, 0.01577f) * size);
		fpath.AddPoint(new Vector2(-0.45974f, 0.02281f) * size);
		fpath.AddPoint(new Vector2(-0.438704f, 0.02844f) * size);
		fpath.AddPoint(new Vector2(-0.416453f, 0.032503f) * size);
		fpath.AddPoint(new Vector2(-0.392949f, 0.034845f) * size);
		fpath.AddPoint(new Vector2(-0.368153f, 0.03531f) * size);
		fpath.AddPoint(new Vector2(-0.341659f, 0.033608f) * size);
		fpath.AddPoint(new Vector2(-0.316735f, 0.030268f) * size);
		fpath.AddPoint(new Vector2(-0.293331f, 0.025427f) * size);
		fpath.AddPoint(new Vector2(-0.271395f, 0.019221f) * size);
		fpath.AddPoint(new Vector2(-0.250876f, 0.01179f) * size);
		fpath.AddPoint(new Vector2(-0.231723f, 0.00327f) * size);
		fpath.AddPoint(new Vector2(-0.213884f, -0.0062f) * size);
		fpath.AddPoint(new Vector2(-0.197309f, -0.016484f) * size);
		fpath.AddPoint(new Vector2(-0.181947f, -0.027442f) * size);
		fpath.AddPoint(new Vector2(-0.167745f, -0.038938f) * size);
		fpath.AddPoint(new Vector2(-0.14262f, -0.062992f) * size);
		fpath.AddPoint(new Vector2(-0.121525f, -0.087542f) * size);
		fpath.AddPoint(new Vector2(-0.10405f, -0.111489f) * size);
		fpath.AddPoint(new Vector2(-0.10405f, 0.307158f) * size);
		fpath.AddPoint(new Vector2(-0.092122f, 0.28173f) * size);
		fpath.AddPoint(new Vector2(-0.079142f, 0.258939f) * size);
		fpath.AddPoint(new Vector2(-0.064969f, 0.238745f) * size);
		fpath.AddPoint(new Vector2(-0.049461f, 0.221107f) * size);
		fpath.AddPoint(new Vector2(-0.032477f, 0.205985f) * size);
		fpath.AddPoint(new Vector2(-0.013876f, 0.193339f) * size);
		fpath.AddPoint(new Vector2(0.009368f, 0.181686f) * size);
		fpath.AddPoint(new Vector2(0.033552f, 0.17387f) * size);
		FGeo fgeo = fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
		fpath = new FPath(true);
		fpath.AddPoint(new Vector2(-0.5f, 0.469052f) * size);
		fpath.AddPoint(new Vector2(-0.5f, 0.065893f) * size);
		fpath.AddPoint(new Vector2(-0.519722f, 0.056389f) * size);
		fpath.AddPoint(new Vector2(-0.540966f, 0.045106f) * size);
		fpath.AddPoint(new Vector2(-0.563169f, 0.031304f) * size);
		fpath.AddPoint(new Vector2(-0.585769f, 0.014244f) * size);
		fpath.AddPoint(new Vector2(-0.585769f, 0.398907f) * size);
		fpath.AddPoint(new Vector2(-0.564056f, 0.420575f) * size);
		fpath.AddPoint(new Vector2(-0.542761f, 0.43938f) * size);
		fpath.AddPoint(new Vector2(-0.521528f, 0.455484f) * size);
		fgeo.AddGeo(fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		fpath = new FPath(true);
		fpath.AddPoint(new Vector2(-0.386503f, 0.5f) * size);
		fpath.AddPoint(new Vector2(-0.386503f, 0.090372f) * size);
		fpath.AddPoint(new Vector2(-0.40473f, 0.08886f) * size);
		fpath.AddPoint(new Vector2(-0.423763f, 0.086092f) * size);
		fpath.AddPoint(new Vector2(-0.442686f, 0.082243f) * size);
		fpath.AddPoint(new Vector2(-0.460582f, 0.077487f) * size);
		fpath.AddPoint(new Vector2(-0.460582f, 0.486544f) * size);
		fpath.AddPoint(new Vector2(-0.443081f, 0.492961f) * size);
		fpath.AddPoint(new Vector2(-0.425148f, 0.497488f) * size);
		fpath.AddPoint(new Vector2(-0.406412f, 0.499907f) * size);
		fgeo.AddGeo(fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		fpath = new FPath(true);
		fpath.AddPoint(new Vector2(-0.348885f, 0.5f) * size);
		fpath.AddPoint(new Vector2(-0.328976f, 0.499907f) * size);
		fpath.AddPoint(new Vector2(-0.31024f, 0.497488f) * size);
		fpath.AddPoint(new Vector2(-0.292307f, 0.492961f) * size);
		fpath.AddPoint(new Vector2(-0.274806f, 0.486544f) * size);
		fpath.AddPoint(new Vector2(-0.274806f, 0.077487f) * size);
		fpath.AddPoint(new Vector2(-0.292702f, 0.082243f) * size);
		fpath.AddPoint(new Vector2(-0.311625f, 0.086092f) * size);
		fpath.AddPoint(new Vector2(-0.330658f, 0.08886f) * size);
		fpath.AddPoint(new Vector2(-0.348885f, 0.090372f) * size);
		fgeo.AddGeo(fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		fpath = new FPath(true);
		fpath.AddPoint(new Vector2(-0.235917f, 0.469052f) * size);
		fpath.AddPoint(new Vector2(-0.21439f, 0.455484f) * size);
		fpath.AddPoint(new Vector2(-0.193156f, 0.43938f) * size);
		fpath.AddPoint(new Vector2(-0.171861f, 0.420575f) * size);
		fpath.AddPoint(new Vector2(-0.150148f, 0.398907f) * size);
		fpath.AddPoint(new Vector2(-0.150148f, 0.014244f) * size);
		fpath.AddPoint(new Vector2(-0.172748f, 0.031304f) * size);
		fpath.AddPoint(new Vector2(-0.194952f, 0.045106f) * size);
		fpath.AddPoint(new Vector2(-0.216196f, 0.056389f) * size);
		fpath.AddPoint(new Vector2(-0.235917f, 0.065893f) * size);
		fgeo.AddGeo(fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		fpath = new FPath(false);
		fpath.AddPoint(new Vector2(-0.614492f, -0.358322f) * size);
		fpath.AddPoint(new Vector2(-0.620684f, -0.337192f) * size);
		fpath.AddPoint(new Vector2(-0.624329f, -0.315925f) * size);
		fpath.AddPoint(new Vector2(-0.626903f, -0.295017f) * size);
		fpath.AddPoint(new Vector2(-0.627956f, -0.274001f) * size);
		fpath.AddPoint(new Vector2(-0.627556f, -0.249491f) * size);
		fpath.AddPoint(new Vector2(-0.621951f, -0.216562f) * size);
		fpath.AddPoint(new Vector2(-0.613805f, -0.186868f) * size);
		fpath.AddPoint(new Vector2(-0.60242f, -0.159085f) * size);
		fpath.AddPoint(new Vector2(-0.588059f, -0.133335f) * size);
		fpath.AddPoint(new Vector2(-0.570984f, -0.109735f) * size);
		fpath.AddPoint(new Vector2(-0.551456f, -0.088404f) * size);
		fpath.AddPoint(new Vector2(-0.529739f, -0.069463f) * size);
		fpath.AddPoint(new Vector2(-0.507057f, -0.053511f) * size);
		fpath.AddPoint(new Vector2(-0.482709f, -0.038745f) * size);
		fpath.AddPoint(new Vector2(-0.455037f, -0.027206f) * size);
		fpath.AddPoint(new Vector2(-0.426706f, -0.019014f) * size);
		fpath.AddPoint(new Vector2(-0.397497f, -0.014769f) * size);
		fpath.AddPoint(new Vector2(-0.368153f, -0.012667f) * size);
		fpath.AddPoint(new Vector2(-0.340153f, -0.013896f) * size);
		fpath.AddPoint(new Vector2(-0.311712f, -0.017484f) * size);
		fpath.AddPoint(new Vector2(-0.284136f, -0.025215f) * size);
		fpath.AddPoint(new Vector2(-0.257291f, -0.035991f) * size);
		fpath.AddPoint(new Vector2(-0.232f, -0.050635f) * size);
		fpath.AddPoint(new Vector2(-0.207648f, -0.067085f) * size);
		fpath.AddPoint(new Vector2(-0.18506f, -0.086165f) * size);
		fpath.AddPoint(new Vector2(-0.164581f, -0.107737f) * size);
		fpath.AddPoint(new Vector2(-0.146556f, -0.131662f) * size);
		fpath.AddPoint(new Vector2(-0.13133f, -0.157803f) * size);
		fpath.AddPoint(new Vector2(-0.119247f, -0.186021f) * size);
		fpath.AddPoint(new Vector2(-0.114492f, -0.200866f) * size);
		fpath.AddPoint(new Vector2(-0.110652f, -0.216178f) * size);
		fpath.AddPoint(new Vector2(-0.107771f, -0.231941f) * size);
		fpath.AddPoint(new Vector2(-0.105891f, -0.248137f) * size);
		fpath.AddPoint(new Vector2(-0.105055f, -0.264748f) * size);
		fpath.AddPoint(new Vector2(-0.104346f, -0.280316f) * size);
		fpath.AddPoint(new Vector2(-0.105728f, -0.298187f) * size);
		fpath.AddPoint(new Vector2(-0.108285f, -0.318825f) * size);
		fpath.AddPoint(new Vector2(-0.112058f, -0.338848f) * size);
		fpath.AddPoint(new Vector2(-0.118533f, -0.359682f) * size);
		fgeo.AddGeo(fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		fpath = new FPath(false);
		fpath.AddPoint(new Vector2(-0.368153f, -0.01442f) * size);
		fpath.AddPoint(new Vector2(-0.368153f, -0.113586f) * size);
		fpath.AddPoint(new Vector2(-0.350023f, -0.114832f) * size);
		fpath.AddPoint(new Vector2(-0.332531f, -0.11814f) * size);
		fpath.AddPoint(new Vector2(-0.31578f, -0.123366f) * size);
		fpath.AddPoint(new Vector2(-0.299875f, -0.130366f) * size);
		fpath.AddPoint(new Vector2(-0.284921f, -0.138996f) * size);
		fpath.AddPoint(new Vector2(-0.271022f, -0.149113f) * size);
		fpath.AddPoint(new Vector2(-0.258283f, -0.160572f) * size);
		fpath.AddPoint(new Vector2(-0.246808f, -0.173231f) * size);
		fpath.AddPoint(new Vector2(-0.236702f, -0.186946f) * size);
		fpath.AddPoint(new Vector2(-0.228069f, -0.201572f) * size);
		fpath.AddPoint(new Vector2(-0.221013f, -0.216966f) * size);
		fpath.AddPoint(new Vector2(-0.21564f, -0.232984f) * size);
		fpath.AddPoint(new Vector2(-0.212053f, -0.249483f) * size);
		fpath.AddPoint(new Vector2(-0.210357f, -0.266318f) * size);
		fpath.AddPoint(new Vector2(-0.211137f, -0.284788f) * size);
		fpath.AddPoint(new Vector2(-0.213056f, -0.304268f) * size);
		fgeo.AddGeo(fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		fpath = new FPath(false);
		fpath.AddPoint(new Vector2(-0.539418f, -0.188966f) * size);
		fpath.AddPoint(new Vector2(-0.480009f, -0.220228f) * size);
		fpath.AddPoint(new Vector2(-0.47199f, -0.205391f) * size);
		fpath.AddPoint(new Vector2(-0.462503f, -0.192672f) * size);
		fpath.AddPoint(new Vector2(-0.451134f, -0.180768f) * size);
		fpath.AddPoint(new Vector2(-0.440353f, -0.171457f) * size);
		fpath.AddPoint(new Vector2(-0.429269f, -0.164301f) * size);
		fpath.AddPoint(new Vector2(-0.418428f, -0.159058f) * size);
		fpath.AddPoint(new Vector2(-0.407418f, -0.154716f) * size);
		fpath.AddPoint(new Vector2(-0.394864f, -0.151703f) * size);
		fpath.AddPoint(new Vector2(-0.383238f, -0.14997f) * size);
		fpath.AddPoint(new Vector2(-0.371646f, -0.148983f) * size);
		fpath.AddPoint(new Vector2(-0.360155f, -0.149173f) * size);
		fpath.AddPoint(new Vector2(-0.348834f, -0.150488f) * size);
		fpath.AddPoint(new Vector2(-0.337749f, -0.152878f) * size);
		fpath.AddPoint(new Vector2(-0.326969f, -0.156291f) * size);
		fpath.AddPoint(new Vector2(-0.316561f, -0.160676f) * size);
		fpath.AddPoint(new Vector2(-0.306593f, -0.165981f) * size);
		fpath.AddPoint(new Vector2(-0.288246f, -0.179151f) * size);
		fpath.AddPoint(new Vector2(-0.280004f, -0.186913f) * size);
		fpath.AddPoint(new Vector2(-0.272471f, -0.195391f) * size);
		fpath.AddPoint(new Vector2(-0.265717f, -0.204535f) * size);
		fpath.AddPoint(new Vector2(-0.259809f, -0.214293f) * size);
		fpath.AddPoint(new Vector2(-0.254814f, -0.224614f) * size);
		fpath.AddPoint(new Vector2(-0.2508f, -0.235446f) * size);
		fpath.AddPoint(new Vector2(-0.247836f, -0.24674f) * size);
		fpath.AddPoint(new Vector2(-0.245987f, -0.258443f) * size);
		fpath.AddPoint(new Vector2(-0.245323f, -0.270505f) * size);
		fpath.AddPoint(new Vector2(-0.244949f, -0.282875f) * size);
		fpath.AddPoint(new Vector2(-0.246856f, -0.295981f) * size);
		fpath.AddPoint(new Vector2(-0.250631f, -0.310735f) * size);
		fpath.AddPoint(new Vector2(-0.255861f, -0.32372f) * size);
		fpath.AddPoint(new Vector2(-0.263093f, -0.33873f) * size);
		fpath.AddPoint(new Vector2(-0.279514f, -0.360605f) * size);
		fpath.AddPoint(new Vector2(-0.29748f, -0.375144f) * size);
		fpath.AddPoint(new Vector2(-0.317441f, -0.386519f) * size);
		fpath.AddPoint(new Vector2(-0.336963f, -0.394575f) * size);
		fpath.AddPoint(new Vector2(-0.354575f, -0.397716f) * size);
		fpath.AddPoint(new Vector2(-0.371207f, -0.397712f) * size);
		fpath.AddPoint(new Vector2(-0.387308f, -0.396811f) * size);
		fpath.AddPoint(new Vector2(-0.40477f, -0.392455f) * size);
		fpath.AddPoint(new Vector2(-0.478417f, -0.5f) * size);
		fgeo.AddGeo(fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		fpath = new FPath(false);
		fpath.AddPoint(new Vector2(-0.260522f, -0.337818f) * size);
		fpath.AddPoint(new Vector2(-0.09665f, -0.425761f) * size);
		fgeo.AddGeo(fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		fpath = new FPath(true);
		fpath.AddPoint(new Vector2(-0.449385f, -0.241705f) * size);
		fpath.AddPoint(new Vector2(-0.444063f, -0.231867f) * size);
		fpath.AddPoint(new Vector2(-0.43814f, -0.223058f) * size);
		fpath.AddPoint(new Vector2(-0.431674f, -0.215262f) * size);
		fpath.AddPoint(new Vector2(-0.424722f, -0.208461f) * size);
		fpath.AddPoint(new Vector2(-0.417343f, -0.202636f) * size);
		fpath.AddPoint(new Vector2(-0.409593f, -0.19777f) * size);
		fpath.AddPoint(new Vector2(-0.393213f, -0.190845f) * size);
		fpath.AddPoint(new Vector2(-0.376046f, -0.187545f) * size);
		fpath.AddPoint(new Vector2(-0.358553f, -0.187727f) * size);
		fpath.AddPoint(new Vector2(-0.341196f, -0.19125f) * size);
		fpath.AddPoint(new Vector2(-0.324438f, -0.197973f) * size);
		fpath.AddPoint(new Vector2(-0.308567f, -0.211142f) * size);
		fpath.AddPoint(new Vector2(-0.296686f, -0.224887f) * size);
		fpath.AddPoint(new Vector2(-0.288492f, -0.239158f) * size);
		fpath.AddPoint(new Vector2(-0.283683f, -0.253905f) * size);
		fpath.AddPoint(new Vector2(-0.281955f, -0.269079f) * size);
		fpath.AddPoint(new Vector2(-0.283007f, -0.284632f) * size);
		fpath.AddPoint(new Vector2(-0.286536f, -0.300513f) * size);
		fpath.AddPoint(new Vector2(-0.29224f, -0.316673f) * size);
		fpath.AddPoint(new Vector2(-0.30229f, -0.330152f) * size);
		fpath.AddPoint(new Vector2(-0.313423f, -0.341019f) * size);
		fpath.AddPoint(new Vector2(-0.325618f, -0.349323f) * size);
		fpath.AddPoint(new Vector2(-0.338856f, -0.355115f) * size);
		fpath.AddPoint(new Vector2(-0.353114f, -0.358444f) * size);
		fpath.AddPoint(new Vector2(-0.368373f, -0.359361f) * size);
		fpath.AddPoint(new Vector2(-0.384611f, -0.357915f) * size);
		fpath.AddPoint(new Vector2(-0.401809f, -0.354157f) * size);
		fpath.AddPoint(new Vector2(-0.417178f, -0.345221f) * size);
		fpath.AddPoint(new Vector2(-0.429996f, -0.334899f) * size);
		fpath.AddPoint(new Vector2(-0.440193f, -0.323152f) * size);
		fpath.AddPoint(new Vector2(-0.447697f, -0.309942f) * size);
		fpath.AddPoint(new Vector2(-0.452439f, -0.295231f) * size);
		fpath.AddPoint(new Vector2(-0.454348f, -0.278979f) * size);
		fpath.AddPoint(new Vector2(-0.453353f, -0.26115f) * size);
		fgeo.AddGeo(fpath.Fill(FFillType.TriangleFanMidpoint, null, true));
		return new FGeoSprite(fgeo, Main.Instance.Scene.MenuGeoPartitionId, 1, null, -1, null);
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x00092077 File Offset: 0x00090277
	public FGeo GetPeepGeo(StationType type)
	{
		return this.GetStationGeo(type).PeepGeo;
	}

	// Token: 0x060017E8 RID: 6120 RVA: 0x00092085 File Offset: 0x00090285
	public FInstancedGeoSprite GetPeep(StationType type, Color32 color)
	{
		return new FInstancedGeoSprite(this.GetPeepGeo(type), Main.Instance.Scene.PeepPartitionId, 0, FInstancedGeoShader.Standard)
		{
			color = color
		};
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x000920AB File Offset: 0x000902AB
	public FInstancedGeoSprite GetStationHighlightSprite(StationType type, Color32 color)
	{
		return new FInstancedGeoSprite(this.GetStationGeo(type).HighlightGeo, Main.Instance.Scene.StationHighlightPartitionId, 0, FInstancedGeoShader.Standard)
		{
			color = color
		};
	}

	// Token: 0x060017EA RID: 6122 RVA: 0x000920D8 File Offset: 0x000902D8
	public FStationSprite GetStationSprite(Theme theme, StationType type, int layer, bool forPreview = false)
	{
		bool flag = false;
		GeoFactory.StationGeo stationGeo = this.GetStationGeo(type);
		GeoFactory.StationThemeGeo stationThemeGeo = stationGeo.GetThemeGeo(theme);
		if (stationThemeGeo == null)
		{
			stationThemeGeo = new GeoFactory.StationThemeGeo(theme);
			FPath fpath = this.BuildStationPath(type, 36f, false);
			float num = theme.StationColor.OutlineWidth;
			if (type == StationType.STAR || type == StationType.CROSS)
			{
				num *= 0.8181818f;
			}
			FGeo fgeo = fpath.Stroke(new FSolidBrush(num, -1f, -1f), FStrokePosition.INNER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
			FGeo fgeo2 = this.BuildStationPath(type, 36f - theme.StationColor.OutlineWidth * 0.5f, false).Fill(GeoFactory.GetFillTypeForStationType(type), null, false);
			stationThemeGeo.StationGeo = this.CombineGeo(fgeo2, fgeo);
			stationThemeGeo.InternalGeo = fgeo2;
			stationThemeGeo.OutlineGeo = fgeo;
			stationGeo.AddThemeGeo(stationThemeGeo);
		}
		if (forPreview)
		{
			return new FStationSprite(new FInstancedGeoSprite(stationThemeGeo.InternalGeo, Main.Instance.Scene.StationPartitionId, layer, FInstancedGeoShader.Standard)
			{
				color = theme.StationColor.InternalColor
			}, new FInstancedGeoSprite(stationThemeGeo.OutlineGeo, Main.Instance.Scene.StationPartitionId, layer, FInstancedGeoShader.Standard)
			{
				color = theme.StationColor.OutlineColor
			});
		}
		return new FStationSprite(new FInstancedGeoSprite(stationThemeGeo.StationGeo, Main.Instance.Scene.StationPartitionId, layer, FInstancedGeoShader.SecondaryColor)
		{
			color = theme.StationColor.OutlineColor,
			secondaryColor = (flag ? theme.StationColor.OutlineColor : theme.StationColor.InternalColor)
		});
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x00092288 File Offset: 0x00090488
	public FGeo CombineGeo(FGeo combine1, FGeo combine2)
	{
		FGeo fgeo = combine1.Duplicate(Vector2.zero, 1f, Color.white, 0f);
		int num = fgeo.vertices.Length;
		fgeo.AddGeo(combine2.Duplicate(Vector2.zero, 1f, Color.white, 0f));
		fgeo.Build();
		Vector2[] array = new Vector2[fgeo.Mesh.vertices.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (i < num)
			{
				array[i].Set(1f, 0f);
			}
			else
			{
				array[i].Set(0f, 0f);
			}
		}
		fgeo.Mesh.uv2 = array;
		return fgeo;
	}

	// Token: 0x060017EC RID: 6124 RVA: 0x00092349 File Offset: 0x00090549
	public FGeo GetStationPreviewGeo(StationType type)
	{
		return this.GetStationGeo(type).PreviewGeo;
	}

	// Token: 0x060017ED RID: 6125 RVA: 0x00092357 File Offset: 0x00090557
	public FInstancedGeoSprite GetStationPreviewSprite(Color32 color, StationType type, int partitionId, int layer = 0)
	{
		return new FInstancedGeoSprite(this.GetStationPreviewGeo(type), partitionId, layer, FInstancedGeoShader.Standard)
		{
			color = color
		};
	}

	// Token: 0x060017EE RID: 6126 RVA: 0x00092370 File Offset: 0x00090570
	private GeoFactory.StationGeo GetStationGeo(StationType type)
	{
		GeoFactory.StationGeo stationGeo;
		for (int i = 0; i < this.stationGeos.Count; i++)
		{
			stationGeo = this.stationGeos[i];
			if (stationGeo.Type == type)
			{
				return stationGeo;
			}
		}
		stationGeo = new GeoFactory.StationGeo(type);
		stationGeo.HighlightGeo = this.BuildStationHighlightGeo(type);
		FPath fpath = this.BuildStationPath(type, 36f, false);
		stationGeo.PreviewGeo = fpath.Fill(GeoFactory.GetFillTypeForStationType(type), null, true);
		stationGeo.PreviewGeo.Build();
		FPath fpath2 = this.BuildStationPath(type, 15f, true);
		stationGeo.PeepGeo = fpath2.Fill(GeoFactory.GetFillTypeForStationType(type), null, true);
		stationGeo.PeepGeo.Build();
		this.stationGeos.Add(stationGeo);
		return stationGeo;
	}

	// Token: 0x060017EF RID: 6127 RVA: 0x00092438 File Offset: 0x00090638
	public FSprite GetShoutSprite(int frame, float size)
	{
		return new FSprite("peepShout" + frame.ToString(), Main.Instance.Scene.PeepShoutPartitionId, 0)
		{
			scale = size * 0.012f,
			alpha = 128
		};
	}

	// Token: 0x060017F0 RID: 6128 RVA: 0x00092478 File Offset: 0x00090678
	public FInstancedGeoSprite GetRailcarSprite(Color32 color, AssetType railcarType, int capacity, bool isDirectional, int partitionId, int layer = 0)
	{
		FGeo fgeo = null;
		for (int i = 0; i < this.railcarGeos.Count; i++)
		{
			GeoFactory.RailcarGeo railcarGeo = this.railcarGeos[i];
			if (((isDirectional && railcarGeo.IsDirectional) || (!isDirectional && !railcarGeo.IsDirectional && railcarGeo.Type == railcarType)) && railcarGeo.Capacity == capacity)
			{
				fgeo = railcarGeo.Geo;
				break;
			}
		}
		if (fgeo == null)
		{
			float num = (float)((capacity + 1) / 2);
			float num2 = 52f;
			float num3 = num * 13f;
			num3 += (num2 - num3) * 0.5f;
			fgeo = this.BuildRailcarGeo(railcarType, 26f, num3, isDirectional);
			this.railcarGeos.Add(new GeoFactory.RailcarGeo(railcarType, capacity, isDirectional, fgeo));
		}
		return new FInstancedGeoSprite(fgeo, partitionId, layer, FInstancedGeoShader.Standard)
		{
			color = color
		};
	}

	// Token: 0x060017F1 RID: 6129 RVA: 0x0009253B File Offset: 0x0009073B
	public FInstancedGeoSprite GetVCRIcon(VCRButtonType type, float height, Color32 fillColor, int partitionId = -1, int layer = 0)
	{
		if (partitionId == -1)
		{
			partitionId = Main.Instance.Scene.VCRPartitionId;
		}
		return new FInstancedGeoSprite(this.vcrIconGeo[(int)type], partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = height,
			color = fillColor
		};
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x00092574 File Offset: 0x00090774
	public FInstancedGeoSprite GetMouse()
	{
		this.mouseSprite = this.mouseSprite ?? this.BuildMouse();
		int num = ((Main.Instance != null) ? Main.Instance.Scene.PointerPartitionId : (-1));
		return new FInstancedGeoSprite(this.mouseSprite, num, 1, FInstancedGeoShader.Standard);
	}

	// Token: 0x060017F3 RID: 6131 RVA: 0x000925C8 File Offset: 0x000907C8
	private FGeo BuildMouse()
	{
		int num = 7;
		float num2 = 33f;
		float num3 = 0f;
		float num4 = 0.09f;
		float num5 = 6.2831855f / (float)num;
		float num6 = 0f;
		Color32 color = global::UI.Constants.BLACK;
		FPath fpath = new FPath(false);
		num2 = Mathf.Clamp(num2, (float)(-(float)(360 / num)), (float)(360 / num));
		num2 = 0.017453292f * num2;
		fpath.AddArc(Vector2.zero, 1f, num3, num2, false, 1f);
		FBrush fbrush = new FSolidBrush(num4, -1f, -1f);
		FGeo fgeo = fpath.Stroke(fbrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
		FGeo fgeo2 = fgeo.Duplicate(Vector2.zero, 1f, color, num5);
		fgeo.AddGeo(fgeo2);
		for (int i = 1; i < num; i++)
		{
			num6 += num5;
			FGeo fgeo3 = fgeo2.Duplicate(Vector2.zero, 1f, color, num6);
			fgeo.AddGeo(fgeo3);
		}
		return fgeo;
	}

	// Token: 0x060017F4 RID: 6132 RVA: 0x000926CC File Offset: 0x000908CC
	public FInstancedGeoSprite GetPassenger(float size, Theme theme, int partitionId = -1, int layer = 0)
	{
		if (partitionId < 0)
		{
			partitionId = Main.Instance.Scene.StaticMenuGeoPartitionId;
		}
		if (this.passengerGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.200094f, 0.331817f));
			fpath.AddPoint(new Vector2(-0.188609f, 0.337257f));
			fpath.AddPoint(new Vector2(-0.177727f, 0.339071f));
			fpath.AddPoint(new Vector2(-0.160196f, 0.339675f));
			fpath.AddPoint(new Vector2(-0.14327f, 0.337257f));
			fpath.AddPoint(new Vector2(-0.128157f, 0.331212f));
			fpath.AddPoint(new Vector2(-0.114857f, 0.322144f));
			fpath.AddPoint(new Vector2(-0.102767f, 0.30945f));
			fpath.AddPoint(new Vector2(-0.093699f, 0.294337f));
			fpath.AddPoint(new Vector2(-0.088259f, 0.27741f));
			fpath.AddPoint(new Vector2(-0.077377f, 0.080337f));
			fpath.AddPoint(new Vector2(0.028413f, -0.059306f));
			fpath.AddPoint(new Vector2(0.035668f, -0.069583f));
			fpath.AddPoint(new Vector2(0.037481f, -0.078046f));
			fpath.AddPoint(new Vector2(0.03869f, -0.088323f));
			fpath.AddPoint(new Vector2(0.036272f, -0.097996f));
			fpath.AddPoint(new Vector2(0.030831f, -0.108272f));
			fpath.AddPoint(new Vector2(0.022368f, -0.115527f));
			fpath.AddPoint(new Vector2(0.013905f, -0.120363f));
			fpath.AddPoint(new Vector2(0.002419f, -0.121572f));
			fpath.AddPoint(new Vector2(-0.006044f, -0.121572f));
			fpath.AddPoint(new Vector2(-0.015716f, -0.117945f));
			fpath.AddPoint(new Vector2(-0.027202f, -0.108272f));
			fpath.AddPoint(new Vector2(-0.145688f, 0.049507f));
			fpath.AddPoint(new Vector2(-0.176518f, -0.056284f));
			fpath.AddPoint(new Vector2(-0.105185f, -0.191091f));
			fpath.AddPoint(new Vector2(-0.097931f, -0.204391f));
			fpath.AddPoint(new Vector2(-0.095513f, -0.217086f));
			fpath.AddPoint(new Vector2(-0.096722f, -0.228571f));
			fpath.AddPoint(new Vector2(-0.134202f, -0.464938f));
			fpath.AddPoint(new Vector2(-0.138434f, -0.477633f));
			fpath.AddPoint(new Vector2(-0.145688f, -0.487305f));
			fpath.AddPoint(new Vector2(-0.156569f, -0.495164f));
			fpath.AddPoint(new Vector2(-0.172287f, -0.5f));
			fpath.AddPoint(new Vector2(-0.186795f, -0.499395f));
			fpath.AddPoint(new Vector2(-0.200094f, -0.495768f));
			fpath.AddPoint(new Vector2(-0.209767f, -0.488514f));
			fpath.AddPoint(new Vector2(-0.220043f, -0.477028f));
			fpath.AddPoint(new Vector2(-0.223671f, -0.464333f));
			fpath.AddPoint(new Vector2(-0.22488f, -0.451034f));
			fpath.AddPoint(new Vector2(-0.189818f, -0.227362f));
			fpath.AddPoint(new Vector2(-0.256315f, -0.102227f));
			fpath.AddPoint(new Vector2(-0.305885f, -0.278142f));
			fpath.AddPoint(new Vector2(-0.310117f, -0.287814f));
			fpath.AddPoint(new Vector2(-0.314953f, -0.295068f));
			fpath.AddPoint(new Vector2(-0.320998f, -0.300509f));
			fpath.AddPoint(new Vector2(-0.330066f, -0.306554f));
			fpath.AddPoint(new Vector2(-0.518675f, -0.39965f));
			fpath.AddPoint(new Vector2(-0.532579f, -0.405091f));
			fpath.AddPoint(new Vector2(-0.545274f, -0.406904f));
			fpath.AddPoint(new Vector2(-0.559178f, -0.404486f));
			fpath.AddPoint(new Vector2(-0.574291f, -0.396627f));
			fpath.AddPoint(new Vector2(-0.585172f, -0.384537f));
			fpath.AddPoint(new Vector2(-0.590008f, -0.369424f));
			fpath.AddPoint(new Vector2(-0.590613f, -0.356729f));
			fpath.AddPoint(new Vector2(-0.588195f, -0.34343f));
			fpath.AddPoint(new Vector2(-0.579732f, -0.330735f));
			fpath.AddPoint(new Vector2(-0.567037f, -0.320458f));
			fpath.AddPoint(new Vector2(-0.387495f, -0.232803f));
			fpath.AddPoint(new Vector2(-0.257524f, 0.218772f));
			fpath.AddPoint(new Vector2(-0.355455f, 0.168597f));
			fpath.AddPoint(new Vector2(-0.411676f, -0.01034f));
			fpath.AddPoint(new Vector2(-0.416512f, -0.022431f));
			fpath.AddPoint(new Vector2(-0.426184f, -0.031499f));
			fpath.AddPoint(new Vector2(-0.438879f, -0.037544f));
			fpath.AddPoint(new Vector2(-0.450969f, -0.038753f));
			fpath.AddPoint(new Vector2(-0.462455f, -0.035126f));
			fpath.AddPoint(new Vector2(-0.470918f, -0.029685f));
			fpath.AddPoint(new Vector2(-0.479382f, -0.022431f));
			fpath.AddPoint(new Vector2(-0.483613f, -0.012154f));
			fpath.AddPoint(new Vector2(-0.485427f, 0.001145f));
			fpath.AddPoint(new Vector2(-0.421348f, 0.206077f));
			fpath.AddPoint(new Vector2(-0.417116f, 0.213936f));
			fpath.AddPoint(new Vector2(-0.411071f, 0.22119f));
			fpath.AddPoint(new Vector2(-0.402003f, 0.228444f));
			this.passengerGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.077797f, 0.5f));
			fpath.AddPoint(new Vector2(-0.050868f, 0.497008f));
			fpath.AddPoint(new Vector2(-0.030777f, 0.485894f));
			fpath.AddPoint(new Vector2(-0.013679f, 0.468796f));
			fpath.AddPoint(new Vector2(-0.002992f, 0.44614f));
			fpath.AddPoint(new Vector2(0f, 0.421775f));
			fpath.AddPoint(new Vector2(-0.002565f, 0.401257f));
			fpath.AddPoint(new Vector2(-0.011541f, 0.382021f));
			fpath.AddPoint(new Vector2(-0.02522f, 0.365778f));
			fpath.AddPoint(new Vector2(-0.044456f, 0.353809f));
			fpath.AddPoint(new Vector2(-0.066684f, 0.347825f));
			fpath.AddPoint(new Vector2(-0.08922f, 0.348371f));
			fpath.AddPoint(new Vector2(-0.109429f, 0.354237f));
			fpath.AddPoint(new Vector2(-0.12952f, 0.36706f));
			fpath.AddPoint(new Vector2(-0.144481f, 0.387151f));
			fpath.AddPoint(new Vector2(-0.152175f, 0.406387f));
			fpath.AddPoint(new Vector2(-0.153885f, 0.427332f));
			fpath.AddPoint(new Vector2(-0.150893f, 0.444858f));
			fpath.AddPoint(new Vector2(-0.143199f, 0.462384f));
			fpath.AddPoint(new Vector2(-0.131657f, 0.477345f));
			fpath.AddPoint(new Vector2(-0.116269f, 0.489314f));
			fpath.AddPoint(new Vector2(-0.097033f, 0.497863f));
			this.passengerGeo.AddGeo(fpath.Fill(FFillType.TriangleFanMidpoint, null, true));
			this.passengerGeo.Build();
		}
		return new FInstancedGeoSprite(this.passengerGeo, partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = global::UI.Constants.BLACK.GetColor(theme)
		};
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x00092F64 File Offset: 0x00091164
	public FInstancedGeoSprite GetArrow(float size, CardinalDirection direction, Color32 fillColor, int partitionId, int layer = 0)
	{
		if (this.unitArrow == null)
		{
			FPath fpath = new FPath(9, true);
			fpath.SetPoint(0, new Vector2(0.5f, 0f));
			fpath.SetPoint(1, fpath.GetPoint(0) + new Vector2(-0.40305084f, -0.40305084f));
			fpath.SetPoint(2, fpath.GetPoint(1) + new Vector2(-0.14142136f, 0.14142136f));
			fpath.SetPoint(3, new Vector2(0.11715728f, -0.1f));
			fpath.SetPoint(4, new Vector2(-0.5f, -0.1f));
			fpath.SetPoint(5, new Vector2(fpath.GetPoint(4).x, -fpath.GetPoint(4).y));
			fpath.SetPoint(6, new Vector2(fpath.GetPoint(3).x, -fpath.GetPoint(3).y));
			fpath.SetPoint(7, new Vector2(fpath.GetPoint(2).x, -fpath.GetPoint(2).y));
			fpath.SetPoint(8, new Vector2(fpath.GetPoint(1).x, -fpath.GetPoint(1).y));
			this.unitArrow = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.unitArrow, partitionId, layer, FInstancedGeoShader.Standard)
		{
			rotation = Direction.ToRadians(direction) * -57.29578f,
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x060017F6 RID: 6134 RVA: 0x000930E8 File Offset: 0x000912E8
	public FInstancedGeoSprite GetArrowhead(float width, bool flip, Color32 fillColor, int partitionId, int layer)
	{
		int num = (flip ? 1 : 0);
		if (this.arrowheadGeo[num] == null)
		{
			float num2 = 1f;
			float num3 = num2 / 0.85f;
			FPath fpath = new FPath(3, true);
			if (!flip)
			{
				fpath.SetPoint(0, new Vector2(num2 * -0.5f, num3 * 0.5f));
				fpath.SetPoint(1, new Vector2(num2 * 0.5f, 0f));
				fpath.SetPoint(2, new Vector2(num2 * -0.5f, num3 * -0.5f));
			}
			else
			{
				fpath.SetPoint(0, new Vector2(num2 * -0.5f, 0f));
				fpath.SetPoint(1, new Vector2(num2 * 0.5f, num3 * 0.5f));
				fpath.SetPoint(2, new Vector2(num2 * 0.5f, num3 * -0.5f));
			}
			this.arrowheadGeo[num] = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
		}
		return new FInstancedGeoSprite(this.arrowheadGeo[num], partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = width,
			color = fillColor
		};
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x000931F8 File Offset: 0x000913F8
	public FGeoSprite GetTick(float size, Color32 fillColor, int partitionId, int layer)
	{
		FPath fpath = new FPath(false);
		fpath.AddPoint(new Vector2(0.42000002f, 0.41000003f) * size);
		fpath.AddPoint(new Vector2(-0.09f, -0.32f) * size);
		fpath.AddPoint(new Vector2(-0.44f, -0.03999999f) * size);
		return new FGeoSprite(fpath.Stroke(new FSolidBrush(0.2f * size, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All), partitionId, layer, null, -1, null)
		{
			color = fillColor
		};
	}

	// Token: 0x060017F8 RID: 6136 RVA: 0x0009329C File Offset: 0x0009149C
	public FContainer GetTickButton(Theme theme, float size, int layer)
	{
		FContainer fcontainer = new FContainer();
		FPath fpath = new FPath(true);
		float num = size * 0.85f;
		fpath.AddCircle(Vector2.zero, num, 1f);
		FGeoSprite fgeoSprite = new FGeoSprite(fpath.Stroke(new FSolidBrush(2.5f, -1f, -1f), FStrokePosition.INNER, true, 0f, null, FStrokeAlphaFringeGeneration.All), Main.Instance.Scene.MenuGeoPartitionId, layer, null, -1, null);
		fcontainer.AddChild(fgeoSprite);
		FGeoSprite tick = GeoFactory.Instance.GetTick(size, global::UI.Constants.BLACK.GetColor(theme), Main.Instance.Scene.MenuDetailPartitionId, layer);
		fcontainer.AddChild(tick);
		return fcontainer;
	}

	// Token: 0x060017F9 RID: 6137 RVA: 0x00093348 File Offset: 0x00091548
	public FInstancedGeoSprite GetPlus(float size, Color32 fillColor, int partitionId, int layer)
	{
		if (this.plusGeo == null)
		{
			float num = 0f;
			this.plusGeo = this.GetCrossGeo(num);
		}
		return new FInstancedGeoSprite(this.plusGeo, partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x060017FA RID: 6138 RVA: 0x00093390 File Offset: 0x00091590
	public FInstancedGeoSprite GetCross(float size, Color32 fillColor, int partitionId, int layer)
	{
		if (this.crossGeo == null)
		{
			float num = 0.7853982f;
			this.crossGeo = this.GetCrossGeo(num);
		}
		return new FInstancedGeoSprite(this.crossGeo, partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x000933D8 File Offset: 0x000915D8
	public FGeo GetCrossGeo(float angle)
	{
		FPath fpath = new FPath(12, true);
		fpath.SetPoint(0, new Vector2(-0.1f, 0.1f));
		fpath.SetPoint(1, new Vector2(-0.1f, 0.5f));
		fpath.SetPoint(2, new Vector2(0.1f, 0.5f));
		fpath.SetPoint(3, new Vector2(0.1f, 0.1f));
		fpath.SetPoint(4, new Vector2(0.5f, 0.1f));
		fpath.SetPoint(5, new Vector2(0.5f, -0.1f));
		fpath.SetPoint(6, new Vector2(0.1f, -0.1f));
		fpath.SetPoint(7, new Vector2(0.1f, -0.5f));
		fpath.SetPoint(8, new Vector2(-0.1f, -0.5f));
		fpath.SetPoint(9, new Vector2(-0.1f, -0.1f));
		fpath.SetPoint(10, new Vector2(-0.5f, -0.1f));
		fpath.SetPoint(11, new Vector2(-0.5f, 0.1f));
		if (angle != 0f)
		{
			float num = Mathf.Cos(angle);
			float num2 = Mathf.Sin(angle);
			for (int i = 0; i < fpath.count; i++)
			{
				Vector2 point = fpath.GetPoint(i);
				Vector2 vector = new Vector2(point.x * num - point.y * num2, point.x * num2 + point.y * num);
				fpath.SetPoint(i, vector);
			}
		}
		return fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
	}

	// Token: 0x060017FC RID: 6140 RVA: 0x00093574 File Offset: 0x00091774
	public FContainer GetCrossButton(Theme theme, float size, int layer)
	{
		FContainer fcontainer = new FContainer();
		FPath fpath = new FPath(true);
		float num = size * 0.85f;
		fpath.AddCircle(Vector2.zero, num, 1f);
		FGeoSprite fgeoSprite = new FGeoSprite(fpath.Fill(FFillType.TriangleFanMidpoint, null, true), Main.Instance.Scene.MenuGeoPartitionId, layer, null, -1, null);
		fcontainer.AddChild(fgeoSprite);
		FInstancedGeoSprite cross = GeoFactory.Instance.GetCross(size, global::UI.Constants.WHITE.GetColor(theme), Main.Instance.Scene.MenuDetailPartitionId, layer);
		fcontainer.AddChild(cross);
		return fcontainer;
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x00093603 File Offset: 0x00091803
	public FInstancedGeoSprite GetCamera(float size, Color32 fillColor)
	{
		return new FInstancedGeoSprite(this.cameraGeo, Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x00093630 File Offset: 0x00091830
	public FInstancedGeoSprite GetFAQ(float size, Color32 fillColor)
	{
		if (this.faqGeo == null)
		{
			FPath fpath = new FPath(91, true);
			fpath.SetPoint(0, new Vector2(-0.19941144f, 0.44766036f));
			fpath.SetPoint(1, new Vector2(-0.17935859f, 0.45952737f));
			fpath.SetPoint(2, new Vector2(-0.15807027f, 0.46974078f));
			fpath.SetPoint(3, new Vector2(-0.13573653f, 0.47839788f));
			fpath.SetPoint(4, new Vector2(-0.11226234f, 0.4854986f));
			fpath.SetPoint(5, new Vector2(-0.087647706f, 0.49094576f));
			fpath.SetPoint(6, new Vector2(-0.06198767f, 0.49493384f));
			fpath.SetPoint(7, new Vector2(-0.035092145f, 0.49726835f));
			fpath.SetPoint(8, new Vector2(-0.007151215f, 0.49804652f));
			fpath.SetPoint(9, new Vector2(0.029533138f, 0.49697652f));
			fpath.SetPoint(10, new Vector2(0.06460186f, 0.49357206f));
			fpath.SetPoint(11, new Vector2(0.098054945f, 0.48802766f));
			fpath.SetPoint(12, new Vector2(0.12998743f, 0.48014873f));
			fpath.SetPoint(13, new Vector2(0.1603043f, 0.47012988f));
			fpath.SetPoint(14, new Vector2(0.18900552f, 0.45777652f));
			fpath.SetPoint(15, new Vector2(0.21618617f, 0.4432832f));
			fpath.SetPoint(16, new Vector2(0.24175116f, 0.42645538f));
			fpath.SetPoint(17, new Vector2(0.26503527f, 0.40748763f));
			fpath.SetPoint(18, new Vector2(0.28518316f, 0.38628265f));
			fpath.SetPoint(19, new Vector2(0.3021948f, 0.363035f));
			fpath.SetPoint(20, new Vector2(0.31616527f, 0.3375501f));
			fpath.SetPoint(21, new Vector2(0.32699952f, 0.31002253f));
			fpath.SetPoint(22, new Vector2(0.33479255f, 0.28025773f));
			fpath.SetPoint(23, new Vector2(0.33944938f, 0.24835299f));
			fpath.SetPoint(24, new Vector2(0.34096998f, 0.21430829f));
			fpath.SetPoint(25, new Vector2(0.33830893f, 0.17287104f));
			fpath.SetPoint(26, new Vector2(0.3348876f, 0.15341692f));
			fpath.SetPoint(27, new Vector2(0.33013573f, 0.13483825f));
			fpath.SetPoint(28, new Vector2(0.32405338f, 0.117135f));
			fpath.SetPoint(29, new Vector2(0.31664047f, 0.1003072f));
			fpath.SetPoint(30, new Vector2(0.30789703f, 0.08425756f));
			fpath.SetPoint(31, new Vector2(0.2978231f, 0.06908335f));
			fpath.SetPoint(32, new Vector2(0.28233203f, 0.049921047f));
			fpath.SetPoint(33, new Vector2(0.26104373f, 0.028229713f));
			fpath.SetPoint(34, new Vector2(0.23395811f, 0.004203885f));
			fpath.SetPoint(35, new Vector2(0.20107526f, -0.022448247f));
			fpath.SetPoint(36, new Vector2(0.1539368f, -0.05892471f));
			fpath.SetPoint(37, new Vector2(0.13635492f, -0.074488f));
			fpath.SetPoint(38, new Vector2(0.121909276f, -0.09121853f));
			fpath.SetPoint(39, new Vector2(0.110789925f, -0.10921359f));
			fpath.SetPoint(40, new Vector2(0.10290184f, -0.12847316f));
			fpath.SetPoint(41, new Vector2(0.09938546f, -0.1428692f));
			fpath.SetPoint(42, new Vector2(0.09672443f, -0.16066971f));
			fpath.SetPoint(43, new Vector2(0.09425346f, -0.20677596f));
			fpath.SetPoint(44, new Vector2(-0.08470155f, -0.20677596f));
			fpath.SetPoint(45, new Vector2(-0.08194548f, -0.15502802f));
			fpath.SetPoint(46, new Vector2(-0.07747873f, -0.11203443f));
			fpath.SetPoint(47, new Vector2(-0.07130131f, -0.07760066f));
			fpath.SetPoint(48, new Vector2(-0.063508265f, -0.051921226f));
			fpath.SetPoint(49, new Vector2(-0.05153358f, -0.029743541f));
			fpath.SetPoint(50, new Vector2(-0.03271622f, -0.005912253f));
			fpath.SetPoint(51, new Vector2(-0.0070561776f, 0.019475363f));
			fpath.SetPoint(52, new Vector2(0.025351502f, 0.04651658f));
			fpath.SetPoint(53, new Vector2(0.073725425f, 0.084354825f));
			fpath.SetPoint(54, new Vector2(0.095298864f, 0.10303077f));
			fpath.SetPoint(55, new Vector2(0.11221549f, 0.12345759f));
			fpath.SetPoint(56, new Vector2(0.12381002f, 0.14213353f));
			fpath.SetPoint(57, new Vector2(0.13207826f, 0.16178219f));
			fpath.SetPoint(58, new Vector2(0.13711523f, 0.18230627f));
			fpath.SetPoint(59, new Vector2(0.13873085f, 0.2037058f));
			fpath.SetPoint(60, new Vector2(0.13692515f, 0.22831525f));
			fpath.SetPoint(61, new Vector2(0.13131796f, 0.25185472f));
			fpath.SetPoint(62, new Vector2(0.122099355f, 0.27422696f));
			fpath.SetPoint(63, new Vector2(0.109174296f, 0.29552922f));
			fpath.SetPoint(64, new Vector2(0.1010011f, 0.30525628f));
			fpath.SetPoint(65, new Vector2(0.091402344f, 0.31362152f));
			fpath.SetPoint(66, new Vector2(0.080187954f, 0.32081956f));
			fpath.SetPoint(67, new Vector2(0.067452975f, 0.32655853f));
			fpath.SetPoint(68, new Vector2(0.053292435f, 0.33113024f));
			fpath.SetPoint(69, new Vector2(0.037516262f, 0.33434016f));
			fpath.SetPoint(70, new Vector2(0.0014971689f, 0.33696645f));
			fpath.SetPoint(71, new Vector2(-0.017035082f, 0.33618832f));
			fpath.SetPoint(72, new Vector2(-0.03423681f, 0.33375654f));
			fpath.SetPoint(73, new Vector2(-0.049917948f, 0.32976845f));
			fpath.SetPoint(74, new Vector2(-0.06426856f, 0.32422403f));
			fpath.SetPoint(75, new Vector2(-0.07719362f, 0.317026f));
			fpath.SetPoint(76, new Vector2(-0.08878815f, 0.30827165f));
			fpath.SetPoint(77, new Vector2(-0.0988621f, 0.2978637f));
			fpath.SetPoint(78, new Vector2(-0.10760552f, 0.28589943f));
			fpath.SetPoint(79, new Vector2(-0.12167102f, 0.26012272f));
			fpath.SetPoint(80, new Vector2(-0.13174497f, 0.23385967f));
			fpath.SetPoint(81, new Vector2(-0.13782734f, 0.20711027f));
			fpath.SetPoint(82, new Vector2(-0.13982312f, 0.17977725f));
			fpath.SetPoint(83, new Vector2(-0.33141807f, 0.17977725f));
			fpath.SetPoint(84, new Vector2(-0.3276166f, 0.22529987f));
			fpath.SetPoint(85, new Vector2(-0.3202037f, 0.26741803f));
			fpath.SetPoint(86, new Vector2(-0.30908436f, 0.30603442f));
			fpath.SetPoint(87, new Vector2(-0.2944486f, 0.34124637f));
			fpath.SetPoint(88, new Vector2(-0.27610645f, 0.37295657f));
			fpath.SetPoint(89, new Vector2(-0.25415286f, 0.4013596f));
			fpath.SetPoint(90, new Vector2(-0.22858785f, 0.42616358f));
			this.faqGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(32, true);
			fpath.SetPoint(0, new Vector2(0.11384794f, -0.41368046f));
			fpath.SetPoint(1, new Vector2(0.10767687f, -0.43387666f));
			fpath.SetPoint(2, new Vector2(0.09773905f, -0.45247f));
			fpath.SetPoint(3, new Vector2(0.0842749f, -0.46897963f));
			fpath.SetPoint(4, new Vector2(0.067765296f, -0.48244378f));
			fpath.SetPoint(5, new Vector2(0.049171947f, -0.4923816f));
			fpath.SetPoint(6, new Vector2(0.028975725f, -0.49855268f));
			fpath.SetPoint(7, new Vector2(0.007737635f, -0.5006364f));
			fpath.SetPoint(8, new Vector2(-0.013500454f, -0.49855268f));
			fpath.SetPoint(9, new Vector2(-0.033696674f, -0.4923816f));
			fpath.SetPoint(10, new Vector2(-0.052290022f, -0.48244378f));
			fpath.SetPoint(11, new Vector2(-0.06879963f, -0.46897963f));
			fpath.SetPoint(12, new Vector2(-0.082263775f, -0.45247f));
			fpath.SetPoint(13, new Vector2(-0.0922016f, -0.43387666f));
			fpath.SetPoint(14, new Vector2(-0.09837267f, -0.41368046f));
			fpath.SetPoint(15, new Vector2(-0.1004564f, -0.39244238f));
			fpath.SetPoint(16, new Vector2(-0.09837267f, -0.3712043f));
			fpath.SetPoint(17, new Vector2(-0.0922016f, -0.35100806f));
			fpath.SetPoint(18, new Vector2(-0.082263775f, -0.33241472f));
			fpath.SetPoint(19, new Vector2(-0.06879963f, -0.3159051f));
			fpath.SetPoint(20, new Vector2(-0.052290022f, -0.30244094f));
			fpath.SetPoint(21, new Vector2(-0.033696674f, -0.29250312f));
			fpath.SetPoint(22, new Vector2(-0.013500454f, -0.28633207f));
			fpath.SetPoint(23, new Vector2(0.007737635f, -0.28424832f));
			fpath.SetPoint(24, new Vector2(0.028975725f, -0.28633207f));
			fpath.SetPoint(25, new Vector2(0.049171947f, -0.29250312f));
			fpath.SetPoint(26, new Vector2(0.067765296f, -0.30244094f));
			fpath.SetPoint(27, new Vector2(0.0842749f, -0.3159051f));
			fpath.SetPoint(28, new Vector2(0.09773905f, -0.33241472f));
			fpath.SetPoint(29, new Vector2(0.10767687f, -0.35100806f));
			fpath.SetPoint(30, new Vector2(0.11384794f, -0.3712043f));
			fpath.SetPoint(31, new Vector2(0.115931675f, -0.39244238f));
			this.faqGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
		}
		return new FInstancedGeoSprite(this.faqGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.5f,
			color = fillColor
		};
	}

	// Token: 0x060017FF RID: 6143 RVA: 0x000941B8 File Offset: 0x000923B8
	public FContainer GetToggleOff(float size, Color32 fillColor, Color32 buttonColor)
	{
		if (this.toggleOffGeo[0] == null)
		{
			FPath fpath = new FPath(32, true);
			fpath.SetPoint(0, new Vector2(0.238397f, 0.292024f));
			fpath.SetPoint(1, new Vector2(0.294687f, 0.283669f));
			fpath.SetPoint(2, new Vector2(0.348015f, 0.263788f));
			fpath.SetPoint(3, new Vector2(0.396041f, 0.233261f));
			fpath.SetPoint(4, new Vector2(0.436673f, 0.193409f));
			fpath.SetPoint(5, new Vector2(0.468127f, 0.14599f));
			fpath.SetPoint(6, new Vector2(0.489039f, 0.093059f));
			fpath.SetPoint(7, new Vector2(0.498488f, 0.036936f));
			fpath.SetPoint(8, new Vector2(0.496056f, -0.019918f));
			fpath.SetPoint(9, new Vector2(0.481862f, -0.07503f));
			fpath.SetPoint(10, new Vector2(0.456518f, -0.125989f));
			fpath.SetPoint(11, new Vector2(0.42114f, -0.170558f));
			fpath.SetPoint(12, new Vector2(0.377261f, -0.2068f));
			fpath.SetPoint(13, new Vector2(0.326811f, -0.233126f));
			fpath.SetPoint(14, new Vector2(0.271984f, -0.248394f));
			fpath.SetPoint(15, new Vector2(0.215186f, -0.251919f));
			fpath.SetPoint(16, new Vector2(-0.233717f, -0.251919f));
			fpath.SetPoint(17, new Vector2(-0.290007f, -0.243565f));
			fpath.SetPoint(18, new Vector2(-0.343335f, -0.223684f));
			fpath.SetPoint(19, new Vector2(-0.391361f, -0.193156f));
			fpath.SetPoint(20, new Vector2(-0.431993f, -0.153305f));
			fpath.SetPoint(21, new Vector2(-0.463447f, -0.105885f));
			fpath.SetPoint(22, new Vector2(-0.484359f, -0.052955f));
			fpath.SetPoint(23, new Vector2(-0.493801f, 0.003168f));
			fpath.SetPoint(24, new Vector2(-0.491376f, 0.060022f));
			fpath.SetPoint(25, new Vector2(-0.477182f, 0.115134f));
			fpath.SetPoint(26, new Vector2(-0.451838f, 0.166093f));
			fpath.SetPoint(27, new Vector2(-0.416453f, 0.210662f));
			fpath.SetPoint(28, new Vector2(-0.372581f, 0.246904f));
			fpath.SetPoint(29, new Vector2(-0.322124f, 0.27323f));
			fpath.SetPoint(30, new Vector2(-0.267297f, 0.288498f));
			fpath.SetPoint(31, new Vector2(-0.210499f, 0.292024f));
			this.toggleOffGeo[0] = fpath.Fill(FFillType.TriangleFan, null, true);
			fpath = new FPath(30, true);
			fpath.SetPoint(0, new Vector2(-0.06187f, -0.13651f));
			fpath.SetPoint(1, new Vector2(-0.098056f, -0.166399f));
			fpath.SetPoint(2, new Vector2(-0.139664f, -0.188111f));
			fpath.SetPoint(3, new Vector2(-0.184878f, -0.200698f));
			fpath.SetPoint(4, new Vector2(-0.23172f, -0.203609f));
			fpath.SetPoint(5, new Vector2(-0.278144f, -0.196718f));
			fpath.SetPoint(6, new Vector2(-0.322121f, -0.180324f));
			fpath.SetPoint(7, new Vector2(-0.361729f, -0.155147f));
			fpath.SetPoint(8, new Vector2(-0.395236f, -0.122284f));
			fpath.SetPoint(9, new Vector2(-0.421178f, -0.083173f));
			fpath.SetPoint(10, new Vector2(-0.438422f, -0.039522f));
			fpath.SetPoint(11, new Vector2(-0.446213f, 0.006759f));
			fpath.SetPoint(12, new Vector2(-0.444212f, 0.05365f));
			fpath.SetPoint(13, new Vector2(-0.432506f, 0.099099f));
			fpath.SetPoint(14, new Vector2(-0.411606f, 0.141121f));
			fpath.SetPoint(15, new Vector2(-0.382426f, 0.17788f));
			fpath.SetPoint(16, new Vector2(-0.34624f, 0.207768f));
			fpath.SetPoint(17, new Vector2(-0.304632f, 0.22948f));
			fpath.SetPoint(18, new Vector2(-0.259418f, 0.242067f));
			fpath.SetPoint(19, new Vector2(-0.212576f, 0.244978f));
			fpath.SetPoint(20, new Vector2(-0.166152f, 0.238087f));
			fpath.SetPoint(21, new Vector2(-0.122175f, 0.221694f));
			fpath.SetPoint(22, new Vector2(-0.082567f, 0.196515f));
			fpath.SetPoint(23, new Vector2(-0.04906f, 0.163653f));
			fpath.SetPoint(24, new Vector2(-0.023118f, 0.124542f));
			fpath.SetPoint(25, new Vector2(-0.005874f, 0.080891f));
			fpath.SetPoint(26, new Vector2(0.001918f, 0.03461f));
			fpath.SetPoint(27, new Vector2(-8.4E-05f, -0.01228f));
			fpath.SetPoint(28, new Vector2(-0.01179f, -0.05773f));
			fpath.SetPoint(29, new Vector2(-0.03269f, -0.099752f));
			this.toggleOffGeo[1] = fpath.Fill(FFillType.TriangleFan, null, true);
		}
		FContainer fcontainer = new FContainer();
		fcontainer.scale = size;
		fcontainer.AddChild(new FInstancedGeoSprite(this.toggleOffGeo[0], Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard)
		{
			color = fillColor
		});
		fcontainer.AddChild(new FInstancedGeoSprite(this.toggleOffGeo[1], Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard)
		{
			color = buttonColor
		});
		return fcontainer;
	}

	// Token: 0x06001800 RID: 6144 RVA: 0x000947FC File Offset: 0x000929FC
	public FContainer GetToggleOn(float size, Color32 fillColor, Color32 buttonColor)
	{
		if (this.toggleOnGeo[0] == null)
		{
			FPath fpath = new FPath(32, true);
			fpath.SetPoint(0, new Vector2(0.238397f, 0.292024f));
			fpath.SetPoint(1, new Vector2(0.294687f, 0.283669f));
			fpath.SetPoint(2, new Vector2(0.348015f, 0.263788f));
			fpath.SetPoint(3, new Vector2(0.396041f, 0.233261f));
			fpath.SetPoint(4, new Vector2(0.436673f, 0.193409f));
			fpath.SetPoint(5, new Vector2(0.468127f, 0.14599f));
			fpath.SetPoint(6, new Vector2(0.489039f, 0.093059f));
			fpath.SetPoint(7, new Vector2(0.498488f, 0.036936f));
			fpath.SetPoint(8, new Vector2(0.496056f, -0.019918f));
			fpath.SetPoint(9, new Vector2(0.481862f, -0.07503f));
			fpath.SetPoint(10, new Vector2(0.456518f, -0.125989f));
			fpath.SetPoint(11, new Vector2(0.42114f, -0.170558f));
			fpath.SetPoint(12, new Vector2(0.377261f, -0.2068f));
			fpath.SetPoint(13, new Vector2(0.326811f, -0.233126f));
			fpath.SetPoint(14, new Vector2(0.271984f, -0.248394f));
			fpath.SetPoint(15, new Vector2(0.215186f, -0.251919f));
			fpath.SetPoint(16, new Vector2(-0.233717f, -0.251919f));
			fpath.SetPoint(17, new Vector2(-0.290007f, -0.243565f));
			fpath.SetPoint(18, new Vector2(-0.343335f, -0.223684f));
			fpath.SetPoint(19, new Vector2(-0.391361f, -0.193156f));
			fpath.SetPoint(20, new Vector2(-0.431993f, -0.153305f));
			fpath.SetPoint(21, new Vector2(-0.463447f, -0.105885f));
			fpath.SetPoint(22, new Vector2(-0.484359f, -0.052955f));
			fpath.SetPoint(23, new Vector2(-0.493801f, 0.003168f));
			fpath.SetPoint(24, new Vector2(-0.491376f, 0.060022f));
			fpath.SetPoint(25, new Vector2(-0.477182f, 0.115134f));
			fpath.SetPoint(26, new Vector2(-0.451838f, 0.166093f));
			fpath.SetPoint(27, new Vector2(-0.416453f, 0.210662f));
			fpath.SetPoint(28, new Vector2(-0.372581f, 0.246904f));
			fpath.SetPoint(29, new Vector2(-0.322124f, 0.27323f));
			fpath.SetPoint(30, new Vector2(-0.267297f, 0.288498f));
			fpath.SetPoint(31, new Vector2(-0.210499f, 0.292024f));
			this.toggleOnGeo[0] = fpath.Fill(FFillType.TriangleFan, null, true);
			fpath = new FPath(30, true);
			fpath.SetPoint(0, new Vector2(0.387667f, -0.13651f));
			fpath.SetPoint(1, new Vector2(0.351482f, -0.166399f));
			fpath.SetPoint(2, new Vector2(0.309873f, -0.188111f));
			fpath.SetPoint(3, new Vector2(0.26466f, -0.200698f));
			fpath.SetPoint(4, new Vector2(0.217817f, -0.203609f));
			fpath.SetPoint(5, new Vector2(0.171393f, -0.196718f));
			fpath.SetPoint(6, new Vector2(0.127416f, -0.180324f));
			fpath.SetPoint(7, new Vector2(0.087809f, -0.155147f));
			fpath.SetPoint(8, new Vector2(0.054302f, -0.122284f));
			fpath.SetPoint(9, new Vector2(0.028359f, -0.083173f));
			fpath.SetPoint(10, new Vector2(0.011116f, -0.039522f));
			fpath.SetPoint(11, new Vector2(0.003324f, 0.006759f));
			fpath.SetPoint(12, new Vector2(0.005325f, 0.05365f));
			fpath.SetPoint(13, new Vector2(0.017032f, 0.099099f));
			fpath.SetPoint(14, new Vector2(0.037932f, 0.141121f));
			fpath.SetPoint(15, new Vector2(0.067112f, 0.17788f));
			fpath.SetPoint(16, new Vector2(0.103297f, 0.207768f));
			fpath.SetPoint(17, new Vector2(0.144906f, 0.22948f));
			fpath.SetPoint(18, new Vector2(0.190119f, 0.242067f));
			fpath.SetPoint(19, new Vector2(0.236962f, 0.244978f));
			fpath.SetPoint(20, new Vector2(0.283386f, 0.238087f));
			fpath.SetPoint(21, new Vector2(0.327363f, 0.221694f));
			fpath.SetPoint(22, new Vector2(0.36697f, 0.196515f));
			fpath.SetPoint(23, new Vector2(0.400477f, 0.163653f));
			fpath.SetPoint(24, new Vector2(0.42642f, 0.124542f));
			fpath.SetPoint(25, new Vector2(0.443663f, 0.080891f));
			fpath.SetPoint(26, new Vector2(0.451455f, 0.03461f));
			fpath.SetPoint(27, new Vector2(0.449454f, -0.01228f));
			fpath.SetPoint(28, new Vector2(0.437747f, -0.05773f));
			fpath.SetPoint(29, new Vector2(0.416847f, -0.099752f));
			this.toggleOnGeo[1] = fpath.Fill(FFillType.TriangleFan, null, true);
		}
		FContainer fcontainer = new FContainer();
		fcontainer.scale = size;
		fcontainer.AddChild(new FInstancedGeoSprite(this.toggleOnGeo[0], Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard)
		{
			color = fillColor
		});
		fcontainer.AddChild(new FInstancedGeoSprite(this.toggleOnGeo[1], Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard)
		{
			color = buttonColor
		});
		return fcontainer;
	}

	// Token: 0x06001801 RID: 6145 RVA: 0x00094E40 File Offset: 0x00093040
	public FInstancedGeoSprite GetTea(float size, Color32 fillColor, int partitionId, int layer)
	{
		return new FInstancedGeoSprite(this.teaGeo, partitionId, layer, FInstancedGeoShader.Standard)
		{
			color = fillColor,
			scale = size
		};
	}

	// Token: 0x06001802 RID: 6146 RVA: 0x00094E5F File Offset: 0x0009305F
	public FInstancedGeoSprite GetGif(float size, Color32 fillColor, int partitionId, int layer)
	{
		return new FInstancedGeoSprite(this.gifGeo, partitionId, layer, FInstancedGeoShader.Standard)
		{
			color = fillColor,
			scale = size
		};
	}

	// Token: 0x06001803 RID: 6147 RVA: 0x00094E80 File Offset: 0x00093080
	public FInstancedGeoSprite GetBaguette(float size, Color32 fillColor, int partitionId, int layer)
	{
		if (this.baguetteGeo == null)
		{
			FPath fpath = new FPath(37, true);
			fpath.SetPoint(0, new Vector2(-0.280653f, -0.081989f));
			fpath.SetPoint(1, new Vector2(-0.097841f, -0.075559f));
			fpath.SetPoint(2, new Vector2(-0.087735f, -0.059942f));
			fpath.SetPoint(3, new Vector2(-0.101516f, -0.048918f));
			fpath.SetPoint(4, new Vector2(-0.153879f, -0.035138f));
			fpath.SetPoint(5, new Vector2(-0.235639f, -0.028708f));
			fpath.SetPoint(6, new Vector2(-0.242988f, -0.005741f));
			fpath.SetPoint(7, new Vector2(-0.177764f, 0.070507f));
			fpath.SetPoint(8, new Vector2(-0.160309f, 0.079694f));
			fpath.SetPoint(9, new Vector2(-0.051908f, 0.0751f));
			fpath.SetPoint(10, new Vector2(0.037201f, 0.06867f));
			fpath.SetPoint(11, new Vector2(0.04455f, 0.084287f));
			fpath.SetPoint(12, new Vector2(-0.021593f, 0.110009f));
			fpath.SetPoint(13, new Vector2(-0.098759f, 0.123789f));
			fpath.SetPoint(14, new Vector2(-0.111621f, 0.135732f));
			fpath.SetPoint(15, new Vector2(-0.048234f, 0.1982f));
			fpath.SetPoint(16, new Vector2(-0.031698f, 0.208305f));
			fpath.SetPoint(17, new Vector2(0.148358f, 0.203712f));
			fpath.SetPoint(18, new Vector2(0.156626f, 0.216573f));
			fpath.SetPoint(19, new Vector2(0.138253f, 0.235865f));
			fpath.SetPoint(20, new Vector2(0.034445f, 0.253319f));
			fpath.SetPoint(21, new Vector2(0.141009f, 0.316706f));
			fpath.SetPoint(22, new Vector2(0.265027f, 0.36172f));
			fpath.SetPoint(23, new Vector2(0.333008f, 0.36172f));
			fpath.SetPoint(24, new Vector2(0.362405f, 0.340591f));
			fpath.SetPoint(25, new Vector2(0.380778f, 0.302008f));
			fpath.SetPoint(26, new Vector2(0.367917f, 0.240458f));
			fpath.SetPoint(27, new Vector2(0.31096f, 0.145837f));
			fpath.SetPoint(28, new Vector2(0.171325f, -0.016765f));
			fpath.SetPoint(29, new Vector2(-0.016999f, -0.192228f));
			fpath.SetPoint(30, new Vector2(-0.217266f, -0.352992f));
			fpath.SetPoint(31, new Vector2(-0.275141f, -0.37504f));
			fpath.SetPoint(32, new Vector2(-0.341284f, -0.366772f));
			fpath.SetPoint(33, new Vector2(-0.376193f, -0.32727f));
			fpath.SetPoint(34, new Vector2(-0.377112f, -0.256534f));
			fpath.SetPoint(35, new Vector2(-0.343122f, -0.167424f));
			fpath.SetPoint(36, new Vector2(-0.309132f, -0.110468f));
			this.baguetteGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.baguetteGeo, partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001804 RID: 6148 RVA: 0x00095220 File Offset: 0x00093420
	public FInstancedGeoSprite GetHotDog(float size, Color32 fillColor, int partitionId, int layer)
	{
		if (this.hotDogGeo == null)
		{
			FPath fpath = new FPath(14, true);
			fpath.SetPoint(0, new Vector2(-0.36116f, 0.003445f));
			fpath.SetPoint(1, new Vector2(-0.333601f, 0.099904f));
			fpath.SetPoint(2, new Vector2(-0.24541f, 0.207387f));
			fpath.SetPoint(3, new Vector2(-0.124147f, 0.297415f));
			fpath.SetPoint(4, new Vector2(-0.001966f, 0.353453f));
			fpath.SetPoint(5, new Vector2(0.101841f, 0.358964f));
			fpath.SetPoint(6, new Vector2(0.159717f, 0.338754f));
			fpath.SetPoint(7, new Vector2(0.156961f, 0.315788f));
			fpath.SetPoint(8, new Vector2(0.063258f, 0.281798f));
			fpath.SetPoint(9, new Vector2(-0.042387f, 0.229434f));
			fpath.SetPoint(10, new Vector2(-0.165487f, 0.127464f));
			fpath.SetPoint(11, new Vector2(-0.258271f, 0.039273f));
			fpath.SetPoint(12, new Vector2(-0.338194f, -0.076478f));
			fpath.SetPoint(13, new Vector2(-0.36116f, -0.084745f));
			this.hotDogGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(19, true);
			fpath.SetPoint(0, new Vector2(0.34161f, 0.095311f));
			fpath.SetPoint(1, new Vector2(0.351715f, 0.035598f));
			fpath.SetPoint(2, new Vector2(0.32783f, -0.029626f));
			fpath.SetPoint(3, new Vector2(0.258013f, -0.084745f));
			fpath.SetPoint(4, new Vector2(0.172578f, -0.127003f));
			fpath.SetPoint(5, new Vector2(0.10919f, -0.187635f));
			fpath.SetPoint(6, new Vector2(0.072444f, -0.267558f));
			fpath.SetPoint(7, new Vector2(0.039373f, -0.301548f));
			fpath.SetPoint(8, new Vector2(-0.032282f, -0.344725f));
			fpath.SetPoint(9, new Vector2(-0.100263f, -0.34748f));
			fpath.SetPoint(10, new Vector2(-0.148951f, -0.32084f));
			fpath.SetPoint(11, new Vector2(-0.189372f, -0.271232f));
			fpath.SetPoint(12, new Vector2(-0.184779f, -0.165587f));
			fpath.SetPoint(13, new Vector2(-0.135171f, -0.069128f));
			fpath.SetPoint(14, new Vector2(-0.069028f, 0.016307f));
			fpath.SetPoint(15, new Vector2(0.030187f, 0.087043f));
			fpath.SetPoint(16, new Vector2(0.13675f, 0.126545f));
			fpath.SetPoint(17, new Vector2(0.240558f, 0.138487f));
			fpath.SetPoint(18, new Vector2(0.31405f, 0.121033f));
			this.hotDogGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(49, true);
			fpath.SetPoint(0, new Vector2(-0.246329f, 0.010795f));
			fpath.SetPoint(1, new Vector2(-0.163649f, 0.094392f));
			fpath.SetPoint(2, new Vector2(-0.067191f, 0.173396f));
			fpath.SetPoint(3, new Vector2(0.021f, 0.227597f));
			fpath.SetPoint(4, new Vector2(0.133994f, 0.277204f));
			fpath.SetPoint(5, new Vector2(0.217592f, 0.309357f));
			fpath.SetPoint(6, new Vector2(0.28006f, 0.312113f));
			fpath.SetPoint(7, new Vector2(0.308538f, 0.295577f));
			fpath.SetPoint(8, new Vector2(0.326912f, 0.299252f));
			fpath.SetPoint(9, new Vector2(0.328749f, 0.323137f));
			fpath.SetPoint(10, new Vector2(0.354471f, 0.345185f));
			fpath.SetPoint(11, new Vector2(0.382031f, 0.34151f));
			fpath.SetPoint(12, new Vector2(0.388461f, 0.319462f));
			fpath.SetPoint(13, new Vector2(0.367332f, 0.299252f));
			fpath.SetPoint(14, new Vector2(0.363658f, 0.285472f));
			fpath.SetPoint(15, new Vector2(0.382031f, 0.280879f));
			fpath.SetPoint(16, new Vector2(0.402241f, 0.285472f));
			fpath.SetPoint(17, new Vector2(0.406835f, 0.263424f));
			fpath.SetPoint(18, new Vector2(0.395811f, 0.239539f));
			fpath.SetPoint(19, new Vector2(0.371926f, 0.235865f));
			fpath.SetPoint(20, new Vector2(0.359983f, 0.246889f));
			fpath.SetPoint(21, new Vector2(0.348959f, 0.250563f));
			fpath.SetPoint(22, new Vector2(0.342529f, 0.209224f));
			fpath.SetPoint(23, new Vector2(0.330586f, 0.174315f));
			fpath.SetPoint(24, new Vector2(0.311295f, 0.166966f));
			fpath.SetPoint(25, new Vector2(0.236883f, 0.18442f));
			fpath.SetPoint(26, new Vector2(0.16431f, 0.168803f));
			fpath.SetPoint(27, new Vector2(0.066014f, 0.140325f));
			fpath.SetPoint(28, new Vector2(-0.014828f, 0.094392f));
			fpath.SetPoint(29, new Vector2(-0.083727f, 0.043866f));
			fpath.SetPoint(30, new Vector2(-0.138846f, -0.016765f));
			fpath.SetPoint(31, new Vector2(-0.19029f, -0.095769f));
			fpath.SetPoint(32, new Vector2(-0.217851f, -0.16375f));
			fpath.SetPoint(33, new Vector2(-0.220606f, -0.252859f));
			fpath.SetPoint(34, new Vector2(-0.214176f, -0.292361f));
			fpath.SetPoint(35, new Vector2(-0.234386f, -0.297873f));
			fpath.SetPoint(36, new Vector2(-0.237142f, -0.317165f));
			fpath.SetPoint(37, new Vector2(-0.216013f, -0.331863f));
			fpath.SetPoint(38, new Vector2(-0.219688f, -0.353911f));
			fpath.SetPoint(39, new Vector2(-0.24541f, -0.363098f));
			fpath.SetPoint(40, new Vector2(-0.258271f, -0.341969f));
			fpath.SetPoint(41, new Vector2(-0.275725f, -0.359423f));
			fpath.SetPoint(42, new Vector2(-0.312472f, -0.352992f));
			fpath.SetPoint(43, new Vector2(-0.301448f, -0.324514f));
			fpath.SetPoint(44, new Vector2(-0.283993f, -0.30706f));
			fpath.SetPoint(45, new Vector2(-0.324414f, -0.280419f));
			fpath.SetPoint(46, new Vector2(-0.346462f, -0.234486f));
			fpath.SetPoint(47, new Vector2(-0.343706f, -0.162831f));
			fpath.SetPoint(48, new Vector2(-0.319821f, -0.086583f));
			this.hotDogGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
		}
		return new FInstancedGeoSprite(this.hotDogGeo, partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001805 RID: 6149 RVA: 0x00095A04 File Offset: 0x00093C04
	public FGeoSprite GetClockOutline(float radius, Color32 fillColor, int layer = 0)
	{
		FPath fpath = new FPath(true);
		fpath.AddCircle(Vector2.zero, 1f, 1f);
		return new FGeoSprite(fpath.Stroke(new FSolidBrush(2.5f / radius, -1f, -1f), FStrokePosition.INNER, true, 0f, null, FStrokeAlphaFringeGeneration.All), Main.Instance.Scene.MenuDetailPartitionId, layer, null, -1, null)
		{
			color = fillColor
		};
	}

	// Token: 0x06001806 RID: 6150 RVA: 0x00095A78 File Offset: 0x00093C78
	public FGeoSprite GetClockFace(float radius, Color32 fillColor, int layer = 0)
	{
		FGeo fgeo = null;
		float num = 2.5f / radius;
		FPath fpath = new FPath(2, false);
		for (int i = 0; i < 12; i++)
		{
			float num2 = (radius - 2f) / radius;
			bool flag = i % 3 == 0;
			float num3 = (flag ? (radius - radius * 0.26f - 2f) : (radius - radius * 0.2083f - 2f)) / radius;
			float num4 = (float)i / 12f * 360f;
			fpath.SetPoint(0, new Vector2(0f, num2 - num).GetRotatedVector(num4));
			fpath.SetPoint(1, new Vector2(0f, num3 - num).GetRotatedVector(num4));
			FGeo fgeo2 = fpath.Stroke(new FSolidBrush((flag ? 1f : 0.7f) / radius, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
			if (fgeo == null)
			{
				fgeo = fgeo2;
			}
			else
			{
				fgeo.AddGeo(fgeo2);
			}
		}
		fgeo.Build();
		return new FGeoSprite(fgeo, Main.Instance.Scene.MenuDetailPartitionId, layer, null, -1, null)
		{
			color = fillColor
		};
	}

	// Token: 0x06001807 RID: 6151 RVA: 0x00095BA0 File Offset: 0x00093DA0
	public FGeoSprite GetClockHourHand(float radius, Color32 fillColor, int layer = 0)
	{
		float num = 2.5f / radius;
		FPath fpath = new FPath(2, false);
		fpath.SetPoint(0, new Vector2(0f, -4f / radius + num));
		fpath.SetPoint(1, new Vector2(0f, radius * 0.573f / radius - num));
		return new FGeoSprite(fpath.Stroke(new FSolidBrush(radius * 0.104f / radius, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All), Main.Instance.Scene.MenuDetailPartitionId, layer, null, -1, null)
		{
			color = fillColor
		};
	}

	// Token: 0x06001808 RID: 6152 RVA: 0x00095C40 File Offset: 0x00093E40
	public FContainer GetClockIcon(float size, Color32 fillColor, Color32 outlineColor, Color32 detailColor, int hour = 0, int layer = 0)
	{
		float num = 19.2f;
		FContainer fcontainer = new FContainer();
		FPath fpath = new FPath(true);
		fpath.AddCircle(Vector2.zero, 1f, 1f);
		fcontainer.AddChild(new FGeoSprite(fpath.Fill(FFillType.TriangleFanMidpoint, null, true), Main.Instance.Scene.MenuDetailPartitionId, layer, null, -1, null)
		{
			color = fillColor
		});
		fcontainer.AddChild(this.GetClockFace(num, detailColor, layer));
		FGeoSprite clockHourHand = this.GetClockHourHand(num, detailColor, layer);
		clockHourHand.rotation = (float)hour / 12f * 360f;
		fcontainer.AddChild(clockHourHand);
		fcontainer.scale *= size * 0.6f;
		return fcontainer;
	}

	// Token: 0x06001809 RID: 6153 RVA: 0x00095CF8 File Offset: 0x00093EF8
	public FInstancedGeoSprite GetSurroundingEntries(float size, Color32 fillColor)
	{
		if (this.surroundingGeo == null)
		{
			FPath fpath = new FPath(4, true);
			fpath.SetPoint(0, new Vector2(0.5013771f, 0.40343052f));
			fpath.SetPoint(1, new Vector2(0.5013771f, 0.23117928f));
			fpath.SetPoint(2, new Vector2(-0.2510888f, 0.23117928f));
			fpath.SetPoint(3, new Vector2(-0.2510888f, 0.40343052f));
			this.surroundingGeo = fpath.Fill(FFillType.TriangleFan, null, true);
			fpath = new FPath(4, true);
			fpath.SetPoint(0, new Vector2(-0.32912678f, 0.40343052f));
			fpath.SetPoint(1, new Vector2(-0.32912678f, 0.23117928f));
			fpath.SetPoint(2, new Vector2(-0.501378f, 0.23117928f));
			fpath.SetPoint(3, new Vector2(-0.501378f, 0.40343052f));
			this.surroundingGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
			fpath = new FPath(4, true);
			fpath.SetPoint(0, new Vector2(0.5013771f, 0.08612562f));
			fpath.SetPoint(1, new Vector2(0.5013771f, -0.08612562f));
			fpath.SetPoint(2, new Vector2(-0.2510888f, -0.08612562f));
			fpath.SetPoint(3, new Vector2(-0.2510888f, 0.08612562f));
			this.surroundingGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
			fpath = new FPath(4, true);
			fpath.SetPoint(0, new Vector2(-0.32912678f, 0.08612562f));
			fpath.SetPoint(1, new Vector2(-0.32912678f, -0.08612562f));
			fpath.SetPoint(2, new Vector2(-0.501378f, -0.08612562f));
			fpath.SetPoint(3, new Vector2(-0.501378f, 0.08612562f));
			this.surroundingGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
			fpath = new FPath(4, true);
			fpath.SetPoint(0, new Vector2(0.5013771f, -0.23117928f));
			fpath.SetPoint(1, new Vector2(0.5013771f, -0.40343052f));
			fpath.SetPoint(2, new Vector2(-0.2510888f, -0.40343052f));
			fpath.SetPoint(3, new Vector2(-0.2510888f, -0.23117928f));
			this.surroundingGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
			fpath = new FPath(4, true);
			fpath.SetPoint(0, new Vector2(-0.32912678f, -0.23117928f));
			fpath.SetPoint(1, new Vector2(-0.32912678f, -0.40343052f));
			fpath.SetPoint(2, new Vector2(-0.501378f, -0.40343052f));
			fpath.SetPoint(3, new Vector2(-0.501378f, -0.23117928f));
			this.surroundingGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
		}
		return new FInstancedGeoSprite(this.surroundingGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x0600180A RID: 6154 RVA: 0x00096020 File Offset: 0x00094220
	public FInstancedGeoSprite GetHistogram(float size, Color32 fillColor)
	{
		if (this.histogramGeo == null)
		{
			FPath fpath = new FPath(4, true);
			fpath.SetPoint(3, new Vector2(-0.51110494f, -0.47181365f));
			fpath.SetPoint(2, new Vector2(-0.21776792f, -0.47181365f));
			fpath.SetPoint(1, new Vector2(-0.21776792f, 0.3321471f));
			fpath.SetPoint(0, new Vector2(-0.51110494f, 0.3321471f));
			this.histogramGeo = fpath.Fill(FFillType.TriangleFan, null, true);
			fpath = new FPath(4, true);
			fpath.SetPoint(3, new Vector2(-0.10912458f, -0.47181365f));
			fpath.SetPoint(2, new Vector2(0.18421245f, -0.47181365f));
			fpath.SetPoint(1, new Vector2(0.18421245f, 0.6146199f));
			fpath.SetPoint(0, new Vector2(-0.10912458f, 0.6146199f));
			this.histogramGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
			fpath = new FPath(4, true);
			fpath.SetPoint(3, new Vector2(0.28199145f, -0.47181365f));
			fpath.SetPoint(2, new Vector2(0.57532847f, -0.47181365f));
			fpath.SetPoint(1, new Vector2(0.57532847f, 0.11486051f));
			fpath.SetPoint(0, new Vector2(0.28199145f, 0.11486051f));
			this.histogramGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
		}
		return new FInstancedGeoSprite(this.histogramGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x0600180B RID: 6155 RVA: 0x000961D4 File Offset: 0x000943D4
	public FInstancedGeoSprite GetFriends(float size, Color32 fillColor)
	{
		if (this.friendsGeo == null)
		{
			FPath fpath = new FPath(41, true);
			fpath.SetPoint(0, new Vector2(-0.28949535f, -0.076927766f));
			fpath.SetPoint(1, new Vector2(-0.24269147f, -0.08037711f));
			fpath.SetPoint(2, new Vector2(-0.19698456f, -0.09054233f));
			fpath.SetPoint(3, new Vector2(-0.15322782f, -0.10717964f));
			fpath.SetPoint(4, new Vector2(-0.11227444f, -0.13010623f));
			fpath.SetPoint(5, new Vector2(-0.13494506f, -0.16587949f));
			fpath.SetPoint(6, new Vector2(-0.15432478f, -0.20360292f));
			fpath.SetPoint(7, new Vector2(-0.17016985f, -0.24293524f));
			fpath.SetPoint(8, new Vector2(-0.18223646f, -0.28354734f));
			fpath.SetPoint(9, new Vector2(-0.19064654f, -0.32509798f));
			fpath.SetPoint(10, new Vector2(-0.19527817f, -0.36722144f));
			fpath.SetPoint(11, new Vector2(-0.19576572f, -0.40960088f));
			fpath.SetPoint(12, new Vector2(-0.19576572f, -0.4518828f));
			fpath.SetPoint(13, new Vector2(-0.19576572f, -0.48644942f));
			fpath.SetPoint(14, new Vector2(-0.19576572f, -0.5204188f));
			fpath.SetPoint(15, new Vector2(-0.5389941f, -0.5204188f));
			fpath.SetPoint(16, new Vector2(-0.6124908f, -0.52002877f));
			fpath.SetPoint(17, new Vector2(-0.6124908f, -0.5178836f));
			fpath.SetPoint(18, new Vector2(-0.6124908f, -0.5115699f));
			fpath.SetPoint(19, new Vector2(-0.6124908f, -0.49861357f));
			fpath.SetPoint(20, new Vector2(-0.6124908f, -0.48799735f));
			fpath.SetPoint(21, new Vector2(-0.6124908f, -0.4765036f));
			fpath.SetPoint(22, new Vector2(-0.6124908f, -0.4516878f));
			fpath.SetPoint(23, new Vector2(-0.6124908f, -0.42566535f));
			fpath.SetPoint(24, new Vector2(-0.6124908f, -0.3999232f));
			fpath.SetPoint(25, new Vector2(-0.6109063f, -0.36689237f));
			fpath.SetPoint(26, new Vector2(-0.605909f, -0.33482438f));
			fpath.SetPoint(27, new Vector2(-0.59798646f, -0.30386558f));
			fpath.SetPoint(28, new Vector2(-0.5871387f, -0.27419877f));
			fpath.SetPoint(29, new Vector2(-0.5734876f, -0.24595799f));
			fpath.SetPoint(30, new Vector2(-0.55739874f, -0.2193261f));
			fpath.SetPoint(31, new Vector2(-0.5387503f, -0.19446154f));
			fpath.SetPoint(32, new Vector2(-0.517908f, -0.17152277f));
			fpath.SetPoint(33, new Vector2(-0.49499357f, -0.15068042f));
			fpath.SetPoint(34, new Vector2(-0.470129f, -0.13208076f));
			fpath.SetPoint(35, new Vector2(-0.44343618f, -0.11590661f));
			fpath.SetPoint(36, new Vector2(-0.41528073f, -0.102304235f));
			fpath.SetPoint(37, new Vector2(-0.38554078f, -0.091444276f));
			fpath.SetPoint(38, new Vector2(-0.35458195f, -0.08348518f));
			fpath.SetPoint(39, new Vector2(-0.3225262f, -0.0785854f));
			fpath.SetPoint(40, new Vector2(-0.28949535f, -0.076927766f));
			this.friendsGeo = fpath.Fill(FFillType.TriangleFan, null, true);
			fpath = new FPath(64, true);
			fpath.SetPoint(0, new Vector2(0.4973947f, 0.24820067f));
			fpath.SetPoint(1, new Vector2(0.49398193f, 0.22510345f));
			fpath.SetPoint(2, new Vector2(0.48837522f, 0.2025669f));
			fpath.SetPoint(3, new Vector2(0.48057458f, 0.18073729f));
			fpath.SetPoint(4, new Vector2(0.47057998f, 0.15977305f));
			fpath.SetPoint(5, new Vector2(0.45863524f, 0.13982046f));
			fpath.SetPoint(6, new Vector2(0.44474036f, 0.12106235f));
			fpath.SetPoint(7, new Vector2(0.4290172f, 0.103620596f));
			fpath.SetPoint(8, new Vector2(0.41158763f, 0.08783648f));
			fpath.SetPoint(9, new Vector2(0.39281732f, 0.07394158f));
			fpath.SetPoint(10, new Vector2(0.37282816f, 0.062009033f));
			fpath.SetPoint(11, new Vector2(0.35186392f, 0.052099776f));
			fpath.SetPoint(12, new Vector2(0.3300465f, 0.04428694f));
			fpath.SetPoint(13, new Vector2(0.30749777f, 0.038619287f));
			fpath.SetPoint(14, new Vector2(0.28446147f, 0.035169937f));
			fpath.SetPoint(15, new Vector2(0.26093766f, 0.03401203f));
			fpath.SetPoint(16, new Vector2(0.23741384f, 0.035169937f));
			fpath.SetPoint(17, new Vector2(0.21437757f, 0.038619287f));
			fpath.SetPoint(18, new Vector2(0.19182883f, 0.04428694f));
			fpath.SetPoint(19, new Vector2(0.1700114f, 0.052099776f));
			fpath.SetPoint(20, new Vector2(0.14904717f, 0.062009033f));
			fpath.SetPoint(21, new Vector2(0.12905802f, 0.07394158f));
			fpath.SetPoint(22, new Vector2(0.11028771f, 0.08783648f));
			fpath.SetPoint(23, new Vector2(0.09285814f, 0.103620596f));
			fpath.SetPoint(24, new Vector2(0.07713497f, 0.12106235f));
			fpath.SetPoint(25, new Vector2(0.06324007f, 0.13982046f));
			fpath.SetPoint(26, new Vector2(0.051295333f, 0.15977305f));
			fpath.SetPoint(27, new Vector2(0.04130076f, 0.18073729f));
			fpath.SetPoint(28, new Vector2(0.033500113f, 0.2025669f));
			fpath.SetPoint(29, new Vector2(0.0278934f, 0.22510345f));
			fpath.SetPoint(30, new Vector2(0.024480617f, 0.24820067f));
			fpath.SetPoint(31, new Vector2(0.023261767f, 0.27168792f));
			fpath.SetPoint(32, new Vector2(0.024480617f, 0.29517516f));
			fpath.SetPoint(33, new Vector2(0.0278934f, 0.3182724f));
			fpath.SetPoint(34, new Vector2(0.033500113f, 0.34080896f));
			fpath.SetPoint(35, new Vector2(0.04130076f, 0.36263856f));
			fpath.SetPoint(36, new Vector2(0.051295333f, 0.3836028f));
			fpath.SetPoint(37, new Vector2(0.06324007f, 0.4035554f));
			fpath.SetPoint(38, new Vector2(0.07713497f, 0.4223135f));
			fpath.SetPoint(39, new Vector2(0.09285814f, 0.43975526f));
			fpath.SetPoint(40, new Vector2(0.11028771f, 0.45553938f));
			fpath.SetPoint(41, new Vector2(0.12905802f, 0.46943426f));
			fpath.SetPoint(42, new Vector2(0.14904717f, 0.4813668f));
			fpath.SetPoint(43, new Vector2(0.1700114f, 0.4912761f));
			fpath.SetPoint(44, new Vector2(0.19182883f, 0.4990889f));
			fpath.SetPoint(45, new Vector2(0.21437757f, 0.50475657f));
			fpath.SetPoint(46, new Vector2(0.23741384f, 0.5082059f));
			fpath.SetPoint(47, new Vector2(0.26093766f, 0.50936383f));
			fpath.SetPoint(48, new Vector2(0.28446147f, 0.5082059f));
			fpath.SetPoint(49, new Vector2(0.30749777f, 0.50475657f));
			fpath.SetPoint(50, new Vector2(0.3300465f, 0.4990889f));
			fpath.SetPoint(51, new Vector2(0.35186392f, 0.4912761f));
			fpath.SetPoint(52, new Vector2(0.37282816f, 0.4813668f));
			fpath.SetPoint(53, new Vector2(0.39281732f, 0.46943426f));
			fpath.SetPoint(54, new Vector2(0.41158763f, 0.45553938f));
			fpath.SetPoint(55, new Vector2(0.4290172f, 0.43975526f));
			fpath.SetPoint(56, new Vector2(0.44474036f, 0.4223135f));
			fpath.SetPoint(57, new Vector2(0.45863524f, 0.4035554f));
			fpath.SetPoint(58, new Vector2(0.47057998f, 0.3836028f));
			fpath.SetPoint(59, new Vector2(0.48057458f, 0.36263856f));
			fpath.SetPoint(60, new Vector2(0.48837522f, 0.34080896f));
			fpath.SetPoint(61, new Vector2(0.49398193f, 0.3182724f));
			fpath.SetPoint(62, new Vector2(0.4973947f, 0.29517516f));
			fpath.SetPoint(63, new Vector2(0.49861357f, 0.27168792f));
			this.friendsGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
			fpath = new FPath(64, true);
			fpath.SetPoint(0, new Vector2(-0.069249004f, 0.17687352f));
			fpath.SetPoint(1, new Vector2(-0.07241802f, 0.15555583f));
			fpath.SetPoint(2, new Vector2(-0.07765908f, 0.13475004f));
			fpath.SetPoint(3, new Vector2(-0.0848503f, 0.11460244f));
			fpath.SetPoint(4, new Vector2(-0.093991674f, 0.09524709f));
			fpath.SetPoint(5, new Vector2(-0.104961336f, 0.07684244f));
			fpath.SetPoint(6, new Vector2(-0.11788115f, 0.059510387f));
			fpath.SetPoint(7, new Vector2(-0.13238548f, 0.04342156f));
			fpath.SetPoint(8, new Vector2(-0.1484743f, 0.028844103f));
			fpath.SetPoint(9, new Vector2(-0.16578199f, 0.016021794f));
			fpath.SetPoint(10, new Vector2(-0.18418664f, 0.0050155707f));
			fpath.SetPoint(11, new Vector2(-0.20356636f, -0.0041379984f));
			fpath.SetPoint(12, new Vector2(-0.2236774f, -0.011353594f));
			fpath.SetPoint(13, new Vector2(-0.24451974f, -0.016582465f));
			fpath.SetPoint(14, new Vector2(-0.26584962f, -0.019763665f));
			fpath.SetPoint(15, new Vector2(-0.28754517f, -0.020836253f));
			fpath.SetPoint(16, new Vector2(-0.30924073f, -0.019763665f));
			fpath.SetPoint(17, new Vector2(-0.3305706f, -0.016582465f));
			fpath.SetPoint(18, new Vector2(-0.35141295f, -0.011353594f));
			fpath.SetPoint(19, new Vector2(-0.37152398f, -0.0041379984f));
			fpath.SetPoint(20, new Vector2(-0.3909037f, 0.0050155707f));
			fpath.SetPoint(21, new Vector2(-0.40930837f, 0.016021794f));
			fpath.SetPoint(22, new Vector2(-0.42661604f, 0.028844103f));
			fpath.SetPoint(23, new Vector2(-0.4427049f, 0.04342156f));
			fpath.SetPoint(24, new Vector2(-0.4572092f, 0.059510387f));
			fpath.SetPoint(25, new Vector2(-0.470129f, 0.07684244f));
			fpath.SetPoint(26, new Vector2(-0.48109868f, 0.09524709f));
			fpath.SetPoint(27, new Vector2(-0.49024007f, 0.11460244f));
			fpath.SetPoint(28, new Vector2(-0.49743128f, 0.13475004f));
			fpath.SetPoint(29, new Vector2(-0.5026723f, 0.15555583f));
			fpath.SetPoint(30, new Vector2(-0.5058413f, 0.17687352f));
			fpath.SetPoint(31, new Vector2(-0.5069383f, 0.19855689f));
			fpath.SetPoint(32, new Vector2(-0.5058413f, 0.22024024f));
			fpath.SetPoint(33, new Vector2(-0.5026723f, 0.24155794f));
			fpath.SetPoint(34, new Vector2(-0.49743128f, 0.26236373f));
			fpath.SetPoint(35, new Vector2(-0.49024007f, 0.28251132f));
			fpath.SetPoint(36, new Vector2(-0.48109868f, 0.30186668f));
			fpath.SetPoint(37, new Vector2(-0.470129f, 0.3202713f));
			fpath.SetPoint(38, new Vector2(-0.4572092f, 0.33760336f));
			fpath.SetPoint(39, new Vector2(-0.4427049f, 0.3536922f));
			fpath.SetPoint(40, new Vector2(-0.42661604f, 0.36826965f));
			fpath.SetPoint(41, new Vector2(-0.40930837f, 0.38109198f));
			fpath.SetPoint(42, new Vector2(-0.3909037f, 0.3920982f));
			fpath.SetPoint(43, new Vector2(-0.37152398f, 0.40125176f));
			fpath.SetPoint(44, new Vector2(-0.35141295f, 0.40846735f));
			fpath.SetPoint(45, new Vector2(-0.3305706f, 0.41369623f));
			fpath.SetPoint(46, new Vector2(-0.30924073f, 0.41687742f));
			fpath.SetPoint(47, new Vector2(-0.28754517f, 0.41795f));
			fpath.SetPoint(48, new Vector2(-0.26584962f, 0.41687742f));
			fpath.SetPoint(49, new Vector2(-0.24451974f, 0.41369623f));
			fpath.SetPoint(50, new Vector2(-0.2236774f, 0.40846735f));
			fpath.SetPoint(51, new Vector2(-0.20356636f, 0.40125176f));
			fpath.SetPoint(52, new Vector2(-0.18418664f, 0.3920982f));
			fpath.SetPoint(53, new Vector2(-0.16578199f, 0.38109198f));
			fpath.SetPoint(54, new Vector2(-0.1484743f, 0.36826965f));
			fpath.SetPoint(55, new Vector2(-0.13238548f, 0.3536922f));
			fpath.SetPoint(56, new Vector2(-0.11788115f, 0.33760336f));
			fpath.SetPoint(57, new Vector2(-0.104961336f, 0.3202713f));
			fpath.SetPoint(58, new Vector2(-0.093991674f, 0.30186668f));
			fpath.SetPoint(59, new Vector2(-0.0848503f, 0.28251132f));
			fpath.SetPoint(60, new Vector2(-0.07765908f, 0.26236373f));
			fpath.SetPoint(61, new Vector2(-0.07241802f, 0.24155794f));
			fpath.SetPoint(62, new Vector2(-0.069249004f, 0.22024024f));
			fpath.SetPoint(63, new Vector2(-0.06815204f, 0.19855689f));
			this.friendsGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
			fpath = new FPath(51, true);
			fpath.SetPoint(0, new Vector2(0.26093766f, -0.033877958f));
			fpath.SetPoint(1, new Vector2(0.29774696f, -0.035742797f));
			fpath.SetPoint(2, new Vector2(0.3334593f, -0.04119106f));
			fpath.SetPoint(3, new Vector2(0.36783087f, -0.050052106f));
			fpath.SetPoint(4, new Vector2(0.40086174f, -0.062143106f));
			fpath.SetPoint(5, new Vector2(0.43230808f, -0.07728123f));
			fpath.SetPoint(6, new Vector2(0.46192616f, -0.09528366f));
			fpath.SetPoint(7, new Vector2(0.48959407f, -0.11599193f));
			fpath.SetPoint(8, new Vector2(0.51518995f, -0.13919885f));
			fpath.SetPoint(9, new Vector2(0.5383481f, -0.16473377f));
			fpath.SetPoint(10, new Vector2(0.55906856f, -0.19241387f));
			fpath.SetPoint(11, new Vector2(0.57710755f, -0.22205633f));
			fpath.SetPoint(12, new Vector2(0.5922213f, -0.25349048f));
			fpath.SetPoint(13, new Vector2(0.6042879f, -0.28652135f));
			fpath.SetPoint(14, new Vector2(0.6131855f, -0.32097825f));
			fpath.SetPoint(15, new Vector2(0.61867034f, -0.3566784f));
			fpath.SetPoint(16, new Vector2(0.62049866f, -0.39343894f));
			fpath.SetPoint(17, new Vector2(0.62049866f, -0.42150906f));
			fpath.SetPoint(18, new Vector2(0.62049866f, -0.44848222f));
			fpath.SetPoint(19, new Vector2(0.62049866f, -0.4732371f));
			fpath.SetPoint(20, new Vector2(0.62049866f, -0.49467668f));
			fpath.SetPoint(21, new Vector2(0.62049866f, -0.50724304f));
			fpath.SetPoint(22, new Vector2(0.62049866f, -0.5151412f));
			fpath.SetPoint(23, new Vector2(0.62049866f, -0.5204188f));
			fpath.SetPoint(24, new Vector2(0.5471238f, -0.5204188f));
			fpath.SetPoint(25, new Vector2(-0.025248494f, -0.5204188f));
			fpath.SetPoint(26, new Vector2(-0.098623306f, -0.5204188f));
			fpath.SetPoint(27, new Vector2(-0.098623306f, -0.5138248f));
			fpath.SetPoint(28, new Vector2(-0.098623306f, -0.5058901f));
			fpath.SetPoint(29, new Vector2(-0.098623306f, -0.49467668f));
			fpath.SetPoint(30, new Vector2(-0.098623306f, -0.48504776f));
			fpath.SetPoint(31, new Vector2(-0.098623306f, -0.47391963f));
			fpath.SetPoint(32, new Vector2(-0.098623306f, -0.44845784f));
			fpath.SetPoint(33, new Vector2(-0.098623306f, -0.42078993f));
			fpath.SetPoint(34, new Vector2(-0.098623306f, -0.39343894f));
			fpath.SetPoint(35, new Vector2(-0.09679503f, -0.3566784f));
			fpath.SetPoint(36, new Vector2(-0.0913102f, -0.32097825f));
			fpath.SetPoint(37, new Vector2(-0.08241259f, -0.28652135f));
			fpath.SetPoint(38, new Vector2(-0.07034597f, -0.25349048f));
			fpath.SetPoint(39, new Vector2(-0.055232223f, -0.22205633f));
			fpath.SetPoint(40, new Vector2(-0.03719323f, -0.19241387f));
			fpath.SetPoint(41, new Vector2(-0.016472768f, -0.16473377f));
			fpath.SetPoint(42, new Vector2(0.006685396f, -0.13919885f));
			fpath.SetPoint(43, new Vector2(0.03228126f, -0.11599193f));
			fpath.SetPoint(44, new Vector2(0.059949175f, -0.09528366f));
			fpath.SetPoint(45, new Vector2(0.089567244f, -0.07728123f));
			fpath.SetPoint(46, new Vector2(0.1210136f, -0.062143106f));
			fpath.SetPoint(47, new Vector2(0.15404445f, -0.050052106f));
			fpath.SetPoint(48, new Vector2(0.18841605f, -0.04119106f));
			fpath.SetPoint(49, new Vector2(0.22412837f, -0.035742797f));
			fpath.SetPoint(50, new Vector2(0.26093766f, -0.033877958f));
			this.friendsGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
		}
		return new FInstancedGeoSprite(this.friendsGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x0600180C RID: 6156 RVA: 0x00097648 File Offset: 0x00095848
	public FInstancedGeoSprite GetDisk(float size, Color32 fillColor)
	{
		if (this.bookmarkGeo == null)
		{
			FPath fpath = new FPath(5, true);
			fpath.SetPoint(0, new Vector2(0.40852827f, -0.6316931f));
			fpath.SetPoint(1, new Vector2(-0.007164329f, -0.21603781f));
			fpath.SetPoint(2, new Vector2(-0.40651748f, -0.61543447f));
			fpath.SetPoint(3, new Vector2(-0.40651748f, 0.63532126f));
			fpath.SetPoint(4, new Vector2(0.40852827f, 0.63532126f));
			this.bookmarkGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.bookmarkGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.6f,
			color = fillColor
		};
	}

	// Token: 0x0600180D RID: 6157 RVA: 0x0009771D File Offset: 0x0009591D
	public FInstancedGeoSprite GetGlobe(float size, Color32 fillColor)
	{
		return new FInstancedGeoSprite(this.globeGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x0600180E RID: 6158 RVA: 0x0009774C File Offset: 0x0009594C
	public FInstancedGeoSprite GetStatistics(float size, Color32 fillColor)
	{
		if (this.statisticsGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.355573f, -0.289232f));
			fpath.AddPoint(new Vector2(0.355568f, -0.365282f));
			fpath.AddPoint(new Vector2(-0.354959f, -0.365282f));
			fpath.AddPoint(new Vector2(-0.354959f, 0.347446f));
			fpath.AddPoint(new Vector2(-0.278909f, 0.346359f));
			fpath.AddPoint(new Vector2(-0.278909f, -0.289232f));
			this.statisticsGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.005012f, 0.016226f));
			fpath.AddPoint(new Vector2(-0.137676f, -0.210061f));
			fpath.AddPoint(new Vector2(-0.155262f, -0.216993f));
			fpath.AddPoint(new Vector2(-0.199803f, -0.184805f));
			fpath.AddPoint(new Vector2(-0.201566f, -0.165598f));
			fpath.AddPoint(new Vector2(-0.010759f, 0.185098f));
			fpath.AddPoint(new Vector2(0.096199f, 0.022209f));
			fpath.AddPoint(new Vector2(0.25543f, 0.288947f));
			fpath.AddPoint(new Vector2(0.273095f, 0.293451f));
			fpath.AddPoint(new Vector2(0.315221f, 0.264225f));
			fpath.AddPoint(new Vector2(0.317763f, 0.244738f));
			fpath.AddPoint(new Vector2(0.091491f, -0.125044f));
			this.statisticsGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
		}
		return new FInstancedGeoSprite(this.statisticsGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x0600180F RID: 6159 RVA: 0x0009794C File Offset: 0x00095B4C
	public FInstancedGeoSprite GetMovie(float size, Color32 fillColor)
	{
		if (this.movieGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.134437f, -0.09857f));
			fpath.AddPoint(new Vector2(0.134004f, -0.210376f));
			fpath.AddPoint(new Vector2(0.108449f, -0.236374f));
			fpath.AddPoint(new Vector2(-0.324518f, -0.239092f));
			fpath.AddPoint(new Vector2(-0.349864f, -0.216923f));
			fpath.AddPoint(new Vector2(-0.349784f, 0.205217f));
			fpath.AddPoint(new Vector2(-0.329873f, 0.225796f));
			fpath.AddPoint(new Vector2(0.113307f, 0.22584f));
			fpath.AddPoint(new Vector2(0.133059f, 0.204575f));
			fpath.AddPoint(new Vector2(0.133206f, 0.095745f));
			fpath.AddPoint(new Vector2(0.330493f, 0.189727f));
			fpath.AddPoint(new Vector2(0.352081f, 0.188798f));
			fpath.AddPoint(new Vector2(0.350744f, -0.185955f));
			fpath.AddPoint(new Vector2(0.328178f, -0.185185f));
			this.movieGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.movieGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001810 RID: 6160 RVA: 0x00097AD2 File Offset: 0x00095CD2
	public FInstancedGeoSprite GetPlayGamesController(float size, Color32 fillColor, int layer = 1)
	{
		if (this.controllerGeo == null)
		{
			return null;
		}
		return new FInstancedGeoSprite(this.controllerGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.7f,
			color = fillColor
		};
	}

	// Token: 0x06001811 RID: 6161 RVA: 0x00097B10 File Offset: 0x00095D10
	public FInstancedGeoSprite GetAchievement(float size, Color32 fillColor, int layer = 1)
	{
		if (this.achievementGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.054034f, 0.346973f));
			fpath.AddPoint(new Vector2(0.240956f, 0.346973f));
			fpath.AddPoint(new Vector2(0.11556f, 0.129771f));
			fpath.AddPoint(new Vector2(0.087325f, 0.14057f));
			fpath.AddPoint(new Vector2(0.0573f, 0.148911f));
			fpath.AddPoint(new Vector2(0.02776f, 0.15421f));
			fpath.AddPoint(new Vector2(-0.003672f, 0.155468f));
			fpath.AddPoint(new Vector2(-0.032344f, 0.153556f));
			fpath.AddPoint(new Vector2(-0.059829f, 0.14976f));
			this.achievementGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.231595f, -0.134652f));
			fpath.AddPoint(new Vector2(0.227099f, -0.180093f));
			fpath.AddPoint(new Vector2(0.213947f, -0.223373f));
			fpath.AddPoint(new Vector2(0.192643f, -0.263277f));
			fpath.AddPoint(new Vector2(0.163691f, -0.298587f));
			fpath.AddPoint(new Vector2(0.12838f, -0.32754f));
			fpath.AddPoint(new Vector2(0.088477f, -0.348844f));
			fpath.AddPoint(new Vector2(0.045197f, -0.361995f));
			fpath.AddPoint(new Vector2(-0.000244f, -0.366491f));
			fpath.AddPoint(new Vector2(-0.045685f, -0.361995f));
			fpath.AddPoint(new Vector2(-0.088965f, -0.348844f));
			fpath.AddPoint(new Vector2(-0.128869f, -0.32754f));
			fpath.AddPoint(new Vector2(-0.164179f, -0.298587f));
			fpath.AddPoint(new Vector2(-0.193132f, -0.263277f));
			fpath.AddPoint(new Vector2(-0.214436f, -0.223373f));
			fpath.AddPoint(new Vector2(-0.227588f, -0.180093f));
			fpath.AddPoint(new Vector2(-0.232083f, -0.134652f));
			fpath.AddPoint(new Vector2(-0.227588f, -0.089211f));
			fpath.AddPoint(new Vector2(-0.214436f, -0.045931f));
			fpath.AddPoint(new Vector2(-0.193132f, -0.006028f));
			fpath.AddPoint(new Vector2(-0.164179f, 0.029283f));
			fpath.AddPoint(new Vector2(-0.128869f, 0.058235f));
			fpath.AddPoint(new Vector2(-0.088965f, 0.079539f));
			fpath.AddPoint(new Vector2(-0.045685f, 0.092691f));
			fpath.AddPoint(new Vector2(-0.000244f, 0.097187f));
			fpath.AddPoint(new Vector2(0.045197f, 0.092691f));
			fpath.AddPoint(new Vector2(0.088477f, 0.079539f));
			fpath.AddPoint(new Vector2(0.12838f, 0.058235f));
			fpath.AddPoint(new Vector2(0.163691f, 0.029283f));
			fpath.AddPoint(new Vector2(0.192643f, -0.006028f));
			fpath.AddPoint(new Vector2(0.213947f, -0.045931f));
			fpath.AddPoint(new Vector2(0.227099f, -0.089211f));
			this.achievementGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.250953f, 0.346973f));
			fpath.AddPoint(new Vector2(-0.09795f, 0.346973f));
			fpath.AddPoint(new Vector2(-0.054641f, 0.26443f));
			fpath.AddPoint(new Vector2(-0.134808f, 0.125591f));
			this.achievementGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
		}
		return new FInstancedGeoSprite(this.achievementGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001812 RID: 6162 RVA: 0x00097F68 File Offset: 0x00096168
	public FInstancedGeoSprite GetShare(float size, Color32 fillColor)
	{
		if (this.shareGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.182218f, 0.120865f));
			fpath.AddPoint(new Vector2(-0.285429f, 0.120865f));
			fpath.AddPoint(new Vector2(-0.285429f, -0.286547f));
			fpath.AddPoint(new Vector2(0.284948f, -0.286547f));
			fpath.AddPoint(new Vector2(0.284948f, 0.120865f));
			fpath.AddPoint(new Vector2(0.181737f, 0.120865f));
			fpath.AddPoint(new Vector2(0.180767f, 0.191483f));
			fpath.AddPoint(new Vector2(0.355566f, 0.191483f));
			fpath.AddPoint(new Vector2(0.355566f, -0.357165f));
			fpath.AddPoint(new Vector2(-0.356048f, -0.357165f));
			fpath.AddPoint(new Vector2(-0.356048f, 0.191483f));
			fpath.AddPoint(new Vector2(-0.182218f, 0.191483f));
			this.shareGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.04428f, 0.264042f));
			fpath.AddPoint(new Vector2(-0.120912f, 0.187409f));
			fpath.AddPoint(new Vector2(-0.178144f, 0.244641f));
			fpath.AddPoint(new Vector2(0.003252f, 0.426037f));
			fpath.AddPoint(new Vector2(0.183677f, 0.245611f));
			fpath.AddPoint(new Vector2(0.126445f, 0.188379f));
			fpath.AddPoint(new Vector2(0.049813f, 0.265012f));
			fpath.AddPoint(new Vector2(0.049813f, -0.107286f));
			fpath.AddPoint(new Vector2(-0.044279f, -0.107286f));
			this.shareGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
		}
		return new FInstancedGeoSprite(this.shareGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.7f,
			color = fillColor
		};
	}

	// Token: 0x06001813 RID: 6163 RVA: 0x000981AC File Offset: 0x000963AC
	public FInstancedGeoSprite GetAudioOn(float size, Color32 fillColor)
	{
		if (this.audioOnGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.217491f, -0.295738f));
			fpath.AddPoint(new Vector2(0.212206f, -0.315579f));
			fpath.AddPoint(new Vector2(0.201076f, -0.326138f));
			fpath.AddPoint(new Vector2(0.182146f, -0.32759f));
			fpath.AddPoint(new Vector2(0.166463f, -0.319175f));
			fpath.AddPoint(new Vector2(-0.05017f, -0.177458f));
			fpath.AddPoint(new Vector2(-0.068108f, -0.170633f));
			fpath.AddPoint(new Vector2(-0.089352f, -0.167763f));
			fpath.AddPoint(new Vector2(-0.244175f, -0.169356f));
			fpath.AddPoint(new Vector2(-0.261507f, -0.167418f));
			fpath.AddPoint(new Vector2(-0.274978f, -0.160645f));
			fpath.AddPoint(new Vector2(-0.283099f, -0.147753f));
			fpath.AddPoint(new Vector2(-0.2851f, -0.129532f));
			fpath.AddPoint(new Vector2(-0.286997f, 0.118759f));
			fpath.AddPoint(new Vector2(-0.285093f, 0.133711f));
			fpath.AddPoint(new Vector2(-0.279601f, 0.144917f));
			fpath.AddPoint(new Vector2(-0.267699f, 0.152472f));
			fpath.AddPoint(new Vector2(-0.253003f, 0.156852f));
			fpath.AddPoint(new Vector2(-0.088002f, 0.154926f));
			fpath.AddPoint(new Vector2(-0.069817f, 0.15678f));
			fpath.AddPoint(new Vector2(-0.053847f, 0.163932f));
			fpath.AddPoint(new Vector2(0.166487f, 0.307998f));
			fpath.AddPoint(new Vector2(0.186276f, 0.313535f));
			fpath.AddPoint(new Vector2(0.203166f, 0.310188f));
			fpath.AddPoint(new Vector2(0.213136f, 0.293984f));
			fpath.AddPoint(new Vector2(0.217491f, 0.276076f));
			this.audioOnGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.audioOnGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001814 RID: 6164 RVA: 0x0009842E File Offset: 0x0009662E
	public FInstancedGeoSprite GetAudioOff(float size, Color32 fillColor)
	{
		return new FInstancedGeoSprite(this.audioOffGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001815 RID: 6165 RVA: 0x0009845C File Offset: 0x0009665C
	public FInstancedGeoSprite GetNightMode(float size, Color32 fillColor)
	{
		if (this.nightModeGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.078775f, 0.344408f));
			fpath.AddPoint(new Vector2(0.004609f, 0.348514f));
			fpath.AddPoint(new Vector2(0.09358f, 0.333458f));
			fpath.AddPoint(new Vector2(0.152437f, 0.310188f));
			fpath.AddPoint(new Vector2(0.203081f, 0.277338f));
			fpath.AddPoint(new Vector2(0.250988f, 0.232169f));
			fpath.AddPoint(new Vector2(0.283839f, 0.192474f));
			fpath.AddPoint(new Vector2(0.312583f, 0.140461f));
			fpath.AddPoint(new Vector2(0.334483f, 0.08571f));
			fpath.AddPoint(new Vector2(0.339958f, 0.024115f));
			fpath.AddPoint(new Vector2(0.339958f, -0.030635f));
			fpath.AddPoint(new Vector2(0.329008f, -0.093599f));
			fpath.AddPoint(new Vector2(0.305739f, -0.152456f));
			fpath.AddPoint(new Vector2(0.274257f, -0.207207f));
			fpath.AddPoint(new Vector2(0.22635f, -0.257851f));
			fpath.AddPoint(new Vector2(0.175706f, -0.294808f));
			fpath.AddPoint(new Vector2(0.111374f, -0.322183f));
			fpath.AddPoint(new Vector2(0.051148f, -0.338609f));
			fpath.AddPoint(new Vector2(-0.017291f, -0.342715f));
			fpath.AddPoint(new Vector2(-0.077517f, -0.335871f));
			fpath.AddPoint(new Vector2(-0.037822f, -0.297546f));
			fpath.AddPoint(new Vector2(-0.002234f, -0.249639f));
			fpath.AddPoint(new Vector2(0.025141f, -0.198994f));
			fpath.AddPoint(new Vector2(0.045673f, -0.144243f));
			fpath.AddPoint(new Vector2(0.05936f, -0.089493f));
			fpath.AddPoint(new Vector2(0.068942f, -0.033373f));
			fpath.AddPoint(new Vector2(0.068942f, 0.035066f));
			fpath.AddPoint(new Vector2(0.057992f, 0.09666f));
			fpath.AddPoint(new Vector2(0.040198f, 0.155517f));
			fpath.AddPoint(new Vector2(0.018297f, 0.214374f));
			fpath.AddPoint(new Vector2(-0.010447f, 0.267757f));
			fpath.AddPoint(new Vector2(-0.041929f, 0.310188f));
			this.nightModeGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.nightModeGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001816 RID: 6166 RVA: 0x0009875C File Offset: 0x0009695C
	public FInstancedGeoSprite GetDayMode(float size, Color32 fillColor)
	{
		if (this.dayModeGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.133973f, -0.108788f));
			fpath.AddPoint(new Vector2(-0.152787f, -0.078734f));
			fpath.AddPoint(new Vector2(-0.164942f, -0.045425f));
			fpath.AddPoint(new Vector2(-0.169905f, -0.010317f));
			fpath.AddPoint(new Vector2(-0.167461f, 0.025056f));
			fpath.AddPoint(new Vector2(-0.157716f, 0.059148f));
			fpath.AddPoint(new Vector2(-0.141095f, 0.090468f));
			fpath.AddPoint(new Vector2(-0.118326f, 0.117649f));
			fpath.AddPoint(new Vector2(-0.090403f, 0.139502f));
			fpath.AddPoint(new Vector2(-0.058547f, 0.155071f));
			fpath.AddPoint(new Vector2(-0.02415f, 0.163677f));
			fpath.AddPoint(new Vector2(0.011285f, 0.164944f));
			fpath.AddPoint(new Vector2(0.046208f, 0.158816f));
			fpath.AddPoint(new Vector2(0.079095f, 0.14556f));
			fpath.AddPoint(new Vector2(0.108506f, 0.125757f));
			fpath.AddPoint(new Vector2(0.133158f, 0.100271f));
			fpath.AddPoint(new Vector2(0.151972f, 0.070217f));
			fpath.AddPoint(new Vector2(0.164127f, 0.036908f));
			fpath.AddPoint(new Vector2(0.16909f, 0.0018f));
			fpath.AddPoint(new Vector2(0.166646f, -0.033573f));
			fpath.AddPoint(new Vector2(0.156901f, -0.067665f));
			fpath.AddPoint(new Vector2(0.14028f, -0.098986f));
			fpath.AddPoint(new Vector2(0.117511f, -0.126166f));
			fpath.AddPoint(new Vector2(0.089588f, -0.148019f));
			fpath.AddPoint(new Vector2(0.057732f, -0.163588f));
			fpath.AddPoint(new Vector2(0.023335f, -0.172195f));
			fpath.AddPoint(new Vector2(-0.0121f, -0.173461f));
			fpath.AddPoint(new Vector2(-0.047023f, -0.167333f));
			fpath.AddPoint(new Vector2(-0.07991f, -0.154077f));
			fpath.AddPoint(new Vector2(-0.109322f, -0.134274f));
			this.dayModeGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.033606f, 0.379563f));
			fpath.AddPoint(new Vector2(-0.025393f, 0.387091f));
			fpath.AddPoint(new Vector2(-0.015812f, 0.39325f));
			fpath.AddPoint(new Vector2(-0.00144f, 0.396672f));
			fpath.AddPoint(new Vector2(0.011563f, 0.395304f));
			fpath.AddPoint(new Vector2(0.024567f, 0.38846f));
			fpath.AddPoint(new Vector2(0.032779f, 0.379563f));
			fpath.AddPoint(new Vector2(0.03757f, 0.368613f));
			fpath.AddPoint(new Vector2(0.03757f, 0.261164f));
			fpath.AddPoint(new Vector2(0.034833f, 0.251583f));
			fpath.AddPoint(new Vector2(0.02662f, 0.24337f));
			fpath.AddPoint(new Vector2(0.01567f, 0.237211f));
			fpath.AddPoint(new Vector2(0.001298f, 0.235157f));
			fpath.AddPoint(new Vector2(-0.013074f, 0.236526f));
			fpath.AddPoint(new Vector2(-0.025393f, 0.242001f));
			fpath.AddPoint(new Vector2(-0.03429f, 0.250214f));
			fpath.AddPoint(new Vector2(-0.037712f, 0.26048f));
			fpath.AddPoint(new Vector2(-0.037712f, 0.369297f));
			this.dayModeGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.033606f, -0.256589f));
			fpath.AddPoint(new Vector2(-0.025394f, -0.249061f));
			fpath.AddPoint(new Vector2(-0.015812f, -0.242902f));
			fpath.AddPoint(new Vector2(-0.00144f, -0.23948f));
			fpath.AddPoint(new Vector2(0.011563f, -0.240849f));
			fpath.AddPoint(new Vector2(0.024566f, -0.247692f));
			fpath.AddPoint(new Vector2(0.032779f, -0.256589f));
			fpath.AddPoint(new Vector2(0.03757f, -0.26754f));
			fpath.AddPoint(new Vector2(0.03757f, -0.374988f));
			fpath.AddPoint(new Vector2(0.034832f, -0.384569f));
			fpath.AddPoint(new Vector2(0.026619f, -0.392782f));
			fpath.AddPoint(new Vector2(0.015669f, -0.398942f));
			fpath.AddPoint(new Vector2(0.001297f, -0.400995f));
			fpath.AddPoint(new Vector2(-0.013075f, -0.399626f));
			fpath.AddPoint(new Vector2(-0.025394f, -0.394151f));
			fpath.AddPoint(new Vector2(-0.034291f, -0.385938f));
			fpath.AddPoint(new Vector2(-0.037713f, -0.375672f));
			fpath.AddPoint(new Vector2(-0.037713f, -0.266855f));
			this.dayModeGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.382329f, 0.034264f));
			fpath.AddPoint(new Vector2(0.389858f, 0.026052f));
			fpath.AddPoint(new Vector2(0.396017f, 0.01647f));
			fpath.AddPoint(new Vector2(0.399439f, 0.002098f));
			fpath.AddPoint(new Vector2(0.39807f, -0.010905f));
			fpath.AddPoint(new Vector2(0.391227f, -0.023908f));
			fpath.AddPoint(new Vector2(0.382329f, -0.032121f));
			fpath.AddPoint(new Vector2(0.371379f, -0.036912f));
			fpath.AddPoint(new Vector2(0.263931f, -0.036912f));
			fpath.AddPoint(new Vector2(0.254349f, -0.034174f));
			fpath.AddPoint(new Vector2(0.246137f, -0.025962f));
			fpath.AddPoint(new Vector2(0.239977f, -0.015011f));
			fpath.AddPoint(new Vector2(0.237924f, -0.000639f));
			fpath.AddPoint(new Vector2(0.239293f, 0.013733f));
			fpath.AddPoint(new Vector2(0.244768f, 0.026052f));
			fpath.AddPoint(new Vector2(0.252981f, 0.034949f));
			fpath.AddPoint(new Vector2(0.263246f, 0.038371f));
			fpath.AddPoint(new Vector2(0.372064f, 0.038371f));
			this.dayModeGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.253823f, 0.034265f));
			fpath.AddPoint(new Vector2(-0.246294f, 0.026052f));
			fpath.AddPoint(new Vector2(-0.240135f, 0.016471f));
			fpath.AddPoint(new Vector2(-0.236713f, 0.002099f));
			fpath.AddPoint(new Vector2(-0.238082f, -0.010905f));
			fpath.AddPoint(new Vector2(-0.244926f, -0.023908f));
			fpath.AddPoint(new Vector2(-0.253823f, -0.032121f));
			fpath.AddPoint(new Vector2(-0.264773f, -0.036911f));
			fpath.AddPoint(new Vector2(-0.372221f, -0.036911f));
			fpath.AddPoint(new Vector2(-0.381803f, -0.034174f));
			fpath.AddPoint(new Vector2(-0.390015f, -0.025961f));
			fpath.AddPoint(new Vector2(-0.396175f, -0.015011f));
			fpath.AddPoint(new Vector2(-0.398228f, -0.000639f));
			fpath.AddPoint(new Vector2(-0.396859f, 0.013733f));
			fpath.AddPoint(new Vector2(-0.391384f, 0.026052f));
			fpath.AddPoint(new Vector2(-0.383171f, 0.034949f));
			fpath.AddPoint(new Vector2(-0.372906f, 0.038371f));
			fpath.AddPoint(new Vector2(-0.264088f, 0.038371f));
			this.dayModeGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.243703f, 0.292103f));
			fpath.AddPoint(new Vector2(0.254834f, 0.291619f));
			fpath.AddPoint(new Vector2(0.265964f, 0.289199f));
			fpath.AddPoint(new Vector2(0.278546f, 0.281456f));
			fpath.AddPoint(new Vector2(0.286773f, 0.271294f));
			fpath.AddPoint(new Vector2(0.291129f, 0.25726f));
			fpath.AddPoint(new Vector2(0.290645f, 0.245161f));
			fpath.AddPoint(new Vector2(0.286289f, 0.234031f));
			fpath.AddPoint(new Vector2(0.210312f, 0.158053f));
			fpath.AddPoint(new Vector2(0.201601f, 0.153214f));
			fpath.AddPoint(new Vector2(0.189987f, 0.153214f));
			fpath.AddPoint(new Vector2(0.177888f, 0.156602f));
			fpath.AddPoint(new Vector2(0.166274f, 0.165312f));
			fpath.AddPoint(new Vector2(0.157079f, 0.176443f));
			fpath.AddPoint(new Vector2(0.15224f, 0.189025f));
			fpath.AddPoint(new Vector2(0.151756f, 0.201123f));
			fpath.AddPoint(new Vector2(0.156595f, 0.210802f));
			fpath.AddPoint(new Vector2(0.233541f, 0.287748f));
			this.dayModeGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.206124f, -0.157724f));
			fpath.AddPoint(new Vector2(-0.194994f, -0.158208f));
			fpath.AddPoint(new Vector2(-0.183864f, -0.160628f));
			fpath.AddPoint(new Vector2(-0.171281f, -0.168371f));
			fpath.AddPoint(new Vector2(-0.163054f, -0.178533f));
			fpath.AddPoint(new Vector2(-0.158699f, -0.192567f));
			fpath.AddPoint(new Vector2(-0.159183f, -0.204666f));
			fpath.AddPoint(new Vector2(-0.163538f, -0.215796f));
			fpath.AddPoint(new Vector2(-0.239516f, -0.291774f));
			fpath.AddPoint(new Vector2(-0.248227f, -0.296613f));
			fpath.AddPoint(new Vector2(-0.259841f, -0.296613f));
			fpath.AddPoint(new Vector2(-0.271939f, -0.293226f));
			fpath.AddPoint(new Vector2(-0.283554f, -0.284515f));
			fpath.AddPoint(new Vector2(-0.292749f, -0.273384f));
			fpath.AddPoint(new Vector2(-0.297588f, -0.260802f));
			fpath.AddPoint(new Vector2(-0.298072f, -0.248704f));
			fpath.AddPoint(new Vector2(-0.293233f, -0.239025f));
			fpath.AddPoint(new Vector2(-0.216287f, -0.16208f));
			this.dayModeGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.293651f, -0.246171f));
			fpath.AddPoint(new Vector2(0.293167f, -0.257301f));
			fpath.AddPoint(new Vector2(0.290748f, -0.268432f));
			fpath.AddPoint(new Vector2(0.283005f, -0.281014f));
			fpath.AddPoint(new Vector2(0.272842f, -0.289241f));
			fpath.AddPoint(new Vector2(0.258808f, -0.293596f));
			fpath.AddPoint(new Vector2(0.24671f, -0.293112f));
			fpath.AddPoint(new Vector2(0.235579f, -0.288757f));
			fpath.AddPoint(new Vector2(0.159602f, -0.212779f));
			fpath.AddPoint(new Vector2(0.154762f, -0.204069f));
			fpath.AddPoint(new Vector2(0.154762f, -0.192454f));
			fpath.AddPoint(new Vector2(0.15815f, -0.180356f));
			fpath.AddPoint(new Vector2(0.166861f, -0.168741f));
			fpath.AddPoint(new Vector2(0.177991f, -0.159547f));
			fpath.AddPoint(new Vector2(0.190573f, -0.154707f));
			fpath.AddPoint(new Vector2(0.202672f, -0.154223f));
			fpath.AddPoint(new Vector2(0.21235f, -0.159063f));
			fpath.AddPoint(new Vector2(0.289296f, -0.236008f));
			this.dayModeGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.156176f, 0.203657f));
			fpath.AddPoint(new Vector2(-0.15666f, 0.192526f));
			fpath.AddPoint(new Vector2(-0.15908f, 0.181396f));
			fpath.AddPoint(new Vector2(-0.166822f, 0.168814f));
			fpath.AddPoint(new Vector2(-0.176985f, 0.160587f));
			fpath.AddPoint(new Vector2(-0.191019f, 0.156231f));
			fpath.AddPoint(new Vector2(-0.203117f, 0.156715f));
			fpath.AddPoint(new Vector2(-0.214248f, 0.161071f));
			fpath.AddPoint(new Vector2(-0.290226f, 0.237048f));
			fpath.AddPoint(new Vector2(-0.295065f, 0.245759f));
			fpath.AddPoint(new Vector2(-0.295065f, 0.257374f));
			fpath.AddPoint(new Vector2(-0.291677f, 0.269472f));
			fpath.AddPoint(new Vector2(-0.282967f, 0.281086f));
			fpath.AddPoint(new Vector2(-0.271836f, 0.290281f));
			fpath.AddPoint(new Vector2(-0.259254f, 0.29512f));
			fpath.AddPoint(new Vector2(-0.247155f, 0.295604f));
			fpath.AddPoint(new Vector2(-0.237477f, 0.290765f));
			fpath.AddPoint(new Vector2(-0.160531f, 0.21382f));
			this.dayModeGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
		}
		return new FInstancedGeoSprite(this.dayModeGeo, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001817 RID: 6167 RVA: 0x0009971C File Offset: 0x0009791C
	public FInstancedGeoSprite GetUploadIcon(float size, Color32 fillColor, int partitionId = -1)
	{
		if (this.uploadGeo == null)
		{
			FPath fpath = new FPath(48, true);
			fpath.SetPoint(0, new Vector2(0.074667f, -0.428551f));
			fpath.SetPoint(1, new Vector2(0.074667f, -0.146079f));
			fpath.SetPoint(2, new Vector2(0.183311f, -0.254722f));
			fpath.SetPoint(3, new Vector2(0.28109f, -0.156943f));
			fpath.SetPoint(4, new Vector2(-0.001383f, 0.12553f));
			fpath.SetPoint(5, new Vector2(-0.283856f, -0.156943f));
			fpath.SetPoint(6, new Vector2(-0.186077f, -0.254722f));
			fpath.SetPoint(7, new Vector2(-0.077433f, -0.146079f));
			fpath.SetPoint(8, new Vector2(-0.077433f, -0.428551f));
			fpath.SetPoint(9, new Vector2(-0.479414f, -0.428551f));
			fpath.SetPoint(10, new Vector2(-0.506031f, -0.427671f));
			fpath.SetPoint(11, new Vector2(-0.528629f, -0.422695f));
			fpath.SetPoint(12, new Vector2(-0.547316f, -0.413863f));
			fpath.SetPoint(13, new Vector2(-0.562417f, -0.40139f));
			fpath.SetPoint(14, new Vector2(-0.573825f, -0.385528f));
			fpath.SetPoint(15, new Vector2(-0.581864f, -0.366505f));
			fpath.SetPoint(16, new Vector2(-0.586536f, -0.344559f));
			fpath.SetPoint(17, new Vector2(-0.588057f, -0.319908f));
			fpath.SetPoint(18, new Vector2(-0.588057f, 0.364545f));
			fpath.SetPoint(19, new Vector2(-0.586536f, 0.392162f));
			fpath.SetPoint(20, new Vector2(-0.581864f, 0.415249f));
			fpath.SetPoint(21, new Vector2(-0.574042f, 0.434055f));
			fpath.SetPoint(22, new Vector2(-0.562634f, 0.448842f));
			fpath.SetPoint(23, new Vector2(-0.54775f, 0.459891f));
			fpath.SetPoint(24, new Vector2(-0.529064f, 0.467452f));
			fpath.SetPoint(25, new Vector2(-0.506249f, 0.471798f));
			fpath.SetPoint(26, new Vector2(-0.479414f, 0.473189f));
			fpath.SetPoint(27, new Vector2(-0.066569f, 0.473189f));
			fpath.SetPoint(28, new Vector2(0.042074f, 0.342817f));
			fpath.SetPoint(29, new Vector2(0.476648f, 0.342817f));
			fpath.SetPoint(30, new Vector2(0.504243f, 0.341209f));
			fpath.SetPoint(31, new Vector2(0.527167f, 0.336461f));
			fpath.SetPoint(32, new Vector2(0.545854f, 0.328432f));
			fpath.SetPoint(33, new Vector2(0.56052f, 0.316992f));
			fpath.SetPoint(34, new Vector2(0.571493f, 0.301988f));
			fpath.SetPoint(35, new Vector2(0.579098f, 0.28328f));
			fpath.SetPoint(36, new Vector2(0.583553f, 0.260715f));
			fpath.SetPoint(37, new Vector2(0.585291f, 0.234173f));
			fpath.SetPoint(38, new Vector2(0.585291f, -0.319908f));
			fpath.SetPoint(39, new Vector2(0.584313f, -0.344852f));
			fpath.SetPoint(40, new Vector2(0.580293f, -0.366777f));
			fpath.SetPoint(41, new Vector2(0.573014f, -0.385561f));
			fpath.SetPoint(42, new Vector2(0.56215f, -0.401097f));
			fpath.SetPoint(43, new Vector2(0.547375f, -0.413276f));
			fpath.SetPoint(44, new Vector2(0.528471f, -0.421978f));
			fpath.SetPoint(45, new Vector2(0.504895f, -0.427117f));
			fpath.SetPoint(46, new Vector2(0.476648f, -0.428551f));
			fpath.SetPoint(47, new Vector2(0.074667f, -0.428551f));
			this.uploadGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.uploadGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.45f,
			color = fillColor
		};
	}

	// Token: 0x06001818 RID: 6168 RVA: 0x00099BD4 File Offset: 0x00097DD4
	public FInstancedGeoSprite GetClockShortIcon(float size, Color32 fillColor, int partitionId = -1)
	{
		if (this.clockShortGeo == null)
		{
			FPath fpath = new FPath(45, true);
			fpath.SetPoint(0, new Vector2(0.54402095f, 0.55069035f));
			fpath.SetPoint(1, new Vector2(-0.002042112f, -0.0018001132f));
			fpath.SetPoint(2, new Vector2(-0.0020555812f, 0.77221316f));
			fpath.SetPoint(3, new Vector2(0.0036486406f, 0.77224684f));
			fpath.SetPoint(4, new Vector2(0.01360106f, 0.77218086f));
			fpath.SetPoint(5, new Vector2(0.023515766f, 0.7719909f));
			fpath.SetPoint(6, new Vector2(0.03341296f, 0.7716838f));
			fpath.SetPoint(7, new Vector2(0.043264363f, 0.7712339f));
			fpath.SetPoint(8, new Vector2(0.05308882f, 0.7706763f));
			fpath.SetPoint(9, new Vector2(0.062882304f, 0.769988f));
			fpath.SetPoint(10, new Vector2(0.072647505f, 0.76919335f));
			fpath.SetPoint(11, new Vector2(0.082366906f, 0.7682559f));
			fpath.SetPoint(12, new Vector2(0.09205668f, 0.76721334f));
			fpath.SetPoint(13, new Vector2(0.10171007f, 0.7660456f));
			fpath.SetPoint(14, new Vector2(0.111335196f, 0.76477134f));
			fpath.SetPoint(15, new Vector2(0.120906435f, 0.76336247f));
			fpath.SetPoint(16, new Vector2(0.13044804f, 0.7618485f));
			fpath.SetPoint(17, new Vector2(0.13995329f, 0.7602093f));
			fpath.SetPoint(18, new Vector2(0.14941272f, 0.75845426f));
			fpath.SetPoint(19, new Vector2(0.15882772f, 0.756582f));
			fpath.SetPoint(20, new Vector2(0.16821308f, 0.75460476f));
			fpath.SetPoint(21, new Vector2(0.17755401f, 0.75251025f));
			fpath.SetPoint(22, new Vector2(0.19609171f, 0.74798054f));
			fpath.SetPoint(23, new Vector2(0.21445702f, 0.7430036f));
			fpath.SetPoint(24, new Vector2(0.23263915f, 0.7375903f));
			fpath.SetPoint(25, new Vector2(0.25063404f, 0.73174465f));
			fpath.SetPoint(26, new Vector2(0.26841882f, 0.72546256f));
			fpath.SetPoint(27, new Vector2(0.28601775f, 0.7187737f));
			fpath.SetPoint(28, new Vector2(0.30340922f, 0.7116727f));
			fpath.SetPoint(29, new Vector2(0.32057574f, 0.7041501f));
			fpath.SetPoint(30, new Vector2(0.3375241f, 0.6962261f));
			fpath.SetPoint(31, new Vector2(0.35424346f, 0.6879115f));
			fpath.SetPoint(32, new Vector2(0.37073788f, 0.67920226f));
			fpath.SetPoint(33, new Vector2(0.3869912f, 0.6701145f));
			fpath.SetPoint(34, new Vector2(0.40300345f, 0.6606483f));
			fpath.SetPoint(35, new Vector2(0.41876784f, 0.6508103f));
			fpath.SetPoint(36, new Vector2(0.4342615f, 0.64059657f));
			fpath.SetPoint(37, new Vector2(0.44950867f, 0.63003665f));
			fpath.SetPoint(38, new Vector2(0.46447167f, 0.61911434f));
			fpath.SetPoint(39, new Vector2(0.47916526f, 0.6078419f));
			fpath.SetPoint(40, new Vector2(0.493576f, 0.5962327f));
			fpath.SetPoint(41, new Vector2(0.50770116f, 0.5842895f));
			fpath.SetPoint(42, new Vector2(0.5215408f, 0.57201225f));
			fpath.SetPoint(43, new Vector2(0.53507334f, 0.5594225f));
			fpath.SetPoint(44, new Vector2(0.54402095f, 0.55069035f));
			this.clockShortGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.clockShortGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.45f,
			color = fillColor
		};
	}

	// Token: 0x06001819 RID: 6169 RVA: 0x0009A048 File Offset: 0x00098248
	public FInstancedGeoSprite GetClockLongIcon(float size, Color32 fillColor, int partitionId = -1)
	{
		if (this.clockLongGeo == null)
		{
			FPath fpath = new FPath(131, true);
			fpath.SetPoint(0, new Vector2(-0.010086812f, 0.009556367f));
			fpath.SetPoint(1, new Vector2(-0.010086812f, 0.7703066f));
			fpath.SetPoint(2, new Vector2(-0.0004347346f, 0.7704194f));
			fpath.SetPoint(3, new Vector2(0.01949618f, 0.7701687f));
			fpath.SetPoint(4, new Vector2(0.03917639f, 0.7694166f));
			fpath.SetPoint(5, new Vector2(0.058856603f, 0.7681631f));
			fpath.SetPoint(6, new Vector2(0.07828611f, 0.7664332f));
			fpath.SetPoint(7, new Vector2(0.09759027f, 0.76422703f));
			fpath.SetPoint(8, new Vector2(0.11676907f, 0.76153195f));
			fpath.SetPoint(9, new Vector2(0.13582252f, 0.7583856f));
			fpath.SetPoint(10, new Vector2(0.15475062f, 0.7547629f));
			fpath.SetPoint(11, new Vector2(0.17342801f, 0.75067645f));
			fpath.SetPoint(12, new Vector2(0.19198006f, 0.7461512f));
			fpath.SetPoint(13, new Vector2(0.21040677f, 0.7411747f));
			fpath.SetPoint(14, new Vector2(0.22858275f, 0.7357595f));
			fpath.SetPoint(15, new Vector2(0.24650803f, 0.72990555f));
			fpath.SetPoint(16, new Vector2(0.26430798f, 0.72363794f));
			fpath.SetPoint(17, new Vector2(0.28198257f, 0.71694416f));
			fpath.SetPoint(18, new Vector2(0.2992811f, 0.70983666f));
			fpath.SetPoint(19, new Vector2(0.31645426f, 0.7023281f));
			fpath.SetPoint(20, new Vector2(0.33350208f, 0.6944058f));
			fpath.SetPoint(21, new Vector2(0.3667203f, 0.67738295f));
			fpath.SetPoint(22, new Vector2(0.39893565f, 0.6588308f));
			fpath.SetPoint(23, new Vector2(0.4301482f, 0.63877445f));
			fpath.SetPoint(24, new Vector2(0.46035796f, 0.6172891f));
			fpath.SetPoint(25, new Vector2(0.48943955f, 0.5944123f));
			fpath.SetPoint(26, new Vector2(0.517393f, 0.5701817f));
			fpath.SetPoint(27, new Vector2(0.54421824f, 0.54467255f));
			fpath.SetPoint(28, new Vector2(0.56978995f, 0.5179098f));
			fpath.SetPoint(29, new Vector2(0.5939828f, 0.4899563f));
			fpath.SetPoint(30, new Vector2(0.61679685f, 0.4608495f));
			fpath.SetPoint(31, new Vector2(0.63835734f, 0.43063962f));
			fpath.SetPoint(32, new Vector2(0.6584136f, 0.3993893f));
			fpath.SetPoint(33, new Vector2(0.67696565f, 0.36712363f));
			fpath.SetPoint(34, new Vector2(0.6940135f, 0.33390528f));
			fpath.SetPoint(35, new Vector2(0.7019106f, 0.31695768f));
			fpath.SetPoint(36, new Vector2(0.7094317f, 0.29979694f));
			fpath.SetPoint(37, new Vector2(0.7164514f, 0.28239805f));
			fpath.SetPoint(38, new Vector2(0.7232204f, 0.26481113f));
			fpath.SetPoint(39, new Vector2(0.729488f, 0.24701113f));
			fpath.SetPoint(40, new Vector2(0.73525417f, 0.22902307f));
			fpath.SetPoint(41, new Vector2(0.7407696f, 0.21084699f));
			fpath.SetPoint(42, new Vector2(0.74565834f, 0.19248289f));
			fpath.SetPoint(43, new Vector2(0.75029635f, 0.17393076f));
			fpath.SetPoint(44, new Vector2(0.7543076f, 0.15521567f));
			fpath.SetPoint(45, new Vector2(0.7579428f, 0.13633762f));
			fpath.SetPoint(46, new Vector2(0.7610766f, 0.11729662f));
			fpath.SetPoint(47, new Vector2(0.76383436f, 0.09810519f));
			fpath.SetPoint(48, new Vector2(0.76596534f, 0.07876334f));
			fpath.SetPoint(49, new Vector2(0.7677202f, 0.059283603f));
			fpath.SetPoint(50, new Vector2(0.76897377f, 0.039665975f));
			fpath.SetPoint(51, new Vector2(0.76972586f, 0.019910462f));
			fpath.SetPoint(52, new Vector2(0.76997656f, 4.213218E-05f));
			fpath.SetPoint(53, new Vector2(0.76972586f, -0.019826198f));
			fpath.SetPoint(54, new Vector2(0.76897377f, -0.039581712f));
			fpath.SetPoint(55, new Vector2(0.7677202f, -0.059199337f));
			fpath.SetPoint(56, new Vector2(0.76596534f, -0.07867908f));
			fpath.SetPoint(57, new Vector2(0.76383436f, -0.098020926f));
			fpath.SetPoint(58, new Vector2(0.7610766f, -0.117212355f));
			fpath.SetPoint(59, new Vector2(0.7579428f, -0.13625336f));
			fpath.SetPoint(60, new Vector2(0.7543076f, -0.15513141f));
			fpath.SetPoint(61, new Vector2(0.75029635f, -0.1738465f));
			fpath.SetPoint(62, new Vector2(0.74565834f, -0.19239862f));
			fpath.SetPoint(63, new Vector2(0.7407696f, -0.21076274f));
			fpath.SetPoint(64, new Vector2(0.73525417f, -0.2289388f));
			fpath.SetPoint(65, new Vector2(0.729488f, -0.24692686f));
			fpath.SetPoint(66, new Vector2(0.7232204f, -0.26472688f));
			fpath.SetPoint(67, new Vector2(0.7164514f, -0.2823138f));
			fpath.SetPoint(68, new Vector2(0.7094317f, -0.2997127f));
			fpath.SetPoint(69, new Vector2(0.7019106f, -0.3168734f));
			fpath.SetPoint(70, new Vector2(0.6940135f, -0.33382103f));
			fpath.SetPoint(71, new Vector2(0.67696565f, -0.36703938f));
			fpath.SetPoint(72, new Vector2(0.6584136f, -0.39930505f));
			fpath.SetPoint(73, new Vector2(0.63835734f, -0.43055534f));
			fpath.SetPoint(74, new Vector2(0.61679685f, -0.46076524f));
			fpath.SetPoint(75, new Vector2(0.5939828f, -0.48987204f));
			fpath.SetPoint(76, new Vector2(0.56978995f, -0.5178256f));
			fpath.SetPoint(77, new Vector2(0.54421824f, -0.54458827f));
			fpath.SetPoint(78, new Vector2(0.517393f, -0.57009745f));
			fpath.SetPoint(79, new Vector2(0.48943955f, -0.59432805f));
			fpath.SetPoint(80, new Vector2(0.46035796f, -0.61720484f));
			fpath.SetPoint(81, new Vector2(0.4301482f, -0.63869023f));
			fpath.SetPoint(82, new Vector2(0.39893565f, -0.6587466f));
			fpath.SetPoint(83, new Vector2(0.3667203f, -0.6772987f));
			fpath.SetPoint(84, new Vector2(0.33350208f, -0.694309f));
			fpath.SetPoint(85, new Vector2(0.31645426f, -0.7022438f));
			fpath.SetPoint(86, new Vector2(0.2992811f, -0.7097524f));
			fpath.SetPoint(87, new Vector2(0.28198257f, -0.7168599f));
			fpath.SetPoint(88, new Vector2(0.26430798f, -0.72355366f));
			fpath.SetPoint(89, new Vector2(0.24650803f, -0.72983384f));
			fpath.SetPoint(90, new Vector2(0.22858275f, -0.7356752f));
			fpath.SetPoint(91, new Vector2(0.21040677f, -0.7410905f));
			fpath.SetPoint(92, new Vector2(0.19198006f, -0.7460669f));
			fpath.SetPoint(93, new Vector2(0.17342801f, -0.7505922f));
			fpath.SetPoint(94, new Vector2(0.15475062f, -0.75467867f));
			fpath.SetPoint(95, new Vector2(0.13582252f, -0.7583013f));
			fpath.SetPoint(96, new Vector2(0.11676907f, -0.76144767f));
			fpath.SetPoint(97, new Vector2(0.09759027f, -0.76414275f));
			fpath.SetPoint(98, new Vector2(0.07828611f, -0.76634896f));
			fpath.SetPoint(99, new Vector2(0.058856603f, -0.7680788f));
			fpath.SetPoint(100, new Vector2(0.03917639f, -0.76933235f));
			fpath.SetPoint(101, new Vector2(0.01949618f, -0.77008444f));
			fpath.SetPoint(102, new Vector2(-0.0004347346f, -0.77033514f));
			fpath.SetPoint(103, new Vector2(-0.020365648f, -0.77008444f));
			fpath.SetPoint(104, new Vector2(-0.04004586f, -0.76933235f));
			fpath.SetPoint(105, new Vector2(-0.05972607f, -0.7680788f));
			fpath.SetPoint(106, new Vector2(-0.07915558f, -0.76634896f));
			fpath.SetPoint(107, new Vector2(-0.098459736f, -0.76414275f));
			fpath.SetPoint(108, new Vector2(-0.117638536f, -0.76144767f));
			fpath.SetPoint(109, new Vector2(-0.13669199f, -0.7583013f));
			fpath.SetPoint(110, new Vector2(-0.15562008f, -0.75467867f));
			fpath.SetPoint(111, new Vector2(-0.17429748f, -0.7505922f));
			fpath.SetPoint(112, new Vector2(-0.19284953f, -0.7460669f));
			fpath.SetPoint(113, new Vector2(-0.21127623f, -0.7410905f));
			fpath.SetPoint(114, new Vector2(-0.22945222f, -0.7356752f));
			fpath.SetPoint(115, new Vector2(-0.2473775f, -0.72983384f));
			fpath.SetPoint(116, new Vector2(-0.26517743f, -0.72355366f));
			fpath.SetPoint(117, new Vector2(-0.28272668f, -0.7168599f));
			fpath.SetPoint(118, new Vector2(-0.30015054f, -0.7097524f));
			fpath.SetPoint(119, new Vector2(-0.31732374f, -0.7022438f));
			fpath.SetPoint(120, new Vector2(-0.33424622f, -0.694309f));
			fpath.SetPoint(121, new Vector2(-0.3674644f, -0.6772987f));
			fpath.SetPoint(122, new Vector2(-0.39980513f, -0.6587466f));
			fpath.SetPoint(123, new Vector2(-0.4310177f, -0.63869023f));
			fpath.SetPoint(124, new Vector2(-0.46122745f, -0.61720484f));
			fpath.SetPoint(125, new Vector2(-0.49030903f, -0.59432805f));
			fpath.SetPoint(126, new Vector2(-0.51826245f, -0.57009745f));
			fpath.SetPoint(127, new Vector2(-0.5450877f, -0.54458827f));
			fpath.SetPoint(128, new Vector2(-0.5705341f, -0.5178256f));
			fpath.SetPoint(129, new Vector2(-0.594727f, -0.48987204f));
			fpath.SetPoint(130, new Vector2(-0.60325086f, -0.47902906f));
			this.clockLongGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.clockLongGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.45f,
			color = fillColor
		};
	}

	// Token: 0x0600181A RID: 6170 RVA: 0x0009AC80 File Offset: 0x00098E80
	public FInstancedGeoSprite GetFolderIcon(float size, Color32 fillColor, int partitionId = -1)
	{
		if (this.folderGeo == null)
		{
			FPath fpath = new FPath(39, true);
			fpath.SetPoint(0, new Vector2(0.074667f, -0.428551f));
			fpath.SetPoint(1, new Vector2(-0.479414f, -0.428551f));
			fpath.SetPoint(2, new Vector2(-0.506031f, -0.427671f));
			fpath.SetPoint(3, new Vector2(-0.528629f, -0.422695f));
			fpath.SetPoint(4, new Vector2(-0.547316f, -0.413863f));
			fpath.SetPoint(5, new Vector2(-0.562417f, -0.40139f));
			fpath.SetPoint(6, new Vector2(-0.573825f, -0.385528f));
			fpath.SetPoint(7, new Vector2(-0.581864f, -0.366505f));
			fpath.SetPoint(8, new Vector2(-0.586536f, -0.344559f));
			fpath.SetPoint(9, new Vector2(-0.588057f, -0.319908f));
			fpath.SetPoint(10, new Vector2(-0.588057f, 0.364545f));
			fpath.SetPoint(11, new Vector2(-0.586536f, 0.392162f));
			fpath.SetPoint(12, new Vector2(-0.581864f, 0.415249f));
			fpath.SetPoint(13, new Vector2(-0.574042f, 0.434055f));
			fpath.SetPoint(14, new Vector2(-0.562634f, 0.448842f));
			fpath.SetPoint(15, new Vector2(-0.54775f, 0.459891f));
			fpath.SetPoint(16, new Vector2(-0.529064f, 0.467452f));
			fpath.SetPoint(17, new Vector2(-0.506249f, 0.471798f));
			fpath.SetPoint(18, new Vector2(-0.479414f, 0.473189f));
			fpath.SetPoint(19, new Vector2(-0.066569f, 0.473189f));
			fpath.SetPoint(20, new Vector2(0.042074f, 0.342817f));
			fpath.SetPoint(21, new Vector2(0.476648f, 0.342817f));
			fpath.SetPoint(22, new Vector2(0.504243f, 0.341209f));
			fpath.SetPoint(23, new Vector2(0.527167f, 0.336461f));
			fpath.SetPoint(24, new Vector2(0.545854f, 0.328432f));
			fpath.SetPoint(25, new Vector2(0.56052f, 0.316992f));
			fpath.SetPoint(26, new Vector2(0.571493f, 0.301988f));
			fpath.SetPoint(27, new Vector2(0.579098f, 0.28328f));
			fpath.SetPoint(28, new Vector2(0.583553f, 0.260715f));
			fpath.SetPoint(29, new Vector2(0.585291f, 0.234173f));
			fpath.SetPoint(30, new Vector2(0.585291f, -0.319908f));
			fpath.SetPoint(31, new Vector2(0.584313f, -0.344852f));
			fpath.SetPoint(32, new Vector2(0.580293f, -0.366777f));
			fpath.SetPoint(33, new Vector2(0.573014f, -0.385561f));
			fpath.SetPoint(34, new Vector2(0.56215f, -0.401097f));
			fpath.SetPoint(35, new Vector2(0.547375f, -0.413276f));
			fpath.SetPoint(36, new Vector2(0.528471f, -0.421978f));
			fpath.SetPoint(37, new Vector2(0.504895f, -0.427117f));
			fpath.SetPoint(38, new Vector2(0.476648f, -0.428551f));
			this.folderGeo = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
		}
		return new FInstancedGeoSprite(this.folderGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.45f,
			color = fillColor
		};
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x0009B068 File Offset: 0x00099268
	public FInstancedGeoSprite GetPersonHeadIcon(float size, Color32 fillColor, int partitionId = -1)
	{
		if (this.personHeadGeo == null)
		{
			FPath fpath = new FPath(52, true);
			fpath.SetPoint(0, new Vector2(0.23093326f, 0.08516658f));
			fpath.SetPoint(1, new Vector2(0.26740727f, 0.055879194f));
			fpath.SetPoint(2, new Vector2(0.30020115f, 0.022581315f));
			fpath.SetPoint(3, new Vector2(0.3289538f, -0.014342917f));
			fpath.SetPoint(4, new Vector2(0.35329336f, -0.054540083f));
			fpath.SetPoint(5, new Vector2(0.37285414f, -0.0976414f));
			fpath.SetPoint(6, new Vector2(0.38728273f, -0.14327809f));
			fpath.SetPoint(7, new Vector2(0.3962103f, -0.19108137f));
			fpath.SetPoint(8, new Vector2(0.39926812f, -0.24069783f));
			fpath.SetPoint(9, new Vector2(0.39737812f, -0.27980402f));
			fpath.SetPoint(10, new Vector2(0.39181566f, -0.31784996f));
			fpath.SetPoint(11, new Vector2(0.35041994f, -0.34915027f));
			fpath.SetPoint(12, new Vector2(0.30642742f, -0.37694716f));
			fpath.SetPoint(13, new Vector2(0.2600347f, -0.40104088f));
			fpath.SetPoint(14, new Vector2(0.21145393f, -0.42123166f));
			fpath.SetPoint(15, new Vector2(0.16089092f, -0.437289f));
			fpath.SetPoint(16, new Vector2(0.10855625f, -0.44901317f));
			fpath.SetPoint(17, new Vector2(0.054657318f, -0.4562044f));
			fpath.SetPoint(18, new Vector2(-0.00059841794f, -0.4586476f));
			fpath.SetPoint(19, new Vector2(-0.05576964f, -0.4562198f));
			fpath.SetPoint(20, new Vector2(-0.1095902f, -0.44904393f));
			fpath.SetPoint(21, new Vector2(-0.16185112f, -0.43735048f));
			fpath.SetPoint(22, new Vector2(-0.21234804f, -0.4213392f));
			fpath.SetPoint(23, new Vector2(-0.26087353f, -0.4012099f));
			fpath.SetPoint(24, new Vector2(-0.30722013f, -0.37717766f));
			fpath.SetPoint(25, new Vector2(-0.35118347f, -0.3494576f));
			fpath.SetPoint(26, new Vector2(-0.39255458f, -0.31823412f));
			fpath.SetPoint(27, new Vector2(-0.39816928f, -0.28001913f));
			fpath.SetPoint(28, new Vector2(-0.40008387f, -0.24069783f));
			fpath.SetPoint(29, new Vector2(-0.39702913f, -0.19109674f));
			fpath.SetPoint(30, new Vector2(-0.3881077f, -0.14329346f));
			fpath.SetPoint(31, new Vector2(-0.37368375f, -0.097656764f));
			fpath.SetPoint(32, new Vector2(-0.35412297f, -0.054570813f));
			fpath.SetPoint(33, new Vector2(-0.32978955f, -0.014373649f));
			fpath.SetPoint(34, new Vector2(-0.30104917f, 0.022550583f));
			fpath.SetPoint(35, new Vector2(-0.26826298f, 0.055833098f));
			fpath.SetPoint(36, new Vector2(-0.23179974f, 0.08513585f));
			fpath.SetPoint(37, new Vector2(-0.20938551f, 0.062271405f));
			fpath.SetPoint(38, new Vector2(-0.18472019f, 0.04183477f));
			fpath.SetPoint(39, new Vector2(-0.15800197f, 0.023994977f));
			fpath.SetPoint(40, new Vector2(-0.1294245f, 0.008967136f));
			fpath.SetPoint(41, new Vector2(-0.09918442f, -0.0030797205f));
			fpath.SetPoint(42, new Vector2(-0.06747845f, -0.011915106f));
			fpath.SetPoint(43, new Vector2(-0.034500178f, -0.017369997f));
			fpath.SetPoint(44, new Vector2(-0.00044936885f, -0.01922927f));
			fpath.SetPoint(45, new Vector2(0.033609126f, -0.017369997f));
			fpath.SetPoint(46, new Vector2(0.06659201f, -0.011915106f));
			fpath.SetPoint(47, new Vector2(0.09830412f, -0.0030643546f));
			fpath.SetPoint(48, new Vector2(0.12854727f, 0.008967136f));
			fpath.SetPoint(49, new Vector2(0.15712936f, 0.024010342f));
			fpath.SetPoint(50, new Vector2(0.18385065f, 0.04185014f));
			fpath.SetPoint(51, new Vector2(0.2085175f, 0.06230214f));
			this.personHeadGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(32, true);
			fpath.SetPoint(0, new Vector2(0.21803561f, 0.24592541f));
			fpath.SetPoint(1, new Vector2(0.20539716f, 0.20432995f));
			fpath.SetPoint(2, new Vector2(0.18492211f, 0.1659767f));
			fpath.SetPoint(3, new Vector2(0.15709756f, 0.13204882f));
			fpath.SetPoint(4, new Vector2(0.123163536f, 0.10422119f));
			fpath.SetPoint(5, new Vector2(0.084814884f, 0.083753824f));
			fpath.SetPoint(6, new Vector2(0.04322096f, 0.0711077f));
			fpath.SetPoint(7, new Vector2(-0.00044889713f, 0.06678988f));
			fpath.SetPoint(8, new Vector2(-0.044118755f, 0.0711077f));
			fpath.SetPoint(9, new Vector2(-0.08571268f, 0.083753824f));
			fpath.SetPoint(10, new Vector2(-0.12406132f, 0.10422119f));
			fpath.SetPoint(11, new Vector2(-0.15799536f, 0.13204882f));
			fpath.SetPoint(12, new Vector2(-0.18581991f, 0.1659767f));
			fpath.SetPoint(13, new Vector2(-0.20629495f, 0.20432995f));
			fpath.SetPoint(14, new Vector2(-0.2189334f, 0.24592541f));
			fpath.SetPoint(15, new Vector2(-0.2232543f, 0.28959528f));
			fpath.SetPoint(16, new Vector2(-0.2189334f, 0.33326513f));
			fpath.SetPoint(17, new Vector2(-0.20629495f, 0.37486058f));
			fpath.SetPoint(18, new Vector2(-0.18581991f, 0.41321385f));
			fpath.SetPoint(19, new Vector2(-0.15799536f, 0.44714174f));
			fpath.SetPoint(20, new Vector2(-0.12406132f, 0.47496936f));
			fpath.SetPoint(21, new Vector2(-0.08571268f, 0.49543673f));
			fpath.SetPoint(22, new Vector2(-0.044118755f, 0.50808287f));
			fpath.SetPoint(23, new Vector2(-0.00044889713f, 0.5124007f));
			fpath.SetPoint(24, new Vector2(0.04322096f, 0.50808287f));
			fpath.SetPoint(25, new Vector2(0.084814884f, 0.49543673f));
			fpath.SetPoint(26, new Vector2(0.123163536f, 0.47496936f));
			fpath.SetPoint(27, new Vector2(0.15709756f, 0.44714174f));
			fpath.SetPoint(28, new Vector2(0.18492211f, 0.41321385f));
			fpath.SetPoint(29, new Vector2(0.20539716f, 0.37486058f));
			fpath.SetPoint(30, new Vector2(0.21803561f, 0.33326513f));
			fpath.SetPoint(31, new Vector2(0.2223565f, 0.28959528f));
			this.personHeadGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
		}
		return new FInstancedGeoSprite(this.personHeadGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.45f,
			color = fillColor
		};
	}

	// Token: 0x0600181C RID: 6172 RVA: 0x0009B878 File Offset: 0x00099A78
	public FInstancedGeoSprite GetTextIcon(float size, Color32 fillColor, int partitionId = -1)
	{
		if (this.textGeo == null)
		{
			FPath fpath = new FPath(8, true);
			fpath.SetPoint(0, new Vector2(0.32944673f, 0.26535454f));
			fpath.SetPoint(1, new Vector2(0.08577514f, 0.26535454f));
			fpath.SetPoint(2, new Vector2(0.08577514f, -0.40487435f));
			fpath.SetPoint(3, new Vector2(-0.085511655f, -0.40487435f));
			fpath.SetPoint(4, new Vector2(-0.085511655f, 0.26535454f));
			fpath.SetPoint(5, new Vector2(-0.33027714f, 0.26535454f));
			fpath.SetPoint(6, new Vector2(-0.33027714f, 0.4095772f));
			fpath.SetPoint(7, new Vector2(0.32944673f, 0.4095772f));
			this.textGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.textGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.45f,
			color = fillColor
		};
	}

	// Token: 0x0600181D RID: 6173 RVA: 0x0009B996 File Offset: 0x00099B96
	public FInstancedGeoSprite GetPhotoFrameIcon(float size, Color32 fillColor, int partitionId = -1)
	{
		return new FInstancedGeoSprite(this.photoFrameGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x0600181E RID: 6174 RVA: 0x0009B9CC File Offset: 0x00099BCC
	public FInstancedGeoSprite GetDownloadGifIcon(float size, Color32 fillColor, int partitionId = -1)
	{
		if (this.downloadGifGeo == null)
		{
			FPath fpath = new FPath(16, true);
			fpath.SetPoint(0, new Vector2(-0.47998682f, 0.018291764f));
			fpath.SetPoint(1, new Vector2(-0.3667081f, 0.018291764f));
			fpath.SetPoint(2, new Vector2(-0.3667081f, -0.3215444f));
			fpath.SetPoint(3, new Vector2(0.3696036f, -0.3215444f));
			fpath.SetPoint(4, new Vector2(0.3696036f, 0.018291764f));
			fpath.SetPoint(5, new Vector2(0.48288232f, 0.018291764f));
			fpath.SetPoint(6, new Vector2(0.48288232f, -0.37818378f));
			fpath.SetPoint(7, new Vector2(0.47835118f, -0.40023535f));
			fpath.SetPoint(8, new Vector2(0.46626812f, -0.4182278f));
			fpath.SetPoint(9, new Vector2(0.4483323f, -0.4303675f));
			fpath.SetPoint(10, new Vector2(0.42624298f, -0.43482313f));
			fpath.SetPoint(11, new Vector2(-0.42334747f, -0.43482313f));
			fpath.SetPoint(12, new Vector2(-0.4454368f, -0.4303675f));
			fpath.SetPoint(13, new Vector2(-0.46337262f, -0.4182278f));
			fpath.SetPoint(14, new Vector2(-0.47545567f, -0.40023535f));
			fpath.SetPoint(15, new Vector2(-0.47998682f, -0.37818378f));
			this.downloadGifGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(9, true);
			fpath.SetPoint(0, new Vector2(0.21590866f, 0.22241929f));
			fpath.SetPoint(1, new Vector2(0.30045885f, 0.13786861f));
			fpath.SetPoint(2, new Vector2(0.0015253914f, -0.16106497f));
			fpath.SetPoint(3, new Vector2(-0.29740807f, 0.13786861f));
			fpath.SetPoint(4, new Vector2(-0.21285787f, 0.22241929f));
			fpath.SetPoint(5, new Vector2(-0.0582613f, 0.067824f));
			fpath.SetPoint(6, new Vector2(-0.0582613f, 0.56580883f));
			fpath.SetPoint(7, new Vector2(0.061312083f, 0.56580883f));
			fpath.SetPoint(8, new Vector2(0.061312083f, 0.067824f));
			this.downloadGifGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
		}
		return new FInstancedGeoSprite(this.downloadGifGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			color = fillColor
		};
	}

	// Token: 0x0600181F RID: 6175 RVA: 0x0009BC80 File Offset: 0x00099E80
	public FInstancedGeoSprite GetDownloadIcon(float size, Color32 fillColor, int partitionId = -1)
	{
		if (this.downloadGeo == null)
		{
			FPath fpath = new FPath(45, true);
			fpath.SetPoint(0, new Vector2(-0.077433f, 0.473189f));
			fpath.SetPoint(1, new Vector2(-0.077433f, -0.02394f));
			fpath.SetPoint(2, new Vector2(-0.186077f, 0.084704f));
			fpath.SetPoint(3, new Vector2(-0.283856f, -0.013075f));
			fpath.SetPoint(4, new Vector2(-0.001383f, -0.295548f));
			fpath.SetPoint(5, new Vector2(0.28109f, -0.013075f));
			fpath.SetPoint(6, new Vector2(0.183311f, 0.084704f));
			fpath.SetPoint(7, new Vector2(0.074667f, -0.02394f));
			fpath.SetPoint(8, new Vector2(0.074667f, 0.342817f));
			fpath.SetPoint(9, new Vector2(0.476648f, 0.342817f));
			fpath.SetPoint(10, new Vector2(0.504233f, 0.341204f));
			fpath.SetPoint(11, new Vector2(0.527171f, 0.336451f));
			fpath.SetPoint(12, new Vector2(0.545844f, 0.32843f));
			fpath.SetPoint(13, new Vector2(0.560528f, 0.316993f));
			fpath.SetPoint(14, new Vector2(0.571499f, 0.30199f));
			fpath.SetPoint(15, new Vector2(0.579095f, 0.283275f));
			fpath.SetPoint(16, new Vector2(0.583551f, 0.260719f));
			fpath.SetPoint(17, new Vector2(0.585291f, 0.234173f));
			fpath.SetPoint(18, new Vector2(0.585291f, -0.319908f));
			fpath.SetPoint(19, new Vector2(0.584315f, -0.344862f));
			fpath.SetPoint(20, new Vector2(0.580284f, -0.366782f));
			fpath.SetPoint(21, new Vector2(0.573005f, -0.385561f));
			fpath.SetPoint(22, new Vector2(0.56214f, -0.401093f));
			fpath.SetPoint(23, new Vector2(0.547372f, -0.413273f));
			fpath.SetPoint(24, new Vector2(0.528465f, -0.421973f));
			fpath.SetPoint(25, new Vector2(0.504891f, -0.427108f));
			fpath.SetPoint(26, new Vector2(0.476648f, -0.428551f));
			fpath.SetPoint(27, new Vector2(-0.479414f, -0.428551f));
			fpath.SetPoint(28, new Vector2(-0.506023f, -0.427681f));
			fpath.SetPoint(29, new Vector2(-0.528622f, -0.422695f));
			fpath.SetPoint(30, new Vector2(-0.547316f, -0.413867f));
			fpath.SetPoint(31, new Vector2(-0.562424f, -0.40139f));
			fpath.SetPoint(32, new Vector2(-0.573819f, -0.385518f));
			fpath.SetPoint(33, new Vector2(-0.581861f, -0.366506f));
			fpath.SetPoint(34, new Vector2(-0.58653f, -0.344565f));
			fpath.SetPoint(35, new Vector2(-0.588057f, -0.319908f));
			fpath.SetPoint(36, new Vector2(-0.588057f, 0.364545f));
			fpath.SetPoint(37, new Vector2(-0.58653f, 0.392173f));
			fpath.SetPoint(38, new Vector2(-0.581861f, 0.41526f));
			fpath.SetPoint(39, new Vector2(-0.574052f, 0.43406f));
			fpath.SetPoint(40, new Vector2(-0.562637f, 0.44885f));
			fpath.SetPoint(41, new Vector2(-0.547741f, 0.459884f));
			fpath.SetPoint(42, new Vector2(-0.529067f, 0.467459f));
			fpath.SetPoint(43, new Vector2(-0.506256f, 0.471788f));
			fpath.SetPoint(44, new Vector2(-0.479414f, 0.473189f));
			this.downloadGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.downloadGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.45f,
			color = fillColor
		};
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x0009C0F4 File Offset: 0x0009A2F4
	public FInstancedGeoSprite GetSteam(float size, Color32 fillColor, int partitionId = -1)
	{
		if (this.steamGeo == null)
		{
			FPath fpath = new FPath(26, true);
			fpath.SetPoint(0, new Vector2(-0.461032f, -0.155378f));
			fpath.SetPoint(1, new Vector2(-0.414158f, -0.130658f));
			fpath.SetPoint(2, new Vector2(-0.394933f, -0.125056f));
			fpath.SetPoint(3, new Vector2(-0.366945f, -0.182561f));
			fpath.SetPoint(4, new Vector2(-0.384048f, -0.187292f));
			fpath.SetPoint(5, new Vector2(-0.256158f, -0.240256f));
			fpath.SetPoint(6, new Vector2(-0.204256f, -0.27531f));
			fpath.SetPoint(7, new Vector2(-0.170984f, -0.325791f));
			fpath.SetPoint(8, new Vector2(-0.15908f, -0.385078f));
			fpath.SetPoint(9, new Vector2(-0.17126f, -0.44653f));
			fpath.SetPoint(10, new Vector2(-0.206272f, -0.498411f));
			fpath.SetPoint(11, new Vector2(-0.25671f, -0.531704f));
			fpath.SetPoint(12, new Vector2(-0.315955f, -0.543651f));
			fpath.SetPoint(13, new Vector2(-0.377385f, -0.531514f));
			fpath.SetPoint(14, new Vector2(-0.492628f, -0.483685f));
			fpath.SetPoint(15, new Vector2(-0.500924f, -0.480269f));
			fpath.SetPoint(16, new Vector2(-0.49876f, -0.484258f));
			fpath.SetPoint(17, new Vector2(-0.4932f, -0.493637f));
			fpath.SetPoint(18, new Vector2(-0.564179f, -0.490687f));
			fpath.SetPoint(19, new Vector2(-0.578969f, -0.4481f));
			fpath.SetPoint(20, new Vector2(-0.579139f, -0.448035f));
			fpath.SetPoint(21, new Vector2(-0.959284f, -0.29116f));
			fpath.SetPoint(22, new Vector2(-0.975878f, -0.232043f));
			fpath.SetPoint(23, new Vector2(-0.987315f, -0.171058f));
			fpath.SetPoint(24, new Vector2(-0.998434f, -0.055497f));
			fpath.SetPoint(25, new Vector2(-0.998688f, 0.065835f));
			this.steamGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(74, true);
			fpath.SetPoint(0, new Vector2(0.176344f, 0.452173f));
			fpath.SetPoint(1, new Vector2(0.148965f, 0.429578f));
			fpath.SetPoint(2, new Vector2(0.118027f, 0.392041f));
			fpath.SetPoint(3, new Vector2(0.094643f, 0.348986f));
			fpath.SetPoint(4, new Vector2(0.079853f, 0.301455f));
			fpath.SetPoint(5, new Vector2(0.074697f, 0.250443f));
			fpath.SetPoint(6, new Vector2(0.079853f, 0.199411f));
			fpath.SetPoint(7, new Vector2(0.094643f, 0.151858f));
			fpath.SetPoint(8, new Vector2(0.118027f, 0.108783f));
			fpath.SetPoint(9, new Vector2(0.148965f, 0.071246f));
			fpath.SetPoint(10, new Vector2(0.18646f, 0.040265f));
			fpath.SetPoint(11, new Vector2(0.229471f, 0.01686f));
			fpath.SetPoint(12, new Vector2(0.27696f, 0.00207f));
			fpath.SetPoint(13, new Vector2(0.327887f, -0.003086f));
			fpath.SetPoint(14, new Vector2(0.378813f, 0.00207f));
			fpath.SetPoint(15, new Vector2(0.426345f, 0.01686f));
			fpath.SetPoint(16, new Vector2(0.469357f, 0.040265f));
			fpath.SetPoint(17, new Vector2(0.506852f, 0.071246f));
			fpath.SetPoint(18, new Vector2(0.521081f, 0.088562f));
			fpath.SetPoint(19, new Vector2(0.609279f, -0.003199f));
			fpath.SetPoint(20, new Vector2(0.596546f, -0.018513f));
			fpath.SetPoint(21, new Vector2(0.540293f, -0.065025f));
			fpath.SetPoint(22, new Vector2(0.475723f, -0.100165f));
			fpath.SetPoint(23, new Vector2(0.404426f, -0.122381f));
			fpath.SetPoint(24, new Vector2(0.319293f, -0.129957f));
			fpath.SetPoint(25, new Vector2(-0.031062f, -0.380175f));
			fpath.SetPoint(26, new Vector2(-0.035624f, -0.437934f));
			fpath.SetPoint(27, new Vector2(-0.052451f, -0.49442f));
			fpath.SetPoint(28, new Vector2(-0.079103f, -0.543798f));
			fpath.SetPoint(29, new Vector2(-0.114051f, -0.585643f));
			fpath.SetPoint(30, new Vector2(-0.155811f, -0.619318f));
			fpath.SetPoint(31, new Vector2(-0.202918f, -0.644208f));
			fpath.SetPoint(32, new Vector2(-0.253887f, -0.659719f));
			fpath.SetPoint(33, new Vector2(-0.307254f, -0.665258f));
			fpath.SetPoint(34, new Vector2(-0.361469f, -0.660017f));
			fpath.SetPoint(35, new Vector2(-0.415261f, -0.643869f));
			fpath.SetPoint(36, new Vector2(-0.474611f, -0.610066f));
			fpath.SetPoint(37, new Vector2(-0.52244f, -0.564359f));
			fpath.SetPoint(38, new Vector2(-0.557664f, -0.509422f));
			fpath.SetPoint(39, new Vector2(-0.564595f, -0.48962f));
			fpath.SetPoint(40, new Vector2(-0.494049f, -0.492224f));
			fpath.SetPoint(41, new Vector2(-0.48172f, -0.51303f));
			fpath.SetPoint(42, new Vector2(-0.45666f, -0.5421f));
			fpath.SetPoint(43, new Vector2(-0.426273f, -0.566503f));
			fpath.SetPoint(44, new Vector2(-0.390901f, -0.585324f));
			fpath.SetPoint(45, new Vector2(-0.349438f, -0.597886f));
			fpath.SetPoint(46, new Vector2(-0.307551f, -0.601791f));
			fpath.SetPoint(47, new Vector2(-0.266385f, -0.597525f));
			fpath.SetPoint(48, new Vector2(-0.227087f, -0.585536f));
			fpath.SetPoint(49, new Vector2(-0.190759f, -0.566312f));
			fpath.SetPoint(50, new Vector2(-0.158527f, -0.540318f));
			fpath.SetPoint(51, new Vector2(-0.131557f, -0.508022f));
			fpath.SetPoint(52, new Vector2(-0.110932f, -0.469869f));
			fpath.SetPoint(53, new Vector2(-0.09854f, -0.429468f));
			fpath.SetPoint(54, new Vector2(-0.09436f, -0.387963f));
			fpath.SetPoint(55, new Vector2(-0.098391f, -0.346436f));
			fpath.SetPoint(56, new Vector2(-0.110592f, -0.305928f));
			fpath.SetPoint(57, new Vector2(-0.13039f, -0.26854f));
			fpath.SetPoint(58, new Vector2(-0.156723f, -0.236223f));
			fpath.SetPoint(59, new Vector2(-0.188871f, -0.209698f));
			fpath.SetPoint(60, new Vector2(-0.226175f, -0.18971f));
			fpath.SetPoint(61, new Vector2(-0.266024f, -0.177487f));
			fpath.SetPoint(62, new Vector2(-0.306257f, -0.173307f));
			fpath.SetPoint(63, new Vector2(-0.345937f, -0.176723f));
			fpath.SetPoint(64, new Vector2(-0.368704f, -0.183161f));
			fpath.SetPoint(65, new Vector2(-0.396967f, -0.125608f));
			fpath.SetPoint(66, new Vector2(-0.356292f, -0.113808f));
			fpath.SetPoint(67, new Vector2(-0.296962f, -0.109967f));
			fpath.SetPoint(68, new Vector2(-0.052091f, 0.2455f));
			fpath.SetPoint(69, new Vector2(-0.044452f, 0.327025f));
			fpath.SetPoint(70, new Vector2(-0.022278f, 0.398407f));
			fpath.SetPoint(71, new Vector2(0.012819f, 0.46302f));
			fpath.SetPoint(72, new Vector2(0.059269f, 0.519336f));
			fpath.SetPoint(73, new Vector2(0.088103f, 0.543243f));
			this.steamGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(34, true);
			fpath.SetPoint(0, new Vector2(0.404424f, 0.623163f));
			fpath.SetPoint(1, new Vector2(0.475721f, 0.600967f));
			fpath.SetPoint(2, new Vector2(0.540291f, 0.565849f));
			fpath.SetPoint(3, new Vector2(0.596543f, 0.519336f));
			fpath.SetPoint(4, new Vector2(0.642993f, 0.46302f));
			fpath.SetPoint(5, new Vector2(0.678048f, 0.398407f));
			fpath.SetPoint(6, new Vector2(0.700222f, 0.327025f));
			fpath.SetPoint(7, new Vector2(0.707967f, 0.250444f));
			fpath.SetPoint(8, new Vector2(0.700222f, 0.173863f));
			fpath.SetPoint(9, new Vector2(0.678048f, 0.102481f));
			fpath.SetPoint(10, new Vector2(0.642993f, 0.037847f));
			fpath.SetPoint(11, new Vector2(0.609188f, -0.003114f));
			fpath.SetPoint(12, new Vector2(0.521084f, 0.08848f));
			fpath.SetPoint(13, new Vector2(0.537809f, 0.108783f));
			fpath.SetPoint(14, new Vector2(0.561192f, 0.151859f));
			fpath.SetPoint(15, new Vector2(0.575983f, 0.199412f));
			fpath.SetPoint(16, new Vector2(0.581139f, 0.250444f));
			fpath.SetPoint(17, new Vector2(0.575983f, 0.301456f));
			fpath.SetPoint(18, new Vector2(0.561192f, 0.348987f));
			fpath.SetPoint(19, new Vector2(0.537809f, 0.392041f));
			fpath.SetPoint(20, new Vector2(0.50685f, 0.429578f));
			fpath.SetPoint(21, new Vector2(0.469355f, 0.460559f));
			fpath.SetPoint(22, new Vector2(0.426343f, 0.483964f));
			fpath.SetPoint(23, new Vector2(0.378811f, 0.498754f));
			fpath.SetPoint(24, new Vector2(0.327885f, 0.503931f));
			fpath.SetPoint(25, new Vector2(0.276958f, 0.498754f));
			fpath.SetPoint(26, new Vector2(0.229469f, 0.483964f));
			fpath.SetPoint(27, new Vector2(0.186458f, 0.460559f));
			fpath.SetPoint(28, new Vector2(0.17607f, 0.452499f));
			fpath.SetPoint(29, new Vector2(0.088191f, 0.543229f));
			fpath.SetPoint(30, new Vector2(0.115542f, 0.565849f));
			fpath.SetPoint(31, new Vector2(0.180092f, 0.600967f));
			fpath.SetPoint(32, new Vector2(0.251389f, 0.623163f));
			fpath.SetPoint(33, new Vector2(0.327885f, 0.630908f));
			this.steamGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(32, true);
			fpath.SetPoint(0, new Vector2(0.402364f, 0.426349f));
			fpath.SetPoint(1, new Vector2(0.43468f, 0.408784f));
			fpath.SetPoint(2, new Vector2(0.462838f, 0.385522f));
			fpath.SetPoint(3, new Vector2(0.486073f, 0.357329f));
			fpath.SetPoint(4, new Vector2(0.503617f, 0.324974f));
			fpath.SetPoint(5, new Vector2(0.514706f, 0.289222f));
			fpath.SetPoint(6, new Vector2(0.518572f, 0.25084f));
			fpath.SetPoint(7, new Vector2(0.514706f, 0.212459f));
			fpath.SetPoint(8, new Vector2(0.503617f, 0.176713f));
			fpath.SetPoint(9, new Vector2(0.486073f, 0.144368f));
			fpath.SetPoint(10, new Vector2(0.462838f, 0.116189f));
			fpath.SetPoint(11, new Vector2(0.43468f, 0.092941f));
			fpath.SetPoint(12, new Vector2(0.402364f, 0.075388f));
			fpath.SetPoint(13, new Vector2(0.366656f, 0.064295f));
			fpath.SetPoint(14, new Vector2(0.328321f, 0.060427f));
			fpath.SetPoint(15, new Vector2(0.290015f, 0.064295f));
			fpath.SetPoint(16, new Vector2(0.254328f, 0.075388f));
			fpath.SetPoint(17, new Vector2(0.222027f, 0.092941f));
			fpath.SetPoint(18, new Vector2(0.193879f, 0.116189f));
			fpath.SetPoint(19, new Vector2(0.170651f, 0.144368f));
			fpath.SetPoint(20, new Vector2(0.15311f, 0.176713f));
			fpath.SetPoint(21, new Vector2(0.142023f, 0.212459f));
			fpath.SetPoint(22, new Vector2(0.138156f, 0.25084f));
			fpath.SetPoint(23, new Vector2(0.142023f, 0.289222f));
			fpath.SetPoint(24, new Vector2(0.15311f, 0.324974f));
			fpath.SetPoint(25, new Vector2(0.170651f, 0.357329f));
			fpath.SetPoint(26, new Vector2(0.193879f, 0.385522f));
			fpath.SetPoint(27, new Vector2(0.222027f, 0.408784f));
			fpath.SetPoint(28, new Vector2(0.254328f, 0.426349f));
			fpath.SetPoint(29, new Vector2(0.290011f, 0.43745f));
			fpath.SetPoint(30, new Vector2(0.328321f, 0.441321f));
			fpath.SetPoint(31, new Vector2(0.366656f, 0.43745f));
			this.steamGeo.AddGeo(fpath.Fill(FFillType.TriangleFan, null, true));
		}
		return new FInstancedGeoSprite(this.steamGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size * 0.46f,
			color = fillColor
		};
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x0009D098 File Offset: 0x0009B298
	public FInstancedGeoSprite GetDelete(float size, Color32 fillColor, int partitionId = -1, int layer = -1)
	{
		if (this.deleteGeo == null)
		{
			FPath fpath = new FPath(4, true);
			fpath.SetPoint(3, new Vector2(-0.3161f, -0.504924f));
			fpath.SetPoint(2, new Vector2(0.348336f, -0.504924f));
			fpath.SetPoint(1, new Vector2(0.414779f, 0.287652f));
			fpath.SetPoint(0, new Vector2(-0.384917f, 0.287652f));
			this.deleteGeo = fpath.Fill(FFillType.TriangleFan, null, true);
			fpath = new FPath(8, true);
			fpath.SetPoint(7, new Vector2(-0.446614f, 0.341044f));
			fpath.SetPoint(6, new Vector2(0.465204f, 0.368333f));
			fpath.SetPoint(5, new Vector2(0.462238f, 0.465626f));
			fpath.SetPoint(4, new Vector2(0.109257f, 0.455541f));
			fpath.SetPoint(3, new Vector2(0.105697f, 0.534442f));
			fpath.SetPoint(2, new Vector2(-0.097192f, 0.527917f));
			fpath.SetPoint(1, new Vector2(-0.09482f, 0.450201f));
			fpath.SetPoint(0, new Vector2(-0.45136f, 0.439523f));
			this.deleteGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
		}
		return new FInstancedGeoSprite(this.deleteGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x0009D230 File Offset: 0x0009B430
	public FInstancedGeoSprite GetEdit(float size, Color32 fillColor, int partitionId = -1, int layer = -1)
	{
		if (this.editGeo == null)
		{
			FPath fpath = new FPath(14, true);
			fpath.SetPoint(0, new Vector2(-0.564526f, -0.512048f));
			fpath.SetPoint(1, new Vector2(-0.509878f, -0.25339f));
			fpath.SetPoint(2, new Vector2(-0.498362f, -0.257095f));
			fpath.SetPoint(3, new Vector2(-0.468377f, -0.269926f));
			fpath.SetPoint(4, new Vector2(-0.448604f, -0.280595f));
			fpath.SetPoint(5, new Vector2(-0.426983f, -0.294512f));
			fpath.SetPoint(6, new Vector2(-0.404168f, -0.312014f));
			fpath.SetPoint(7, new Vector2(-0.381136f, -0.333439f));
			fpath.SetPoint(8, new Vector2(-0.360276f, -0.357253f));
			fpath.SetPoint(9, new Vector2(-0.343002f, -0.38109f));
			fpath.SetPoint(10, new Vector2(-0.329096f, -0.403948f));
			fpath.SetPoint(11, new Vector2(-0.318232f, -0.424862f));
			fpath.SetPoint(12, new Vector2(-0.304977f, -0.456901f));
			fpath.SetPoint(13, new Vector2(-0.301066f, -0.46933f));
			this.editGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath = new FPath(26, true);
			fpath.SetPoint(0, new Vector2(-0.420899f, -0.140673f));
			fpath.SetPoint(1, new Vector2(0.161646f, 0.44071f));
			fpath.SetPoint(2, new Vector2(0.17653f, 0.437136f));
			fpath.SetPoint(3, new Vector2(0.214447f, 0.424055f));
			fpath.SetPoint(4, new Vector2(0.238783f, 0.412854f));
			fpath.SetPoint(5, new Vector2(0.265075f, 0.397948f));
			fpath.SetPoint(6, new Vector2(0.292018f, 0.378903f));
			fpath.SetPoint(7, new Vector2(0.31831f, 0.355284f));
			fpath.SetPoint(8, new Vector2(0.341234f, 0.328645f));
			fpath.SetPoint(9, new Vector2(0.359268f, 0.301679f));
			fpath.SetPoint(10, new Vector2(0.372957f, 0.275562f));
			fpath.SetPoint(11, new Vector2(0.382953f, 0.251508f));
			fpath.SetPoint(12, new Vector2(0.393926f, 0.214363f));
			fpath.SetPoint(13, new Vector2(0.396533f, 0.199848f));
			fpath.SetPoint(14, new Vector2(-0.19666f, -0.400515f));
			fpath.SetPoint(15, new Vector2(-0.2022f, -0.386489f));
			fpath.SetPoint(16, new Vector2(-0.21904f, -0.350322f));
			fpath.SetPoint(17, new Vector2(-0.231751f, -0.326703f));
			fpath.SetPoint(18, new Vector2(-0.247396f, -0.300867f));
			fpath.SetPoint(19, new Vector2(-0.266083f, -0.273924f));
			fpath.SetPoint(20, new Vector2(-0.287703f, -0.246959f));
			fpath.SetPoint(21, new Vector2(-0.31117f, -0.222036f));
			fpath.SetPoint(22, new Vector2(-0.334637f, -0.200448f));
			fpath.SetPoint(23, new Vector2(-0.357017f, -0.182175f));
			fpath.SetPoint(24, new Vector2(-0.377442f, -0.167225f));
			fpath.SetPoint(25, new Vector2(-0.40884f, -0.147311f));
			this.editGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fpath = new FPath(28, true);
			fpath.SetPoint(0, new Vector2(0.263662f, 0.532068f));
			fpath.SetPoint(1, new Vector2(0.362202f, 0.634106f));
			fpath.SetPoint(2, new Vector2(0.377629f, 0.632064f));
			fpath.SetPoint(3, new Vector2(0.394903f, 0.628457f));
			fpath.SetPoint(4, new Vector2(0.416958f, 0.622221f));
			fpath.SetPoint(5, new Vector2(0.442272f, 0.612649f));
			fpath.SetPoint(6, new Vector2(0.469867f, 0.599047f));
			fpath.SetPoint(7, new Vector2(0.498115f, 0.580719f));
			fpath.SetPoint(8, new Vector2(0.525927f, 0.55698f));
			fpath.SetPoint(9, new Vector2(0.549937f, 0.529526f));
			fpath.SetPoint(10, new Vector2(0.568515f, 0.501388f));
			fpath.SetPoint(11, new Vector2(0.582096f, 0.473923f));
			fpath.SetPoint(12, new Vector2(0.591548f, 0.448446f));
			fpath.SetPoint(13, new Vector2(0.597741f, 0.426304f));
			fpath.SetPoint(14, new Vector2(0.601108f, 0.408834f));
			fpath.SetPoint(15, new Vector2(0.603064f, 0.393255f));
			fpath.SetPoint(16, new Vector2(0.491487f, 0.281722f));
			fpath.SetPoint(17, new Vector2(0.488771f, 0.296182f));
			fpath.SetPoint(18, new Vector2(0.477798f, 0.333045f));
			fpath.SetPoint(19, new Vector2(0.467912f, 0.356816f));
			fpath.SetPoint(20, new Vector2(0.45444f, 0.38251f));
			fpath.SetPoint(21, new Vector2(0.436731f, 0.408899f));
			fpath.SetPoint(22, new Vector2(0.414351f, 0.434778f));
			fpath.SetPoint(23, new Vector2(0.388819f, 0.458256f));
			fpath.SetPoint(24, new Vector2(0.362854f, 0.478333f));
			fpath.SetPoint(25, new Vector2(0.33754f, 0.495097f));
			fpath.SetPoint(26, new Vector2(0.314181f, 0.508623f));
			fpath.SetPoint(27, new Vector2(0.277895f, 0.526321f));
			this.editGeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
		}
		return new FInstancedGeoSprite(this.editGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001823 RID: 6179 RVA: 0x0009D8E8 File Offset: 0x0009BAE8
	public FInstancedGeoSprite GetLeaderboard(float size, Color32 fillColor, Color32 backgroundColor, int partitionId = -1, int layer = 1)
	{
		if (this.podiumGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.27999997f, -0.39999998f) * 0.5f);
			fpath.AddPoint(new Vector2(-0.56f, -0.39999998f) * 0.5f);
			fpath.AddPoint(new Vector2(-0.56f, 0.20000005f) * 0.5f);
			fpath.AddPoint(new Vector2(-0.27999997f, 0.20000005f) * 0.5f);
			this.podiumGeo = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
			fpath.SetPoint(0, new Vector2(0.13999999f, -0.39999998f) * 0.5f);
			fpath.SetPoint(1, new Vector2(-0.13999999f, -0.39999998f) * 0.5f);
			fpath.SetPoint(2, new Vector2(-0.13999999f, 0.5f) * 0.5f);
			fpath.SetPoint(3, new Vector2(0.13999999f, 0.5f) * 0.5f);
			this.podiumGeo.AddGeo(fpath.Fill(FFillType.TriangleFanMidpoint, null, true));
			fpath.SetPoint(0, new Vector2(0.55999994f, -0.39999998f) * 0.5f);
			fpath.SetPoint(1, new Vector2(0.27999997f, -0.39999998f) * 0.5f);
			fpath.SetPoint(2, new Vector2(0.27999997f, -0.100000024f) * 0.5f);
			fpath.SetPoint(3, new Vector2(0.55999994f, -0.100000024f) * 0.5f);
			this.podiumGeo.AddGeo(fpath.Fill(FFillType.TriangleFanMidpoint, null, true));
		}
		return new FInstancedGeoSprite(this.podiumGeo, (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x0009DB08 File Offset: 0x0009BD08
	public FGeoSprite GetTimerRing(float radius, float width, float percentage, int partitionId, int layer, FShader shader = null)
	{
		int num;
		Vector2 vector;
		Vector2 vector2;
		this.GetTimerPathGeo(percentage, out num, out vector, out vector2);
		float num2 = radius - width;
		FGeo fgeo = new FGeo(FFacetType.Triangle, true, FVertexType.POSITION | FVertexType.NORMAL | FVertexType.ALPHA);
		for (int i = 0; i < num; i++)
		{
			Vector2 point = this.unitCirclePath.GetPoint(i);
			fgeo.AddVertex(point * num2, false);
			Vector2 vector3 = point * radius;
			fgeo.AddVertex(vector3, false);
			fgeo.AddVertex(vector3, point, 0, false);
		}
		fgeo.AddVertex(vector * num2, false);
		fgeo.AddVertex(vector * radius, false);
		fgeo.AddVertex(vector * radius, vector, 0, false);
		for (int j = 0; j < num; j++)
		{
			fgeo.AddFace(j * 3, j * 3 + 1, j * 3 + 3);
			fgeo.AddFace(j * 3 + 1, j * 3 + 4, j * 3 + 3);
			fgeo.AddFace(j * 3 + 1, j * 3 + 2, j * 3 + 4);
			fgeo.AddFace(j * 3 + 2, j * 3 + 5, j * 3 + 4);
		}
		Vector2 point2 = this.unitCirclePath.GetPoint(0);
		fgeo.AddVertex(point2 * num2, new Vector2(-1f, 0f), 0, false);
		fgeo.AddVertex(point2 * radius, new Vector2(-1f, 0f), 0, false);
		int num3 = (num + 1) * 3;
		fgeo.AddFace(num3, num3 + 1, 0);
		fgeo.AddFace(num3 + 1, 1, 0);
		fgeo.AddFace(num3 + 1, 2, 1);
		fgeo.AddVertex(vector * num2, vector2, 0, false);
		fgeo.AddVertex(vector * radius, vector2, 0, false);
		num3 = (num + 1) * 3 + 2;
		fgeo.AddFace(num * 3, num * 3 + 1, num3);
		fgeo.AddFace(num * 3 + 1, num3 + 1, num3);
		fgeo.AddFace(num * 3 + 1, num * 3 + 2, num3 + 1);
		return new FGeoSprite(fgeo, partitionId, layer, shader, -1, null);
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x0009DD20 File Offset: 0x0009BF20
	public FGeoSprite GetTimerFringe(float radius, float width, int externalAlpha, int internalAlpha, float percentage, int partitionId, int layer)
	{
		int num;
		Vector2 vector;
		Vector2 vector2;
		this.GetTimerPathGeo(percentage, out num, out vector, out vector2);
		float num2 = radius - width;
		FGeo fgeo = new FGeo(FFacetType.Triangle, true, FVertexType.POSITION | FVertexType.NORMAL | FVertexType.ALPHA);
		for (int i = 0; i < num; i++)
		{
			Vector2 point = this.unitCirclePath.GetPoint(i);
			fgeo.AddVertex(point * num2, Vector2.zero, internalAlpha, false);
			fgeo.AddVertex(point * radius, Vector2.zero, externalAlpha, false);
		}
		fgeo.AddVertex(vector * num2, Vector2.zero, internalAlpha, false);
		fgeo.AddVertex(vector * radius, Vector2.zero, externalAlpha, false);
		for (int j = 0; j < num; j++)
		{
			fgeo.AddFace(j * 2, j * 2 + 1, j * 2 + 2);
			fgeo.AddFace(j * 2 + 1, j * 2 + 3, j * 2 + 2);
		}
		Vector2 point2 = this.unitCirclePath.GetPoint(0);
		fgeo.AddVertex(point2 * num2, new Vector2(-1f, 0f), 0, false);
		fgeo.AddVertex(point2 * radius, new Vector2(-1f, 0f), 0, false);
		int num3 = (num + 1) * 2;
		fgeo.AddFace(num3, num3 + 1, 0);
		fgeo.AddFace(num3 + 1, 1, 0);
		fgeo.AddVertex(vector * num2, vector2, 0, false);
		fgeo.AddVertex(vector * radius, vector2, 0, false);
		num3 = (num + 1) * 2 + 2;
		fgeo.AddFace(num * 2, num * 2 + 1, num3);
		fgeo.AddFace(num * 2 + 1, num3 + 1, num3);
		return new FGeoSprite(fgeo, partitionId, layer, null, -1, null);
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x0009DED8 File Offset: 0x0009C0D8
	public FGeoSprite GetTimerCentre(float radius, bool generateFullAlphaFringe, float percentage, int partitionId, int layer)
	{
		FGeo fgeo;
		if (percentage >= 1f)
		{
			fgeo = this.unitCircle;
		}
		else
		{
			int num;
			Vector2 vector;
			Vector2 vector2;
			this.GetTimerPathGeo(percentage, out num, out vector, out vector2);
			fgeo = new FGeo(FFacetType.Triangle, true, FVertexType.POSITION | FVertexType.NORMAL | FVertexType.ALPHA);
			fgeo.AddVertex(Vector2.zero, false);
			for (int i = 0; i < num; i++)
			{
				fgeo.AddVertex(this.unitCirclePath.GetPoint(i), false);
			}
			fgeo.AddVertex(vector, false);
			for (int j = 0; j < num; j++)
			{
				fgeo.AddFace(0, j + 1, j + 2);
			}
			if (generateFullAlphaFringe)
			{
				fgeo.AddVertex(this.unitCirclePath.GetPoint(0), new Vector2(-1f, 0f), 0, false);
				for (int k = 0; k < num; k++)
				{
					Vector2 point = this.unitCirclePath.GetPoint(k);
					fgeo.AddVertex(point, point, 0, false);
				}
				fgeo.AddVertex(vector, vector, 0, false);
				fgeo.AddVertex(vector, vector2, 0, false);
				int num2 = num + 2;
				for (int l = 0; l < num; l++)
				{
					fgeo.AddFace(l + 1, num2 + 1 + l, l + 2);
					fgeo.AddFace(num2 + 1 + l, num2 + 2 + l, l + 2);
				}
				fgeo.AddFace(num2, num2 + 1, 1);
				fgeo.AddFace(num + 1, num2 + num + 1, num2 + num + 2);
			}
			FPath fpath = new FPath(3, false);
			fpath.SetPoint(0, vector);
			fpath.SetPoint(1, Vector2.zero);
			fpath.SetPoint(2, this.unitCirclePath.GetPoint(0));
			fgeo.AddAlphaFringe(fpath, false);
		}
		return new FGeoSprite(fgeo, partitionId, layer, null, -1, null)
		{
			scale = radius
		};
	}

	// Token: 0x06001827 RID: 6183 RVA: 0x0009E090 File Offset: 0x0009C290
	private void GetTimerPathGeo(float percentage, out int circlePathPointCount, out Vector2 lastPoint, out Vector2 tangent)
	{
		float num = (float)this.unitCirclePath.count * percentage;
		int num2 = Mathf.FloorToInt(num);
		float num3 = num - (float)num2;
		if (num3 > 0f)
		{
			circlePathPointCount = num2 + 1;
			lastPoint = this.unitCirclePath.GetPoint(num2) * (1f - num3) + this.unitCirclePath.GetPoint(num2 + 1) * num3;
			lastPoint.Normalize();
		}
		else
		{
			circlePathPointCount = num2;
			lastPoint = this.unitCirclePath.GetPoint(circlePathPointCount);
		}
		tangent = lastPoint - this.unitCirclePath.GetPoint(circlePathPointCount - 1);
		tangent.Normalize();
	}

	// Token: 0x06001828 RID: 6184 RVA: 0x0009E140 File Offset: 0x0009C340
	public FGeoSprite GetLoadingIndicator(float radius, float percentage, int partitionId, int layer = 0)
	{
		FPath fpath = new FPath(true);
		FGeo fgeo = null;
		if (percentage == 0.5f)
		{
			fpath.AddCircle(Vector2.zero, radius, 1f);
			fgeo = fpath.Fill(FFillType.TriangleFan, null, true);
		}
		else if (percentage < 0.5f)
		{
			percentage *= 2f;
			fpath.AddArc(Vector2.zero, radius, 1.5707964f, percentage * 3.1415927f * -2f, false, 1f);
			fpath.AddPoint(Vector2.zero);
			fgeo = fpath.Fill(FFillType.Concave, null, true);
		}
		else if (percentage > 0.5f)
		{
			percentage = (percentage - 0.5f) * 2f;
			float num = (1f - percentage) * 3.1415927f * -2f;
			float num2;
			if (percentage < 0.25f)
			{
				percentage *= 4f;
				num2 = 1.5707964f - 1.5707964f * percentage;
			}
			else
			{
				percentage = (percentage - 0.25f) * 1.3333334f;
				num2 = 6.2831855f - percentage * 3.1415927f * 1.5f;
			}
			fpath.AddArc(Vector2.zero, radius, num2, num, false, 1f);
			fpath.AddPoint(Vector2.zero);
			fgeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FGeoSprite(fgeo, partitionId, layer, null, -1, null);
	}

	// Token: 0x06001829 RID: 6185 RVA: 0x0009E28F File Offset: 0x0009C48F
	public FGeoSprite GetProgressIndicator(float radius, float percentage, int partitionId, int layer = 0)
	{
		return this.GetLoadingIndicator(radius, percentage * 0.5f, partitionId, layer);
	}

	// Token: 0x0600182A RID: 6186 RVA: 0x0009E2A4 File Offset: 0x0009C4A4
	public FInstancedGeoSprite GetAssetIcon(AssetType type, float size, Color32 color, int partitionId, int layer = 0)
	{
		FGeo fgeo = this.assetIconGeos[(int)type];
		if (fgeo == null)
		{
			return null;
		}
		return new FInstancedGeoSprite(fgeo, partitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = color
		};
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x0009E2D8 File Offset: 0x0009C4D8
	public FInstancedGeoSprite GetPadlockIcon(bool locked, Vector2 origin, float size, Color32 color, int partitionId = -1, int layer = 0)
	{
		FInstancedGeoSprite finstancedGeoSprite = new FInstancedGeoSprite(this.padlockGeo[locked ? 1 : 0], (partitionId == -1) ? Main.Instance.Scene.MenuDetailPartitionId : partitionId, layer, FInstancedGeoShader.Standard);
		finstancedGeoSprite.SetPosition(origin);
		finstancedGeoSprite.scale = size;
		finstancedGeoSprite.color = color;
		return finstancedGeoSprite;
	}

	// Token: 0x0600182C RID: 6188 RVA: 0x0009E32C File Offset: 0x0009C52C
	public FInstancedGeoSprite GetFacebook(float size, Color32 fillColor, int layer = 1)
	{
		if (this.facebookGeo == null)
		{
			FPath fpath = new FPath(33, true);
			fpath.SetPoint(0, new Vector2(-0.102841f, -0.386848f));
			fpath.SetPoint(1, new Vector2(-0.102841f, 0.001164f));
			fpath.SetPoint(2, new Vector2(-0.182384f, 0.001164f));
			fpath.SetPoint(3, new Vector2(-0.182384f, 0.135028f));
			fpath.SetPoint(4, new Vector2(-0.102841f, 0.135028f));
			fpath.SetPoint(5, new Vector2(-0.102841f, 0.256281f));
			fpath.SetPoint(6, new Vector2(-0.100665f, 0.269621f));
			fpath.SetPoint(7, new Vector2(-0.097325f, 0.28467f));
			fpath.SetPoint(8, new Vector2(-0.091015f, 0.300605f));
			fpath.SetPoint(9, new Vector2(-0.084647f, 0.314862f));
			fpath.SetPoint(10, new Vector2(-0.07668f, 0.328867f));
			fpath.SetPoint(11, new Vector2(-0.0671f, 0.341818f));
			fpath.SetPoint(12, new Vector2(-0.054771f, 0.353482f));
			fpath.SetPoint(13, new Vector2(-0.036614f, 0.366303f));
			fpath.SetPoint(14, new Vector2(-0.017357f, 0.374896f));
			fpath.SetPoint(15, new Vector2(0.006014f, 0.382649f));
			fpath.SetPoint(16, new Vector2(0.028683f, 0.387217f));
			fpath.SetPoint(17, new Vector2(0.057213f, 0.389176f));
			fpath.SetPoint(18, new Vector2(0.176527f, 0.389176f));
			fpath.SetPoint(19, new Vector2(0.176527f, 0.256281f));
			fpath.SetPoint(20, new Vector2(0.09456f, 0.256281f));
			fpath.SetPoint(21, new Vector2(0.086277f, 0.255129f));
			fpath.SetPoint(22, new Vector2(0.078813f, 0.253024f));
			fpath.SetPoint(23, new Vector2(0.072734f, 0.249128f));
			fpath.SetPoint(24, new Vector2(0.066352f, 0.242893f));
			fpath.SetPoint(25, new Vector2(0.0617f, 0.236337f));
			fpath.SetPoint(26, new Vector2(0.058359f, 0.22918f));
			fpath.SetPoint(27, new Vector2(0.057213f, 0.221845f));
			fpath.SetPoint(28, new Vector2(0.057213f, 0.135028f));
			fpath.SetPoint(29, new Vector2(0.177497f, 0.135028f));
			fpath.SetPoint(30, new Vector2(0.163917f, 0.001164f));
			fpath.SetPoint(31, new Vector2(0.057213f, 0.001164f));
			fpath.SetPoint(32, new Vector2(0.057213f, -0.386848f));
			this.facebookGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.facebookGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x0600182D RID: 6189 RVA: 0x0009E67C File Offset: 0x0009C87C
	public FInstancedGeoSprite GetDPC(float size, Color32 fillColor, int layer = 1)
	{
		if (this.dpcGeo == null)
		{
			FPath fpath = new FPath(299, true);
			fpath.SetPoint(0, new Vector2(-0.169964f, 0.442632f));
			fpath.SetPoint(1, new Vector2(-0.151818f, 0.440842f));
			fpath.SetPoint(2, new Vector2(-0.143215f, 0.438062f));
			fpath.SetPoint(3, new Vector2(-0.135367f, 0.433745f));
			fpath.SetPoint(4, new Vector2(-0.128601f, 0.427683f));
			fpath.SetPoint(5, new Vector2(-0.123249f, 0.419665f));
			fpath.SetPoint(6, new Vector2(-0.11964f, 0.409483f));
			fpath.SetPoint(7, new Vector2(-0.118104f, 0.396925f));
			fpath.SetPoint(8, new Vector2(-0.116885f, 0.385959f));
			fpath.SetPoint(9, new Vector2(-0.114338f, 0.376991f));
			fpath.SetPoint(10, new Vector2(-0.107915f, 0.363067f));
			fpath.SetPoint(11, new Vector2(-0.104138f, 0.351189f));
			fpath.SetPoint(12, new Vector2(-0.104899f, 0.344779f));
			fpath.SetPoint(13, new Vector2(-0.108311f, 0.337394f));
			fpath.SetPoint(14, new Vector2(-0.113499f, 0.331795f));
			fpath.SetPoint(15, new Vector2(-0.120468f, 0.32817f));
			fpath.SetPoint(16, new Vector2(-0.128691f, 0.326318f));
			fpath.SetPoint(17, new Vector2(-0.13764f, 0.326037f));
			fpath.SetPoint(18, new Vector2(-0.15561f, 0.329381f));
			fpath.SetPoint(19, new Vector2(-0.170155f, 0.336588f));
			fpath.SetPoint(20, new Vector2(-0.187499f, 0.352901f));
			fpath.SetPoint(21, new Vector2(-0.195852f, 0.361022f));
			fpath.SetPoint(22, new Vector2(-0.197711f, 0.357997f));
			fpath.SetPoint(23, new Vector2(-0.197593f, 0.354728f));
			fpath.SetPoint(24, new Vector2(-0.193651f, 0.347832f));
			fpath.SetPoint(25, new Vector2(-0.188484f, 0.34108f));
			fpath.SetPoint(26, new Vector2(-0.186547f, 0.335219f));
			fpath.SetPoint(27, new Vector2(-0.18941f, 0.331025f));
			fpath.SetPoint(28, new Vector2(-0.194737f, 0.330601f));
			fpath.SetPoint(29, new Vector2(-0.202342f, 0.331152f));
			fpath.SetPoint(30, new Vector2(-0.21204f, 0.329885f));
			fpath.SetPoint(31, new Vector2(-0.223645f, 0.324008f));
			fpath.SetPoint(32, new Vector2(-0.23697f, 0.310726f));
			fpath.SetPoint(33, new Vector2(-0.25183f, 0.287247f));
			fpath.SetPoint(34, new Vector2(-0.26804f, 0.250777f));
			fpath.SetPoint(35, new Vector2(-0.274864f, 0.222745f));
			fpath.SetPoint(36, new Vector2(-0.278321f, 0.196317f));
			fpath.SetPoint(37, new Vector2(-0.2794f, 0.168959f));
			fpath.SetPoint(38, new Vector2(-0.278997f, 0.14028f));
			fpath.SetPoint(39, new Vector2(-0.276474f, 0.11098f));
			fpath.SetPoint(40, new Vector2(-0.271194f, 0.081757f));
			fpath.SetPoint(41, new Vector2(-0.262518f, 0.053309f));
			fpath.SetPoint(42, new Vector2(-0.249811f, 0.026335f));
			fpath.SetPoint(43, new Vector2(-0.232434f, 0.001534f));
			fpath.SetPoint(44, new Vector2(-0.209751f, -0.020396f));
			fpath.SetPoint(45, new Vector2(-0.189466f, -0.034967f));
			fpath.SetPoint(46, new Vector2(-0.17739f, -0.042489f));
			fpath.SetPoint(47, new Vector2(-0.167694f, -0.047059f));
			fpath.SetPoint(48, new Vector2(-0.157016f, -0.049269f));
			fpath.SetPoint(49, new Vector2(-0.146258f, -0.04947f));
			fpath.SetPoint(50, new Vector2(-0.136092f, -0.047317f));
			fpath.SetPoint(51, new Vector2(-0.127186f, -0.042465f));
			fpath.SetPoint(52, new Vector2(-0.118994f, -0.032714f));
			fpath.SetPoint(53, new Vector2(-0.114115f, -0.020916f));
			fpath.SetPoint(54, new Vector2(-0.110901f, -0.004759f));
			fpath.SetPoint(55, new Vector2(-0.111928f, -0.000158f));
			fpath.SetPoint(56, new Vector2(-0.114128f, 0.002819f));
			fpath.SetPoint(57, new Vector2(-0.120295f, 0.005983f));
			fpath.SetPoint(58, new Vector2(-0.125902f, 0.008897f));
			fpath.SetPoint(59, new Vector2(-0.128083f, 0.013595f));
			fpath.SetPoint(60, new Vector2(-0.129181f, 0.015606f));
			fpath.SetPoint(61, new Vector2(-0.131897f, 0.017013f));
			fpath.SetPoint(62, new Vector2(-0.140353f, 0.016881f));
			fpath.SetPoint(63, new Vector2(-0.144052f, 0.017247f));
			fpath.SetPoint(64, new Vector2(-0.14465f, 0.019294f));
			fpath.SetPoint(65, new Vector2(-0.13877f, 0.021461f));
			fpath.SetPoint(66, new Vector2(-0.135348f, 0.023486f));
			fpath.SetPoint(67, new Vector2(-0.134072f, 0.02758f));
			fpath.SetPoint(68, new Vector2(-0.132973f, 0.036164f));
			fpath.SetPoint(69, new Vector2(-0.128691f, 0.04299f));
			fpath.SetPoint(70, new Vector2(-0.121869f, 0.047743f));
			fpath.SetPoint(71, new Vector2(-0.11315f, 0.050105f));
			fpath.SetPoint(72, new Vector2(-0.102956f, 0.049901f));
			fpath.SetPoint(73, new Vector2(-0.094223f, 0.046908f));
			fpath.SetPoint(74, new Vector2(-0.087673f, 0.041246f));
			fpath.SetPoint(75, new Vector2(-0.084026f, 0.033034f));
			fpath.SetPoint(76, new Vector2(-0.08445f, 0.023165f));
			fpath.SetPoint(77, new Vector2(-0.086482f, 0.018655f));
			fpath.SetPoint(78, new Vector2(-0.089851f, 0.01505f));
			fpath.SetPoint(79, new Vector2(-0.094792f, 0.010012f));
			fpath.SetPoint(80, new Vector2(-0.097437f, 0.004335f));
			fpath.SetPoint(81, new Vector2(-0.094066f, -0.003477f));
			fpath.SetPoint(82, new Vector2(-0.089501f, -0.011081f));
			fpath.SetPoint(83, new Vector2(-0.08681f, -0.015114f));
			fpath.SetPoint(84, new Vector2(-0.083808f, -0.015814f));
			fpath.SetPoint(85, new Vector2(-0.074021f, -0.011325f));
			fpath.SetPoint(86, new Vector2(0.032903f, 0.039909f));
			fpath.SetPoint(87, new Vector2(0.085199f, 0.064279f));
			fpath.SetPoint(88, new Vector2(0.08704f, 0.066394f));
			fpath.SetPoint(89, new Vector2(0.087168f, 0.069902f));
			fpath.SetPoint(90, new Vector2(0.08394f, 0.079435f));
			fpath.SetPoint(91, new Vector2(0.075141f, 0.096936f));
			fpath.SetPoint(92, new Vector2(0.074246f, 0.105349f));
			fpath.SetPoint(93, new Vector2(0.07769f, 0.113038f));
			fpath.SetPoint(94, new Vector2(0.084739f, 0.119867f));
			fpath.SetPoint(95, new Vector2(0.094663f, 0.125699f));
			fpath.SetPoint(96, new Vector2(0.104498f, 0.128305f));
			fpath.SetPoint(97, new Vector2(0.111952f, 0.126187f));
			fpath.SetPoint(98, new Vector2(0.118243f, 0.120576f));
			fpath.SetPoint(99, new Vector2(0.124593f, 0.112702f));
			fpath.SetPoint(100, new Vector2(0.13989f, 0.090304f));
			fpath.SetPoint(101, new Vector2(0.151976f, 0.067547f));
			fpath.SetPoint(102, new Vector2(0.161273f, 0.045917f));
			fpath.SetPoint(103, new Vector2(0.161545f, 0.040115f));
			fpath.SetPoint(104, new Vector2(0.158821f, 0.034848f));
			fpath.SetPoint(105, new Vector2(0.152057f, 0.028916f));
			fpath.SetPoint(106, new Vector2(0.142658f, 0.02424f));
			fpath.SetPoint(107, new Vector2(0.132567f, 0.021316f));
			fpath.SetPoint(108, new Vector2(0.123724f, 0.020642f));
			fpath.SetPoint(109, new Vector2(0.118383f, 0.023395f));
			fpath.SetPoint(110, new Vector2(0.113143f, 0.029862f));
			fpath.SetPoint(111, new Vector2(0.101083f, 0.048524f));
			fpath.SetPoint(112, new Vector2(0.095904f, 0.053961f));
			fpath.SetPoint(113, new Vector2(0.088495f, 0.054238f));
			fpath.SetPoint(114, new Vector2(0.048522f, 0.037914f));
			fpath.SetPoint(115, new Vector2(-0.077341f, -0.0248f));
			fpath.SetPoint(116, new Vector2(-0.080283f, -0.028452f));
			fpath.SetPoint(117, new Vector2(-0.080735f, -0.03327f));
			fpath.SetPoint(118, new Vector2(-0.078593f, -0.042465f));
			fpath.SetPoint(119, new Vector2(-0.074646f, -0.056703f));
			fpath.SetPoint(120, new Vector2(-0.070436f, -0.063998f));
			fpath.SetPoint(121, new Vector2(-0.065118f, -0.067207f));
			fpath.SetPoint(122, new Vector2(-0.025777f, -0.083291f));
			fpath.SetPoint(123, new Vector2(0.008772f, -0.099707f));
			fpath.SetPoint(124, new Vector2(0.040662f, -0.117925f));
			fpath.SetPoint(125, new Vector2(0.070965f, -0.138491f));
			fpath.SetPoint(126, new Vector2(0.100754f, -0.161951f));
			fpath.SetPoint(127, new Vector2(0.124246f, -0.185775f));
			fpath.SetPoint(128, new Vector2(0.144456f, -0.213529f));
			fpath.SetPoint(129, new Vector2(0.161397f, -0.243076f));
			fpath.SetPoint(130, new Vector2(0.175085f, -0.272281f));
			fpath.SetPoint(131, new Vector2(0.18822f, -0.297636f));
			fpath.SetPoint(132, new Vector2(0.205019f, -0.31935f));
			fpath.SetPoint(133, new Vector2(0.214921f, -0.328581f));
			fpath.SetPoint(134, new Vector2(0.225893f, -0.33659f));
			fpath.SetPoint(135, new Vector2(0.237987f, -0.343272f));
			fpath.SetPoint(136, new Vector2(0.251253f, -0.348523f));
			fpath.SetPoint(137, new Vector2(0.260656f, -0.350447f));
			fpath.SetPoint(138, new Vector2(0.271643f, -0.351041f));
			fpath.SetPoint(139, new Vector2(0.294646f, -0.349478f));
			fpath.SetPoint(140, new Vector2(0.309616f, -0.345626f));
			fpath.SetPoint(141, new Vector2(0.326295f, -0.336566f));
			fpath.SetPoint(142, new Vector2(0.334082f, -0.329287f));
			fpath.SetPoint(143, new Vector2(0.337034f, -0.324014f));
			fpath.SetPoint(144, new Vector2(0.338188f, -0.317479f));
			fpath.SetPoint(145, new Vector2(0.337014f, -0.311534f));
			fpath.SetPoint(146, new Vector2(0.334113f, -0.305828f));
			fpath.SetPoint(147, new Vector2(0.329141f, -0.300959f));
			fpath.SetPoint(148, new Vector2(0.321754f, -0.297522f));
			fpath.SetPoint(149, new Vector2(0.314203f, -0.296381f));
			fpath.SetPoint(150, new Vector2(0.306268f, -0.297288f));
			fpath.SetPoint(151, new Vector2(0.287145f, -0.304832f));
			fpath.SetPoint(152, new Vector2(0.261176f, -0.320331f));
			fpath.SetPoint(153, new Vector2(0.253612f, -0.323353f));
			fpath.SetPoint(154, new Vector2(0.2463f, -0.324638f));
			fpath.SetPoint(155, new Vector2(0.239583f, -0.323489f));
			fpath.SetPoint(156, new Vector2(0.2338f, -0.319208f));
			fpath.SetPoint(157, new Vector2(0.230026f, -0.310888f));
			fpath.SetPoint(158, new Vector2(0.230026f, -0.306495f));
			fpath.SetPoint(159, new Vector2(0.232056f, -0.303177f));
			fpath.SetPoint(160, new Vector2(0.234797f, -0.30277f));
			fpath.SetPoint(161, new Vector2(0.236622f, -0.305201f));
			fpath.SetPoint(162, new Vector2(0.238338f, -0.310837f));
			fpath.SetPoint(163, new Vector2(0.240641f, -0.313989f));
			fpath.SetPoint(164, new Vector2(0.243884f, -0.314612f));
			fpath.SetPoint(165, new Vector2(0.252016f, -0.310583f));
			fpath.SetPoint(166, new Vector2(0.266644f, -0.297586f));
			fpath.SetPoint(167, new Vector2(0.286689f, -0.282936f));
			fpath.SetPoint(168, new Vector2(0.297907f, -0.277923f));
			fpath.SetPoint(169, new Vector2(0.311778f, -0.274913f));
			fpath.SetPoint(170, new Vector2(0.325892f, -0.27464f));
			fpath.SetPoint(171, new Vector2(0.337902f, -0.277068f));
			fpath.SetPoint(172, new Vector2(0.347869f, -0.2816f));
			fpath.SetPoint(173, new Vector2(0.355858f, -0.287639f));
			fpath.SetPoint(174, new Vector2(0.361932f, -0.294591f));
			fpath.SetPoint(175, new Vector2(0.366153f, -0.301858f));
			fpath.SetPoint(176, new Vector2(0.369293f, -0.314954f));
			fpath.SetPoint(177, new Vector2(0.367699f, -0.327849f));
			fpath.SetPoint(178, new Vector2(0.363608f, -0.339844f));
			fpath.SetPoint(179, new Vector2(0.357096f, -0.35083f));
			fpath.SetPoint(180, new Vector2(0.348241f, -0.360696f));
			fpath.SetPoint(181, new Vector2(0.337117f, -0.369333f));
			fpath.SetPoint(182, new Vector2(0.323803f, -0.376631f));
			fpath.SetPoint(183, new Vector2(0.308374f, -0.38248f));
			fpath.SetPoint(184, new Vector2(0.290908f, -0.386771f));
			fpath.SetPoint(185, new Vector2(0.257471f, -0.390508f));
			fpath.SetPoint(186, new Vector2(0.226796f, -0.388657f));
			fpath.SetPoint(187, new Vector2(0.19743f, -0.381554f));
			fpath.SetPoint(188, new Vector2(0.167921f, -0.369541f));
			fpath.SetPoint(189, new Vector2(0.138354f, -0.35291f));
			fpath.SetPoint(190, new Vector2(0.12329f, -0.34182f));
			fpath.SetPoint(191, new Vector2(0.107966f, -0.328216f));
			fpath.SetPoint(192, new Vector2(0.103291f, -0.322009f));
			fpath.SetPoint(193, new Vector2(0.100936f, -0.315228f));
			fpath.SetPoint(194, new Vector2(0.100653f, -0.300518f));
			fpath.SetPoint(195, new Vector2(0.102053f, -0.285236f));
			fpath.SetPoint(196, new Vector2(0.101801f, -0.27774f));
			fpath.SetPoint(197, new Vector2(0.100071f, -0.270531f));
			fpath.SetPoint(198, new Vector2(0.100331f, -0.269685f));
			fpath.SetPoint(199, new Vector2(0.100071f, -0.270499f));
			fpath.SetPoint(200, new Vector2(0.095661f, -0.284312f));
			fpath.SetPoint(201, new Vector2(0.095815f, -0.284246f));
			fpath.SetPoint(202, new Vector2(0.096867f, -0.281448f));
			fpath.SetPoint(203, new Vector2(0.089678f, -0.317189f));
			fpath.SetPoint(204, new Vector2(0.0837f, -0.353191f));
			fpath.SetPoint(205, new Vector2(0.080595f, -0.367681f));
			fpath.SetPoint(206, new Vector2(0.077533f, -0.374504f));
			fpath.SetPoint(207, new Vector2(0.072422f, -0.37996f));
			fpath.SetPoint(208, new Vector2(0.064763f, -0.3834f));
			fpath.SetPoint(209, new Vector2(0.056049f, -0.384462f));
			fpath.SetPoint(210, new Vector2(0.038737f, -0.382453f));
			fpath.SetPoint(211, new Vector2(0.031418f, -0.378689f));
			fpath.SetPoint(212, new Vector2(0.027205f, -0.372122f));
			fpath.SetPoint(213, new Vector2(0.023087f, -0.35612f));
			fpath.SetPoint(214, new Vector2(0.019632f, -0.338075f));
			fpath.SetPoint(215, new Vector2(0.018016f, -0.319739f));
			fpath.SetPoint(216, new Vector2(0.017083f, -0.301717f));
			fpath.SetPoint(217, new Vector2(0.017477f, -0.293134f));
			fpath.SetPoint(218, new Vector2(0.019384f, -0.28408f));
			fpath.SetPoint(219, new Vector2(0.022997f, -0.277584f));
			fpath.SetPoint(220, new Vector2(0.030009f, -0.269144f));
			fpath.SetPoint(221, new Vector2(0.038998f, -0.261238f));
			fpath.SetPoint(222, new Vector2(0.04854f, -0.256346f));
			fpath.SetPoint(223, new Vector2(0.034365f, -0.261413f));
			fpath.SetPoint(224, new Vector2(0.024023f, -0.267587f));
			fpath.SetPoint(225, new Vector2(0.016873f, -0.274725f));
			fpath.SetPoint(226, new Vector2(0.012271f, -0.282682f));
			fpath.SetPoint(227, new Vector2(0.008141f, -0.300479f));
			fpath.SetPoint(228, new Vector2(0.006494f, -0.319824f));
			fpath.SetPoint(229, new Vector2(0.003426f, -0.359834f));
			fpath.SetPoint(230, new Vector2(-0.000445f, -0.399789f));
			fpath.SetPoint(231, new Vector2(-0.002546f, -0.411759f));
			fpath.SetPoint(232, new Vector2(-0.006304f, -0.423205f));
			fpath.SetPoint(233, new Vector2(-0.013145f, -0.432441f));
			fpath.SetPoint(234, new Vector2(-0.018168f, -0.435704f));
			fpath.SetPoint(235, new Vector2(-0.024497f, -0.437782f));
			fpath.SetPoint(236, new Vector2(-0.036356f, -0.439354f));
			fpath.SetPoint(237, new Vector2(-0.051031f, -0.439305f));
			fpath.SetPoint(238, new Vector2(-0.064858f, -0.436227f));
			fpath.SetPoint(239, new Vector2(-0.070308f, -0.433112f));
			fpath.SetPoint(240, new Vector2(-0.074172f, -0.428712f));
			fpath.SetPoint(241, new Vector2(-0.078914f, -0.416132f));
			fpath.SetPoint(242, new Vector2(-0.080867f, -0.402888f));
			fpath.SetPoint(243, new Vector2(-0.090415f, -0.333341f));
			fpath.SetPoint(244, new Vector2(-0.096102f, -0.284643f));
			fpath.SetPoint(245, new Vector2(-0.098308f, -0.277683f));
			fpath.SetPoint(246, new Vector2(-0.104102f, -0.272643f));
			fpath.SetPoint(247, new Vector2(-0.106712f, -0.271846f));
			fpath.SetPoint(248, new Vector2(-0.108688f, -0.272609f));
			fpath.SetPoint(249, new Vector2(-0.111109f, -0.277227f));
			fpath.SetPoint(250, new Vector2(-0.112409f, -0.287719f));
			fpath.SetPoint(251, new Vector2(-0.117456f, -0.331194f));
			fpath.SetPoint(252, new Vector2(-0.125799f, -0.374316f));
			fpath.SetPoint(253, new Vector2(-0.128546f, -0.387743f));
			fpath.SetPoint(254, new Vector2(-0.131252f, -0.393949f));
			fpath.SetPoint(255, new Vector2(-0.135995f, -0.398697f));
			fpath.SetPoint(256, new Vector2(-0.146251f, -0.402365f));
			fpath.SetPoint(257, new Vector2(-0.157341f, -0.403153f));
			fpath.SetPoint(258, new Vector2(-0.17173f, -0.401765f));
			fpath.SetPoint(259, new Vector2(-0.181358f, -0.397935f));
			fpath.SetPoint(260, new Vector2(-0.187744f, -0.391324f));
			fpath.SetPoint(261, new Vector2(-0.192406f, -0.381594f));
			fpath.SetPoint(262, new Vector2(-0.208387f, -0.336562f));
			fpath.SetPoint(263, new Vector2(-0.220183f, -0.290616f));
			fpath.SetPoint(264, new Vector2(-0.224f, -0.271868f));
			fpath.SetPoint(265, new Vector2(-0.226623f, -0.247901f));
			fpath.SetPoint(266, new Vector2(-0.225921f, -0.239866f));
			fpath.SetPoint(267, new Vector2(-0.223138f, -0.234222f));
			fpath.SetPoint(268, new Vector2(-0.218705f, -0.230764f));
			fpath.SetPoint(269, new Vector2(-0.213057f, -0.229284f));
			fpath.SetPoint(270, new Vector2(-0.199847f, -0.231426f));
			fpath.SetPoint(271, new Vector2(-0.186974f, -0.238989f));
			fpath.SetPoint(272, new Vector2(-0.171632f, -0.248421f));
			fpath.SetPoint(273, new Vector2(-0.162832f, -0.25194f));
			fpath.SetPoint(274, new Vector2(-0.155559f, -0.253164f));
			fpath.SetPoint(275, new Vector2(-0.190925f, -0.225526f));
			fpath.SetPoint(276, new Vector2(-0.223404f, -0.195392f));
			fpath.SetPoint(277, new Vector2(-0.252837f, -0.162922f));
			fpath.SetPoint(278, new Vector2(-0.279068f, -0.12828f));
			fpath.SetPoint(279, new Vector2(-0.301938f, -0.091629f));
			fpath.SetPoint(280, new Vector2(-0.321289f, -0.05313f));
			fpath.SetPoint(281, new Vector2(-0.336964f, -0.012947f));
			fpath.SetPoint(282, new Vector2(-0.348804f, 0.028757f));
			fpath.SetPoint(283, new Vector2(-0.357381f, 0.074173f));
			fpath.SetPoint(284, new Vector2(-0.361671f, 0.120236f));
			fpath.SetPoint(285, new Vector2(-0.360926f, 0.166396f));
			fpath.SetPoint(286, new Vector2(-0.354395f, 0.212104f));
			fpath.SetPoint(287, new Vector2(-0.341766f, 0.25653f));
			fpath.SetPoint(288, new Vector2(-0.323281f, 0.299293f));
			fpath.SetPoint(289, new Vector2(-0.299223f, 0.339544f));
			fpath.SetPoint(290, new Vector2(-0.269879f, 0.376437f));
			fpath.SetPoint(291, new Vector2(-0.269571f, 0.376745f));
			fpath.SetPoint(292, new Vector2(-0.269528f, 0.376788f));
			fpath.SetPoint(293, new Vector2(-0.235452f, 0.413172f));
			fpath.SetPoint(294, new Vector2(-0.221918f, 0.42475f));
			fpath.SetPoint(295, new Vector2(-0.210077f, 0.43279f));
			fpath.SetPoint(296, new Vector2(-0.199446f, 0.437945f));
			fpath.SetPoint(297, new Vector2(-0.189542f, 0.440868f));
			fpath.SetPoint(298, new Vector2(-0.169987f, 0.442632f));
			for (int i = 0; i < fpath.count; i++)
			{
				fpath.SetPoint(i, fpath.GetPoint(i) * 10f);
			}
			this.dpcGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.dpcGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size / 10f,
			color = fillColor
		};
	}

	// Token: 0x0600182E RID: 6190 RVA: 0x000A03E5 File Offset: 0x0009E5E5
	public FInstancedGeoSprite GetMotorwaysPin(float size, Color32 color)
	{
		return new FInstancedGeoSprite(this.motorwaysPinGeo, Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = color
		};
	}

	// Token: 0x0600182F RID: 6191 RVA: 0x000A0414 File Offset: 0x0009E614
	public FInstancedGeoSprite GetEmail(float size, Color32 fillColor, int layer = 1)
	{
		if (this.emailGeo == null)
		{
			FPath fpath = new FPath(5, true);
			fpath.SetPoint(0, new Vector2(5E-06f, -0.061301f));
			fpath.SetPoint(1, new Vector2(0.350128f, 0.193865f));
			fpath.SetPoint(2, new Vector2(0.350128f, -0.233389f));
			fpath.SetPoint(3, new Vector2(-0.35012f, -0.233389f));
			fpath.SetPoint(4, new Vector2(-0.35012f, 0.193865f));
			this.emailGeo = fpath.Fill(FFillType.Concave, null, true);
			fpath.SetPoint(0, new Vector2(-0.330814f, 0.233399f));
			fpath.SetPoint(1, new Vector2(0.330817f, 0.233399f));
			fpath.SetPoint(2, new Vector2(0.330817f, 0.221531f));
			fpath.SetPoint(3, new Vector2(0f, -0.018316f));
			fpath.SetPoint(4, new Vector2(-0.330816f, 0.221531f));
			this.emailGeo.AddGeo(fpath.Fill(FFillType.TriangleFanMidpoint, null, true));
		}
		return new FInstancedGeoSprite(this.emailGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001830 RID: 6192 RVA: 0x000A0570 File Offset: 0x0009E770
	public FInstancedGeoSprite GetTwitter(float size, Color32 fillColor, int layer = 1)
	{
		if (this.twitterGeo == null)
		{
			FPath fpath = new FPath(78, true);
			fpath.SetPoint(0, new Vector2(0.330933f, 0.183914f));
			fpath.SetPoint(1, new Vector2(0.290974f, 0.149738f));
			fpath.SetPoint(2, new Vector2(0.291479f, 0.130126f));
			fpath.SetPoint(3, new Vector2(0.280445f, 0.035148f));
			fpath.SetPoint(4, new Vector2(0.262186f, -0.024676f));
			fpath.SetPoint(5, new Vector2(0.233998f, -0.084839f));
			fpath.SetPoint(6, new Vector2(0.198735f, -0.138284f));
			fpath.SetPoint(7, new Vector2(0.169784f, -0.172133f));
			fpath.SetPoint(8, new Vector2(0.125719f, -0.21234f));
			fpath.SetPoint(9, new Vector2(0.083187f, -0.241675f));
			fpath.SetPoint(10, new Vector2(0.03095f, -0.268032f));
			fpath.SetPoint(11, new Vector2(-0.026307f, -0.287104f));
			fpath.SetPoint(12, new Vector2(-0.082453f, -0.297523f));
			fpath.SetPoint(13, new Vector2(-0.139522f, -0.300876f));
			fpath.SetPoint(14, new Vector2(-0.199089f, -0.296765f));
			fpath.SetPoint(15, new Vector2(-0.269128f, -0.280922f));
			fpath.SetPoint(16, new Vector2(-0.323142f, -0.259684f));
			fpath.SetPoint(17, new Vector2(-0.371728f, -0.232718f));
			fpath.SetPoint(18, new Vector2(-0.349049f, -0.234501f));
			fpath.SetPoint(19, new Vector2(-0.305895f, -0.233373f));
			fpath.SetPoint(20, new Vector2(-0.264068f, -0.226395f));
			fpath.SetPoint(21, new Vector2(-0.220782f, -0.212528f));
			fpath.SetPoint(22, new Vector2(-0.178147f, -0.191205f));
			fpath.SetPoint(23, new Vector2(-0.14746f, -0.170052f));
			fpath.SetPoint(24, new Vector2(-0.177057f, -0.166258f));
			fpath.SetPoint(25, new Vector2(-0.2128f, -0.153554f));
			fpath.SetPoint(26, new Vector2(-0.245509f, -0.131049f));
			fpath.SetPoint(27, new Vector2(-0.273013f, -0.098216f));
			fpath.SetPoint(28, new Vector2(-0.288944f, -0.064839f));
			fpath.SetPoint(29, new Vector2(-0.272389f, -0.067165f));
			fpath.SetPoint(30, new Vector2(-0.243314f, -0.066688f));
			fpath.SetPoint(31, new Vector2(-0.220509f, -0.062347f));
			fpath.SetPoint(32, new Vector2(-0.232375f, -0.059454f));
			fpath.SetPoint(33, new Vector2(-0.26557f, -0.045425f));
			fpath.SetPoint(34, new Vector2(-0.292054f, -0.026217f));
			fpath.SetPoint(35, new Vector2(-0.316914f, 0.002683f));
			fpath.SetPoint(36, new Vector2(-0.334014f, 0.037524f));
			fpath.SetPoint(37, new Vector2(-0.341577f, 0.074655f));
			fpath.SetPoint(38, new Vector2(-0.342011f, 0.088089f));
			fpath.SetPoint(39, new Vector2(-0.32848f, 0.081427f));
			fpath.SetPoint(40, new Vector2(-0.301937f, 0.072756f));
			fpath.SetPoint(41, new Vector2(-0.286548f, 0.070088f));
			fpath.SetPoint(42, new Vector2(-0.273392f, 0.069077f));
			fpath.SetPoint(43, new Vector2(-0.300431f, 0.092157f));
			fpath.SetPoint(44, new Vector2(-0.322413f, 0.122771f));
			fpath.SetPoint(45, new Vector2(-0.335944f, 0.15707f));
			fpath.SetPoint(46, new Vector2(-0.340765f, 0.195147f));
			fpath.SetPoint(47, new Vector2(-0.336913f, 0.229314f));
			fpath.SetPoint(48, new Vector2(-0.329015f, 0.25381f));
			fpath.SetPoint(49, new Vector2(-0.320276f, 0.271288f));
			fpath.SetPoint(50, new Vector2(-0.280039f, 0.228264f));
			fpath.SetPoint(51, new Vector2(-0.238793f, 0.19428f));
			fpath.SetPoint(52, new Vector2(-0.205154f, 0.172205f));
			fpath.SetPoint(53, new Vector2(-0.162083f, 0.14991f));
			fpath.SetPoint(54, new Vector2(-0.121723f, 0.134231f));
			fpath.SetPoint(55, new Vector2(-0.078963f, 0.122488f));
			fpath.SetPoint(56, new Vector2(-0.047705f, 0.116828f));
			fpath.SetPoint(57, new Vector2(-0.008055f, 0.113006f));
			fpath.SetPoint(58, new Vector2(-0.011978f, 0.147524f));
			fpath.SetPoint(59, new Vector2(-0.008575f, 0.17958f));
			fpath.SetPoint(60, new Vector2(0.000485f, 0.207762f));
			fpath.SetPoint(61, new Vector2(0.016339f, 0.235695f));
			fpath.SetPoint(62, new Vector2(0.036641f, 0.258687f));
			fpath.SetPoint(63, new Vector2(0.059559f, 0.276177f));
			fpath.SetPoint(64, new Vector2(0.097203f, 0.292985f));
			fpath.SetPoint(65, new Vector2(0.139518f, 0.298974f));
			fpath.SetPoint(66, new Vector2(0.172715f, 0.295336f));
			fpath.SetPoint(67, new Vector2(0.19643f, 0.28795f));
			fpath.SetPoint(68, new Vector2(0.22204f, 0.2746f));
			fpath.SetPoint(69, new Vector2(0.250084f, 0.251121f));
			fpath.SetPoint(70, new Vector2(0.282265f, 0.25933f));
			fpath.SetPoint(71, new Vector2(0.310962f, 0.269952f));
			fpath.SetPoint(72, new Vector2(0.346345f, 0.2879f));
			fpath.SetPoint(73, new Vector2(0.329876f, 0.252888f));
			fpath.SetPoint(74, new Vector2(0.311711f, 0.229706f));
			fpath.SetPoint(75, new Vector2(0.279757f, 0.204145f));
			fpath.SetPoint(76, new Vector2(0.326487f, 0.213467f));
			fpath.SetPoint(77, new Vector2(0.366742f, 0.228003f));
			this.twitterGeo = fpath.Fill(FFillType.Concave, null, true);
		}
		return new FInstancedGeoSprite(this.twitterGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001831 RID: 6193 RVA: 0x000A0CCC File Offset: 0x0009EECC
	public FInstancedGeoSprite GetForum(float size, Color32 fillColor, int layer = 1)
	{
		if (this.forumGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.009073f, 0.309875f));
			fpath.AddPoint(new Vector2(0.070991f, 0.303688f));
			fpath.AddPoint(new Vector2(0.128663f, 0.285944f));
			fpath.AddPoint(new Vector2(0.180853f, 0.257867f));
			fpath.AddPoint(new Vector2(0.226325f, 0.220683f));
			fpath.AddPoint(new Vector2(0.263843f, 0.175617f));
			fpath.AddPoint(new Vector2(0.292172f, 0.123893f));
			fpath.AddPoint(new Vector2(0.310076f, 0.066736f));
			fpath.AddPoint(new Vector2(0.316318f, 0.005372f));
			fpath.AddPoint(new Vector2(0.310076f, -0.055993f));
			fpath.AddPoint(new Vector2(0.292172f, -0.113149f));
			fpath.AddPoint(new Vector2(0.263843f, -0.16487f));
			fpath.AddPoint(new Vector2(0.226325f, -0.209933f));
			fpath.AddPoint(new Vector2(0.180853f, -0.247113f));
			fpath.AddPoint(new Vector2(0.128663f, -0.275187f));
			fpath.AddPoint(new Vector2(0.070991f, -0.292928f));
			fpath.AddPoint(new Vector2(0.009073f, -0.299114f));
			fpath.AddPoint(new Vector2(-0.024177f, -0.29734f));
			fpath.AddPoint(new Vector2(-0.056389f, -0.292148f));
			fpath.AddPoint(new Vector2(-0.087386f, -0.283737f));
			fpath.AddPoint(new Vector2(-0.116995f, -0.272306f));
			fpath.AddPoint(new Vector2(-0.316664f, -0.317053f));
			fpath.AddPoint(new Vector2(-0.261106f, -0.139759f));
			fpath.AddPoint(new Vector2(-0.276874f, -0.10627f));
			fpath.AddPoint(new Vector2(-0.288511f, -0.07072f));
			fpath.AddPoint(new Vector2(-0.295715f, -0.033408f));
			fpath.AddPoint(new Vector2(-0.298184f, 0.005372f));
			fpath.AddPoint(new Vector2(-0.291942f, 0.066736f));
			fpath.AddPoint(new Vector2(-0.274038f, 0.123893f));
			fpath.AddPoint(new Vector2(-0.24571f, 0.175617f));
			fpath.AddPoint(new Vector2(-0.208191f, 0.220683f));
			fpath.AddPoint(new Vector2(-0.162718f, 0.257867f));
			fpath.AddPoint(new Vector2(-0.110526f, 0.285944f));
			fpath.AddPoint(new Vector2(-0.05285f, 0.303688f));
			this.forumGeo = fpath.Fill(FFillType.Concave, null, true);
			this.forumGeo.Build();
		}
		return new FInstancedGeoSprite(this.forumGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001832 RID: 6194 RVA: 0x000A1004 File Offset: 0x0009F204
	public FInstancedGeoSprite GetStationChange(float size, Color32 fillColor, int layer = 1)
	{
		if (this.stationChangeGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.159143f, 0.182606f));
			fpath.AddPoint(new Vector2(0.449848f, 0.121262f));
			fpath.AddPoint(new Vector2(0.266158f, -0.114198f));
			fpath.AddPoint(new Vector2(0.292779f, -0.414751f));
			fpath.AddPoint(new Vector2(0.014189f, -0.303254f));
			fpath.AddPoint(new Vector2(-0.260523f, -0.421232f));
			fpath.AddPoint(new Vector2(-0.246853f, -0.124568f));
			fpath.AddPoint(new Vector2(-0.442219f, 0.103116f));
			fpath.AddPoint(new Vector2(-0.15281f, 0.180014f));
			fpath.AddPoint(new Vector2(0.00023f, 0.436527f));
			this.stationChangeGeo = fpath.Fill(FFillType.Concave, null, true);
			this.stationChangeGeo.Build();
		}
		return new FInstancedGeoSprite(this.stationChangeGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard)
		{
			scale = size,
			color = fillColor
		};
	}

	// Token: 0x06001833 RID: 6195 RVA: 0x000A1144 File Offset: 0x0009F344
	public FContainer GetPassengerLevel(float size, Color32 fillColor, int layer = 1, int numSolidPassengers = 3)
	{
		if (this.passengerLevelGeo[0] == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.099775f, -0.136302f));
			fpath.AddPoint(new Vector2(-0.132306f, -0.163173f));
			fpath.AddPoint(new Vector2(-0.169714f, -0.182693f));
			fpath.AddPoint(new Vector2(-0.210362f, -0.194008f));
			fpath.AddPoint(new Vector2(-0.252474f, -0.196626f));
			fpath.AddPoint(new Vector2(-0.294211f, -0.19043f));
			fpath.AddPoint(new Vector2(-0.333747f, -0.175692f));
			fpath.AddPoint(new Vector2(-0.369355f, -0.153056f));
			fpath.AddPoint(new Vector2(-0.399479f, -0.123512f));
			fpath.AddPoint(new Vector2(-0.422802f, -0.08835f));
			fpath.AddPoint(new Vector2(-0.438305f, -0.049107f));
			fpath.AddPoint(new Vector2(-0.44531f, -0.007499f));
			fpath.AddPoint(new Vector2(-0.443511f, 0.034657f));
			fpath.AddPoint(new Vector2(-0.432986f, 0.075517f));
			fpath.AddPoint(new Vector2(-0.414196f, 0.113296f));
			fpath.AddPoint(new Vector2(-0.387963f, 0.146343f));
			fpath.AddPoint(new Vector2(-0.355431f, 0.173214f));
			fpath.AddPoint(new Vector2(-0.318024f, 0.192733f));
			fpath.AddPoint(new Vector2(-0.277376f, 0.204049f));
			fpath.AddPoint(new Vector2(-0.235263f, 0.206667f));
			fpath.AddPoint(new Vector2(-0.193527f, 0.200471f));
			fpath.AddPoint(new Vector2(-0.15399f, 0.185733f));
			fpath.AddPoint(new Vector2(-0.118382f, 0.163097f));
			fpath.AddPoint(new Vector2(-0.088258f, 0.133553f));
			fpath.AddPoint(new Vector2(-0.064935f, 0.098391f));
			fpath.AddPoint(new Vector2(-0.049433f, 0.059148f));
			fpath.AddPoint(new Vector2(-0.042428f, 0.01754f));
			fpath.AddPoint(new Vector2(-0.044227f, -0.024616f));
			fpath.AddPoint(new Vector2(-0.054751f, -0.065476f));
			fpath.AddPoint(new Vector2(-0.073541f, -0.103255f));
			this.passengerLevelGeo[0] = fpath.Fill(FFillType.TriangleFan, null, true);
			this.passengerLevelGeo[0].Build();
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.031093f, -0.133379f));
			fpath.AddPoint(new Vector2(-0.007717f, -0.086378f));
			fpath.AddPoint(new Vector2(0.005376f, -0.035544f));
			fpath.AddPoint(new Vector2(0.007615f, 0.016901f));
			fpath.AddPoint(new Vector2(-0.0011f, 0.068665f));
			fpath.AddPoint(new Vector2(-0.020387f, 0.117487f));
			fpath.AddPoint(new Vector2(-0.027165f, 0.127706f));
			fpath.AddPoint(new Vector2(0.012946f, 0.1961f));
			fpath.AddPoint(new Vector2(0.230169f, -0.182983f));
			fpath.AddPoint(new Vector2(-0.076238f, -0.184824f));
			fpath.AddPoint(new Vector2(-0.06373f, -0.174492f));
			this.passengerLevelGeo[1] = fpath.Fill(FFillType.Concave, null, true);
			this.passengerLevelGeo[1].Build();
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.246664f, 0.221795f));
			fpath.AddPoint(new Vector2(0.457686f, 0.067704f));
			fpath.AddPoint(new Vector2(0.379805f, -0.187349f));
			fpath.AddPoint(new Vector2(0.286247f, -0.187349f));
			fpath.AddPoint(new Vector2(0.113876f, 0.128245f));
			this.passengerLevelGeo[2] = fpath.Fill(FFillType.TriangleFan, null, true);
			this.passengerLevelGeo[2].Build();
		}
		Color32 color = fillColor;
		color.a = 128;
		FContainer fcontainer = new FContainer();
		for (int i = 0; i < 3; i++)
		{
			fcontainer.AddChild(new FInstancedGeoSprite(this.passengerLevelGeo[i], Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard)
			{
				scale = size,
				color = ((numSolidPassengers > i) ? fillColor : color)
			});
		}
		return fcontainer;
	}

	// Token: 0x06001834 RID: 6196 RVA: 0x000A1612 File Offset: 0x0009F812
	public FGeoSprite GetErrorCircle(Theme theme)
	{
		return new FGeoSprite(this.errorGeo[0], Main.Instance.Scene.LineErrorCirclePartitionId, 0, null, -1, null)
		{
			color = global::UI.Constants.ERROR_RED.GetColor(theme)
		};
	}

	// Token: 0x06001835 RID: 6197 RVA: 0x000A1645 File Offset: 0x0009F845
	public FGeoSprite GetErrorBar(Theme theme)
	{
		return new FGeoSprite(this.errorGeo[1], Main.Instance.Scene.LineErrorBarPartitionId, 0, null, -1, null)
		{
			color = global::UI.Constants.ERROR_RED.GetColor(theme)
		};
	}

	// Token: 0x1700068B RID: 1675
	// (get) Token: 0x06001836 RID: 6198 RVA: 0x000A1678 File Offset: 0x0009F878
	public FGeo UnitCircleTiny
	{
		get
		{
			if (this.unitCircleTiny == null)
			{
				FPath fpath = new FPath(true);
				fpath.AddCircle(Vector2.zero, 1f, 0.5f);
				this.unitCircleTiny = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
				this.unitCircleTiny.Build();
			}
			return this.unitCircleTiny;
		}
	}

	// Token: 0x1700068C RID: 1676
	// (get) Token: 0x06001837 RID: 6199 RVA: 0x000A16D4 File Offset: 0x0009F8D4
	public FGeo UnitCircleSmall
	{
		get
		{
			if (this.unitCircleSmall == null)
			{
				FPath fpath = new FPath(true);
				fpath.AddCircle(Vector2.zero, 1f, 1f);
				this.unitCircleSmall = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
				this.unitCircleSmall.Build();
			}
			return this.unitCircleSmall;
		}
	}

	// Token: 0x1700068D RID: 1677
	// (get) Token: 0x06001838 RID: 6200 RVA: 0x000A1730 File Offset: 0x0009F930
	public FGeo UnitCircle
	{
		get
		{
			if (this.unitCircle == null)
			{
				FPath fpath = new FPath(true);
				fpath.AddCircle(Vector2.zero, 1f, 2f);
				this.unitCircle = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
				this.unitCircle.Build();
			}
			return this.unitCircle;
		}
	}

	// Token: 0x1700068E RID: 1678
	// (get) Token: 0x06001839 RID: 6201 RVA: 0x000A178C File Offset: 0x0009F98C
	public FGeo UnitCircleLarge
	{
		get
		{
			if (this.unitCircleLarge == null)
			{
				FPath fpath = new FPath(true);
				fpath.AddCircle(Vector2.zero, 1f, 3f);
				this.unitCircleLarge = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
				this.unitCircleLarge.Build();
			}
			return this.unitCircleLarge;
		}
	}

	// Token: 0x1700068F RID: 1679
	// (get) Token: 0x0600183A RID: 6202 RVA: 0x000A17E8 File Offset: 0x0009F9E8
	public FGeo UnitRing
	{
		get
		{
			if (this.unitRing == null)
			{
				FPath fpath = new FPath(true);
				fpath.AddCircle(Vector2.zero, 1f, 3f);
				this.unitRing = fpath.Stroke(new FSolidBrush(0.05f, -1f, -1f), FStrokePosition.INNER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
				this.unitRing.Build();
			}
			return this.unitRing;
		}
	}

	// Token: 0x17000690 RID: 1680
	// (get) Token: 0x0600183B RID: 6203 RVA: 0x000A185C File Offset: 0x0009FA5C
	public FGeo UnitSquare
	{
		get
		{
			if (this.unitSquare == null)
			{
				FPath fpath = new FPath(4, true);
				fpath.SetPoint(0, new Vector2(-1f, -1f));
				fpath.SetPoint(1, new Vector2(-1f, 1f));
				fpath.SetPoint(2, new Vector2(1f, 1f));
				fpath.SetPoint(3, new Vector2(1f, -1f));
				this.unitSquare = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
				this.unitSquare.Build();
			}
			return this.unitSquare;
		}
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x000A18FC File Offset: 0x0009FAFC
	public void HandleResolutionChanged()
	{
		this.BuildReferenceGeometry();
	}

	// Token: 0x17000691 RID: 1681
	// (get) Token: 0x0600183D RID: 6205 RVA: 0x000A1904 File Offset: 0x0009FB04
	public static GeoFactory Instance
	{
		get
		{
			if (GeoFactory.instance == null)
			{
				GeoFactory.instance = new GeoFactory();
			}
			return GeoFactory.instance;
		}
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x000A191C File Offset: 0x0009FB1C
	private GeoFactory()
	{
		BinaryReader binaryReader;
		if (Application.platform == RuntimePlatform.Android)
		{
			IntPtr androidAssetManager = NativeExtensions.GetAndroidAssetManager();
			int num = NativeExtensions.readAsset("Icons/icons.bytes", androidAssetManager, IntPtr.Zero, 0);
			byte[] array = new byte[num];
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			NativeExtensions.readAsset("Icons/icons.bytes", androidAssetManager, gchandle.AddrOfPinnedObject(), num);
			gchandle.Free();
			binaryReader = new BinaryReader(new MemoryStream(array));
		}
		else
		{
			binaryReader = new BinaryReader(File.OpenRead(Application.streamingAssetsPath + "/Icons/icons.bytes"));
		}
		for (int i = 0; i < 10; i++)
		{
			this.assetIconGeos[i] = this.BuildAssetIconGeo((AssetType)i, binaryReader);
		}
		this.cameraGeo = FGeo.FromStream(binaryReader);
		this.globeGeo = FGeo.FromStream(binaryReader);
		this.audioOffGeo = FGeo.FromStream(binaryReader);
		this.teaGeo = FGeo.FromStream(binaryReader);
		this.gifGeo = FGeo.FromStream(binaryReader);
		this.photoFrameGeo = FGeo.FromStream(binaryReader);
		this.motorwaysPinGeo = FGeo.FromStream(binaryReader);
		this.padlockGeo[0] = this.BuildPadlockGeo(false, 0.7f);
		this.padlockGeo[1] = this.BuildPadlockGeo(true, 0.7f);
		FPath fpath = new FPath(true);
		fpath.AddCircle(Vector2.zero, 37f, 2f);
		this.errorGeo[0] = fpath.Stroke(new FSolidBrush(12.25f, -1f, -1f), FStrokePosition.INNER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
		this.errorGeo[0].Build();
		fpath = new FPath(true);
		float num2 = 0.12f;
		fpath.AddArc(Vector2.zero, 37f, 3.1415927f * (0.25f + num2 * 0.5f), -num2 * 3.1415927f, false, 1f);
		fpath.AddArc(Vector2.zero, 37f, 3.1415927f * (1.25f + num2 * 0.5f), -num2 * 3.1415927f, false, 1f);
		this.errorGeo[1] = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
		this.errorGeo[1].Build();
		this.mouseSprite = this.BuildMouse();
		this.vcrIconGeo[0] = this.BuildVCRIcon(VCRButtonType.PAUSE);
		this.vcrIconGeo[1] = this.BuildVCRIcon(VCRButtonType.PLAY);
		this.vcrIconGeo[2] = this.BuildVCRIcon(VCRButtonType.FAST_FORWARD);
		this.vcrIconGeo[3] = this.BuildVCRIcon(VCRButtonType.SKIP_NEXT);
		this.vcrIconGeo[4] = this.BuildVCRIcon(VCRButtonType.SKIP_PREVIOUS);
		this.BuildReferenceGeometry();
	}

	// Token: 0x0600183F RID: 6207 RVA: 0x000A1C0C File Offset: 0x0009FE0C
	private void BuildReferenceGeometry()
	{
		this.unitCirclePath = new FPath(true);
		this.unitCirclePath.AddArc(Vector2.zero, 1f, 1.5707964f, -6.2831855f, true, 1f);
	}

	// Token: 0x06001840 RID: 6208 RVA: 0x000A1C40 File Offset: 0x0009FE40
	private FPath BuildStationPath(StationType type, float size, bool isPeep = false)
	{
		float num = (isPeep ? 0.5f : 1f);
		if (type <= StationType.EGG)
		{
			if (type <= StationType.CROSS)
			{
				switch (type)
				{
				case StationType.CIRCLE:
				{
					int num2 = Mathf.CeilToInt((float)global::Constants.CIRCLE_RESOLUTION * num);
					size *= 1.1f;
					FPath fpath = new FPath(num2, true);
					for (int i = 0; i < num2; i++)
					{
						float num3 = (float)i / (float)num2 * 3.1415927f * 2f;
						fpath.SetPoint(i, new Vector2(Mathf.Sin(num3) * size * 0.5f, Mathf.Cos(num3) * size * 0.5f));
					}
					return fpath;
				}
				case StationType.TRIANGLE:
				{
					FPath fpath = new FPath(3, true);
					float num4 = size;
					if (isPeep)
					{
						float num5 = 2f * num4 / Mathf.Sqrt(3f);
						fpath.SetPoint(0, new Vector2(0f, num4 * 0.5f));
						fpath.SetPoint(1, new Vector2(num5 * 0.5f, num4 * -0.5f));
						fpath.SetPoint(2, new Vector2(-num5 * 0.5f, num4 * -0.5f));
						return fpath;
					}
					fpath.SetPoint(0, new Vector2(0f, num4 * 0.67f));
					fpath.SetPoint(1, new Vector2(size * 1.37f * 0.5f, num4 * -0.5f));
					fpath.SetPoint(2, new Vector2(-size * 1.37f * 0.5f, num4 * -0.5f));
					return fpath;
				}
				case StationType.REPLACEABLE:
					break;
				case StationType.SQUARE:
				{
					FPath fpath = new FPath(4, true);
					size *= 0.5f;
					fpath.SetPoint(0, new Vector2(-size, -size));
					fpath.SetPoint(1, new Vector2(-size, size));
					fpath.SetPoint(2, new Vector2(size, size));
					fpath.SetPoint(3, new Vector2(size, -size));
					return fpath;
				}
				default:
					if (type == StationType.CROSS)
					{
						FPath fpath = new FPath(12, true);
						size *= (isPeep ? 1.05f : 1.133f);
						float num6 = -0.21f * size;
						float num7 = -num6;
						fpath.SetPoint(0, new Vector2(num6, size * 0.5f));
						fpath.SetPoint(1, new Vector2(num7, size * 0.5f));
						fpath.SetPoint(2, new Vector2(num7, num7));
						fpath.SetPoint(3, new Vector2(size * 0.5f, num7));
						fpath.SetPoint(4, new Vector2(size * 0.5f, num6));
						fpath.SetPoint(5, new Vector2(num7, num6));
						fpath.SetPoint(6, new Vector2(num7, -size * 0.5f));
						fpath.SetPoint(7, new Vector2(num6, -size * 0.5f));
						fpath.SetPoint(8, new Vector2(num6, num6));
						fpath.SetPoint(9, new Vector2(-size * 0.5f, num6));
						fpath.SetPoint(10, new Vector2(-size * 0.5f, num7));
						fpath.SetPoint(11, new Vector2(num6, num7));
						return fpath;
					}
					break;
				}
			}
			else
			{
				if (type == StationType.DIAMOND)
				{
					FPath fpath = new FPath(4, true);
					size *= (isPeep ? 1.1f : 1.27f);
					fpath.SetPoint(0, new Vector2(-size * 0.5f, 0f));
					fpath.SetPoint(1, new Vector2(0f, size * 0.5f));
					fpath.SetPoint(2, new Vector2(size * 0.5f, 0f));
					fpath.SetPoint(3, new Vector2(0f, -size * 0.5f));
					return fpath;
				}
				if (type == StationType.EGG)
				{
					FPath fpath = new FPath(32, true);
					fpath.SetPoint(0, new Vector2(0.277988f * size, 0.538848f * size));
					fpath.SetPoint(1, new Vector2(0.388516f * size, 0.528262f * size));
					fpath.SetPoint(2, new Vector2(0.5f * size, 0.5f * size));
					fpath.SetPoint(3, new Vector2(0.528262f * size, 0.388516f * size));
					fpath.SetPoint(4, new Vector2(0.538848f * size, 0.277988f * size));
					fpath.SetPoint(5, new Vector2(0.532969f * size, 0.169629f * size));
					fpath.SetPoint(6, new Vector2(0.511797f * size, 0.064609f * size));
					fpath.SetPoint(7, new Vector2(0.476524f * size, -0.035879f * size));
					fpath.SetPoint(8, new Vector2(0.428359f * size, -0.130605f * size));
					fpath.SetPoint(9, new Vector2(0.368496f * size, -0.218438f * size));
					fpath.SetPoint(10, new Vector2(0.298125f * size, -0.298125f * size));
					fpath.SetPoint(11, new Vector2(0.218438f * size, -0.368496f * size));
					fpath.SetPoint(12, new Vector2(0.130606f * size, -0.428359f * size));
					fpath.SetPoint(13, new Vector2(0.035879f * size, -0.476523f * size));
					fpath.SetPoint(14, new Vector2(-0.064609f * size, -0.511797f * size));
					fpath.SetPoint(15, new Vector2(-0.169629f * size, -0.532969f * size));
					fpath.SetPoint(16, new Vector2(-0.278008f * size, -0.538848f * size));
					fpath.SetPoint(17, new Vector2(-0.388516f * size, -0.528262f * size));
					fpath.SetPoint(18, new Vector2(-0.5f * size, -0.5f * size));
					fpath.SetPoint(19, new Vector2(-0.528262f * size, -0.388516f * size));
					fpath.SetPoint(20, new Vector2(-0.538867f * size, -0.277988f * size));
					fpath.SetPoint(21, new Vector2(-0.532969f * size, -0.169629f * size));
					fpath.SetPoint(22, new Vector2(-0.511797f * size, -0.064609f * size));
					fpath.SetPoint(23, new Vector2(-0.476523f * size, 0.035879f * size));
					fpath.SetPoint(24, new Vector2(-0.428379f * size, 0.130605f * size));
					fpath.SetPoint(25, new Vector2(-0.368496f * size, 0.218438f * size));
					fpath.SetPoint(26, new Vector2(-0.298125f * size, 0.298125f * size));
					fpath.SetPoint(27, new Vector2(-0.218437f * size, 0.368496f * size));
					fpath.SetPoint(28, new Vector2(-0.130625f * size, 0.428359f * size));
					fpath.SetPoint(29, new Vector2(-0.035879f * size, 0.476523f * size));
					fpath.SetPoint(30, new Vector2(0.064609f * size, 0.511797f * size));
					fpath.SetPoint(31, new Vector2(0.169629f * size, 0.532969f * size));
					return fpath;
				}
			}
		}
		else if (type <= StationType.PENTAGON)
		{
			if (type == StationType.GEM)
			{
				FPath fpath = new FPath(5, true);
				fpath.SetPoint(4, new Vector2(0f, -size * 0.48f));
				fpath.SetPoint(3, new Vector2(size * 0.68f, -size * -0.25f));
				fpath.SetPoint(2, new Vector2(size * 0.38f, -size * -0.48f));
				fpath.SetPoint(1, new Vector2(size * -0.38f, -size * -0.48f));
				fpath.SetPoint(0, new Vector2(size * -0.68f, -size * -0.25f));
				return fpath;
			}
			if (type == StationType.PENTAGON)
			{
				FPath fpath = new FPath(5, true);
				if (isPeep)
				{
					float num8 = size * 1.05f;
					float num9 = size * 1.05f;
					float num10 = size * -0.025f;
					fpath = new FPath(5, true);
					fpath.SetPoint(0, new Vector2(0f, num9 * 0.5f - num10));
					fpath.SetPoint(1, new Vector2(num8 * 0.53f, num9 * 0.11f - num10));
					fpath.SetPoint(2, new Vector2(num8 * 0.32f, -num9 * 0.5f - num10));
					fpath.SetPoint(3, new Vector2(-num8 * 0.32f, -num9 * 0.5f - num10));
					fpath.SetPoint(4, new Vector2(-num8 * 0.53f, num9 * 0.11f - num10));
					return fpath;
				}
				fpath.SetPoint(0, new Vector2(0f, size * 0.6f));
				fpath.SetPoint(1, new Vector2(size * 0.56f, size * 0.2f));
				fpath.SetPoint(2, new Vector2(size * 0.37f, -size * 0.5f));
				fpath.SetPoint(3, new Vector2(-size * 0.37f, -size * 0.5f));
				fpath.SetPoint(4, new Vector2(-size * 0.56f, size * 0.2f));
				return fpath;
			}
		}
		else if (type != StationType.STAR)
		{
			if (type == StationType.WEDGE)
			{
				FPath fpath = new FPath(true);
				if (isPeep)
				{
					size *= 0.95f;
					float num11 = -0.1f;
					fpath.AddPoint(new Vector2(-0.56554f, -0.034196f + num11) * size);
					fpath.AddPoint(new Vector2(0f, 0.627326f + num11) * size);
					fpath.AddPoint(new Vector2(0.580848f, -0.03506f + num11) * size);
					fpath.AddPoint(new Vector2(0.542502f, -0.140825f + num11) * size);
					fpath.AddPoint(new Vector2(0.490697f, -0.232469f + num11) * size);
					fpath.AddPoint(new Vector2(0.427364f, -0.309994f + num11) * size);
					fpath.AddPoint(new Vector2(0.354438f, -0.373403f + num11) * size);
					fpath.AddPoint(new Vector2(0.273849f, -0.4227f + num11) * size);
					fpath.AddPoint(new Vector2(0.187532f, -0.457885f + num11) * size);
					fpath.AddPoint(new Vector2(0.097419f, -0.478962f + num11) * size);
					fpath.AddPoint(new Vector2(0.005442f, -0.485933f + num11) * size);
					fpath.AddPoint(new Vector2(-0.086466f, -0.4788f + num11) * size);
					fpath.AddPoint(new Vector2(-0.176372f, -0.457567f + num11) * size);
					fpath.AddPoint(new Vector2(-0.262344f, -0.422236f + num11) * size);
					fpath.AddPoint(new Vector2(-0.342448f, -0.372809f + num11) * size);
					fpath.AddPoint(new Vector2(-0.414753f, -0.309289f + num11) * size);
					fpath.AddPoint(new Vector2(-0.477325f, -0.231679f + num11) * size);
					fpath.AddPoint(new Vector2(-0.528231f, -0.13998f + num11) * size);
					return fpath;
				}
				fpath.AddPoint(new Vector2(-0.56554f, -0.034196f) * size);
				fpath.AddPoint(new Vector2(0f, 0.627326f) * size);
				fpath.AddPoint(new Vector2(0.580848f, -0.03506f) * size);
				fpath.AddPoint(new Vector2(0.542502f, -0.140825f) * size);
				fpath.AddPoint(new Vector2(0.490697f, -0.232469f) * size);
				fpath.AddPoint(new Vector2(0.427364f, -0.309994f) * size);
				fpath.AddPoint(new Vector2(0.354438f, -0.373403f) * size);
				fpath.AddPoint(new Vector2(0.273849f, -0.4227f) * size);
				fpath.AddPoint(new Vector2(0.187532f, -0.457885f) * size);
				fpath.AddPoint(new Vector2(0.097419f, -0.478962f) * size);
				fpath.AddPoint(new Vector2(0.005442f, -0.485933f) * size);
				fpath.AddPoint(new Vector2(-0.086466f, -0.4788f) * size);
				fpath.AddPoint(new Vector2(-0.176372f, -0.457567f) * size);
				fpath.AddPoint(new Vector2(-0.262344f, -0.422236f) * size);
				fpath.AddPoint(new Vector2(-0.342448f, -0.372809f) * size);
				fpath.AddPoint(new Vector2(-0.414753f, -0.309289f) * size);
				fpath.AddPoint(new Vector2(-0.477325f, -0.231679f) * size);
				fpath.AddPoint(new Vector2(-0.528231f, -0.13998f) * size);
				return fpath;
			}
		}
		else
		{
			FPath fpath = new FPath(10, true);
			if (isPeep)
			{
				float num12 = size * 1.075f;
				float num13 = size * 1.075f;
				float num14 = 0.0375f * size;
				fpath = new FPath(10, true);
				fpath.SetPoint(0, new Vector2(0f, 0.52f * num13 + num14));
				fpath.SetPoint(1, new Vector2(0.16f * num12, 0.17f * num13 + num14));
				fpath.SetPoint(2, new Vector2(0.54f * num12, 0.127f * num13 + num14));
				fpath.SetPoint(3, new Vector2(0.265f * num12, -0.12f * num13 + num14));
				fpath.SetPoint(4, new Vector2(0.325f * num12, -0.52f * num13 + num14));
				fpath.SetPoint(5, new Vector2(0f, -0.32f * num13 + num14));
				fpath.SetPoint(6, new Vector2(-0.325f * num12, -0.52f * num13 + num14));
				fpath.SetPoint(7, new Vector2(-0.265f * num12, -0.12f * num13 + num14));
				fpath.SetPoint(8, new Vector2(-0.54f * num12, 0.127f * num13 + num14));
				fpath.SetPoint(9, new Vector2(-0.16f * num12, 0.17f * num13 + num14));
				return fpath;
			}
			fpath.SetPoint(0, new Vector2(-0.204582f, 0.296432f) * size);
			fpath.SetPoint(1, new Vector2(0.006005f, 0.762774f) * size);
			fpath.SetPoint(2, new Vector2(0.222491f, 0.291755f) * size);
			fpath.SetPoint(3, new Vector2(0.738679f, 0.234578f) * size);
			fpath.SetPoint(4, new Vector2(0.364104f, -0.091878f) * size);
			fpath.SetPoint(5, new Vector2(0.46034f, -0.632587f) * size);
			fpath.SetPoint(6, new Vector2(0.008449f, -0.357198f) * size);
			fpath.SetPoint(7, new Vector2(-0.448329f, -0.631366f) * size);
			fpath.SetPoint(8, new Vector2(-0.346701f, -0.095543f) * size);
			fpath.SetPoint(9, new Vector2(-0.719547f, 0.232851f) * size);
			return fpath;
		}
		return null;
	}

	// Token: 0x06001841 RID: 6209 RVA: 0x000A2C18 File Offset: 0x000A0E18
	private FGeo BuildStationHighlightGeo(StationType type)
	{
		FPath fpath = this.BuildStationPath(type, 36f, false);
		if (fpath == null)
		{
			return null;
		}
		FGeo fgeo = fpath.Stroke(new FSolidBrush(7f, -1f, -1f), FStrokePosition.OUTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
		fgeo.AddGeo(fpath.Stroke(new FSolidBrush(7f, -1f, -1f), FStrokePosition.INNER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
		fgeo.Build();
		return fgeo;
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x000A2C9C File Offset: 0x000A0E9C
	private FGeo BuildAssetIconGeo(AssetType type, BinaryReader reader)
	{
		float num = 0.92f * 2f;
		switch (type)
		{
		case AssetType.Line:
			return FGeo.FromStream(reader);
		case AssetType.Locomotive:
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(-0.02318f, 0.312506f) * num);
			fpath.AddPoint(new Vector2(-0.007344f, 0.303487f) * num);
			fpath.AddPoint(new Vector2(0.003973f, 0.289926f) * num);
			fpath.AddPoint(new Vector2(0.009065f, 0.273634f) * num);
			fpath.AddPoint(new Vector2(0.006238f, 0.256422f) * num);
			fpath.AddPoint(new Vector2(0.001316f, 0.248037f) * num);
			fpath.AddPoint(new Vector2(-0.006222f, 0.240109f) * num);
			fpath.AddPoint(new Vector2(-0.008064f, 0.225013f) * num);
			fpath.AddPoint(new Vector2(-0.0127f, 0.213051f) * num);
			fpath.AddPoint(new Vector2(-0.019803f, 0.203989f) * num);
			fpath.AddPoint(new Vector2(-0.029013f, 0.197606f) * num);
			fpath.AddPoint(new Vector2(-0.039991f, 0.193668f) * num);
			fpath.AddPoint(new Vector2(-0.052409f, 0.191942f) * num);
			fpath.AddPoint(new Vector2(-0.080133f, 0.19425f) * num);
			fpath.AddPoint(new Vector2(-0.091058f, 0.174337f) * num);
			fpath.AddPoint(new Vector2(-0.105127f, 0.163063f) * num);
			fpath.AddPoint(new Vector2(-0.121938f, 0.160025f) * num);
			fpath.AddPoint(new Vector2(-0.141045f, 0.164821f) * num);
			fpath.AddPoint(new Vector2(-0.164642f, 0.127177f) * num);
			fpath.AddPoint(new Vector2(-0.141734f, 0.127177f) * num);
			fpath.AddPoint(new Vector2(-0.141734f, 0.078587f) * num);
			fpath.AddPoint(new Vector2(0.047841f, 0.078587f) * num);
			fpath.AddPoint(new Vector2(0.047841f, 0.188089f) * num);
			fpath.AddPoint(new Vector2(0.296275f, 0.188089f) * num);
			fpath.AddPoint(new Vector2(0.296275f, -0.082237f) * num);
			fpath.AddPoint(new Vector2(0.319543f, -0.082237f) * num);
			fpath.AddPoint(new Vector2(0.319543f, -0.159578f) * num);
			fpath.AddPoint(new Vector2(0.265332f, -0.159578f) * num);
			fpath.AddPoint(new Vector2(0.26078f, -0.176812f) * num);
			fpath.AddPoint(new Vector2(0.254174f, -0.188986f) * num);
			fpath.AddPoint(new Vector2(0.24543f, -0.199583f) * num);
			fpath.AddPoint(new Vector2(0.234833f, -0.208327f) * num);
			fpath.AddPoint(new Vector2(0.222659f, -0.214933f) * num);
			fpath.AddPoint(new Vector2(0.209215f, -0.219114f) * num);
			fpath.AddPoint(new Vector2(0.194786f, -0.220564f) * num);
			fpath.AddPoint(new Vector2(0.180347f, -0.219114f) * num);
			fpath.AddPoint(new Vector2(0.166903f, -0.214933f) * num);
			fpath.AddPoint(new Vector2(0.154729f, -0.208327f) * num);
			fpath.AddPoint(new Vector2(0.144132f, -0.199583f) * num);
			fpath.AddPoint(new Vector2(0.135388f, -0.188986f) * num);
			fpath.AddPoint(new Vector2(0.128782f, -0.176812f) * num);
			fpath.AddPoint(new Vector2(0.12423f, -0.159578f) * num);
			fpath.AddPoint(new Vector2(0.08431f, -0.159578f) * num);
			fpath.AddPoint(new Vector2(0.079748f, -0.176812f) * num);
			fpath.AddPoint(new Vector2(0.073153f, -0.188986f) * num);
			fpath.AddPoint(new Vector2(0.064398f, -0.199583f) * num);
			fpath.AddPoint(new Vector2(0.053801f, -0.208327f) * num);
			fpath.AddPoint(new Vector2(0.041638f, -0.214933f) * num);
			fpath.AddPoint(new Vector2(0.028183f, -0.219114f) * num);
			fpath.AddPoint(new Vector2(0.013754f, -0.220564f) * num);
			fpath.AddPoint(new Vector2(-0.000685f, -0.219114f) * num);
			fpath.AddPoint(new Vector2(-0.014129f, -0.214933f) * num);
			fpath.AddPoint(new Vector2(-0.026293f, -0.208327f) * num);
			fpath.AddPoint(new Vector2(-0.0369f, -0.199583f) * num);
			fpath.AddPoint(new Vector2(-0.045644f, -0.188986f) * num);
			fpath.AddPoint(new Vector2(-0.05225f, -0.176812f) * num);
			fpath.AddPoint(new Vector2(-0.056801f, -0.159578f) * num);
			fpath.AddPoint(new Vector2(-0.096542f, -0.159578f) * num);
			fpath.AddPoint(new Vector2(-0.101093f, -0.176812f) * num);
			fpath.AddPoint(new Vector2(-0.107699f, -0.188986f) * num);
			fpath.AddPoint(new Vector2(-0.116454f, -0.199583f) * num);
			fpath.AddPoint(new Vector2(-0.12705f, -0.208327f) * num);
			fpath.AddPoint(new Vector2(-0.139214f, -0.214933f) * num);
			fpath.AddPoint(new Vector2(-0.152658f, -0.219114f) * num);
			fpath.AddPoint(new Vector2(-0.167097f, -0.220564f) * num);
			fpath.AddPoint(new Vector2(-0.181537f, -0.219114f) * num);
			fpath.AddPoint(new Vector2(-0.194981f, -0.214933f) * num);
			fpath.AddPoint(new Vector2(-0.207144f, -0.208327f) * num);
			fpath.AddPoint(new Vector2(-0.217752f, -0.199583f) * num);
			fpath.AddPoint(new Vector2(-0.226496f, -0.188986f) * num);
			fpath.AddPoint(new Vector2(-0.233101f, -0.176812f) * num);
			fpath.AddPoint(new Vector2(-0.237653f, -0.159578f) * num);
			fpath.AddPoint(new Vector2(-0.30804f, -0.159578f) * num);
			fpath.AddPoint(new Vector2(-0.292976f, -0.082237f) * num);
			fpath.AddPoint(new Vector2(-0.269708f, -0.082237f) * num);
			fpath.AddPoint(new Vector2(-0.269708f, 0.078587f) * num);
			fpath.AddPoint(new Vector2(-0.224537f, 0.078587f) * num);
			fpath.AddPoint(new Vector2(-0.224537f, 0.127177f) * num);
			fpath.AddPoint(new Vector2(-0.210701f, 0.127177f) * num);
			fpath.AddPoint(new Vector2(-0.186216f, 0.174401f) * num);
			fpath.AddPoint(new Vector2(-0.199279f, 0.209261f) * num);
			fpath.AddPoint(new Vector2(-0.201862f, 0.239113f) * num);
			fpath.AddPoint(new Vector2(-0.195468f, 0.263609f) * num);
			fpath.AddPoint(new Vector2(-0.181579f, 0.282421f) * num);
			fpath.AddPoint(new Vector2(-0.161677f, 0.295219f) * num);
			fpath.AddPoint(new Vector2(-0.137255f, 0.301666f) * num);
			fpath.AddPoint(new Vector2(-0.109816f, 0.301423f) * num);
			fpath.AddPoint(new Vector2(-0.080821f, 0.294172f) * num);
			fpath.AddPoint(new Vector2(-0.0714f, 0.303276f) * num);
			fpath.AddPoint(new Vector2(-0.061629f, 0.309659f) * num);
			fpath.AddPoint(new Vector2(-0.041843f, 0.315174f) * num);
			FGeo fgeo = fpath.Fill(FFillType.Concave, null, true);
			fgeo.Build();
			return fgeo;
		}
		case AssetType.Shinkansen:
		{
			FPath fpath2 = new FPath(true);
			fpath2.AddPoint(new Vector2(0.278659f, -0.082236f) * num);
			fpath2.AddPoint(new Vector2(0.301928f, -0.082236f) * num);
			fpath2.AddPoint(new Vector2(0.301928f, -0.159578f) * num);
			fpath2.AddPoint(new Vector2(0.253477f, -0.159578f) * num);
			fpath2.AddPoint(new Vector2(0.248925f, -0.176812f) * num);
			fpath2.AddPoint(new Vector2(0.24232f, -0.188986f) * num);
			fpath2.AddPoint(new Vector2(0.233576f, -0.199583f) * num);
			fpath2.AddPoint(new Vector2(0.222979f, -0.208327f) * num);
			fpath2.AddPoint(new Vector2(0.210805f, -0.214933f) * num);
			fpath2.AddPoint(new Vector2(0.197361f, -0.219114f) * num);
			fpath2.AddPoint(new Vector2(0.182932f, -0.220564f) * num);
			fpath2.AddPoint(new Vector2(0.168493f, -0.219114f) * num);
			fpath2.AddPoint(new Vector2(0.155048f, -0.214933f) * num);
			fpath2.AddPoint(new Vector2(0.142875f, -0.208327f) * num);
			fpath2.AddPoint(new Vector2(0.132278f, -0.199583f) * num);
			fpath2.AddPoint(new Vector2(0.123534f, -0.188986f) * num);
			fpath2.AddPoint(new Vector2(0.116928f, -0.176812f) * num);
			fpath2.AddPoint(new Vector2(0.112376f, -0.159578f) * num);
			fpath2.AddPoint(new Vector2(0.066695f, -0.159578f) * num);
			fpath2.AddPoint(new Vector2(0.062133f, -0.176812f) * num);
			fpath2.AddPoint(new Vector2(0.055538f, -0.188986f) * num);
			fpath2.AddPoint(new Vector2(0.046783f, -0.199583f) * num);
			fpath2.AddPoint(new Vector2(0.036186f, -0.208327f) * num);
			fpath2.AddPoint(new Vector2(0.024023f, -0.214933f) * num);
			fpath2.AddPoint(new Vector2(0.010568f, -0.219114f) * num);
			fpath2.AddPoint(new Vector2(-0.003861f, -0.220564f) * num);
			fpath2.AddPoint(new Vector2(-0.0183f, -0.219114f) * num);
			fpath2.AddPoint(new Vector2(-0.031744f, -0.214933f) * num);
			fpath2.AddPoint(new Vector2(-0.043908f, -0.208327f) * num);
			fpath2.AddPoint(new Vector2(-0.054515f, -0.199583f) * num);
			fpath2.AddPoint(new Vector2(-0.063259f, -0.188986f) * num);
			fpath2.AddPoint(new Vector2(-0.069865f, -0.176812f) * num);
			fpath2.AddPoint(new Vector2(-0.074417f, -0.159578f) * num);
			fpath2.AddPoint(new Vector2(-0.114157f, -0.159578f) * num);
			fpath2.AddPoint(new Vector2(-0.118709f, -0.176812f) * num);
			fpath2.AddPoint(new Vector2(-0.125314f, -0.188986f) * num);
			fpath2.AddPoint(new Vector2(-0.134069f, -0.199583f) * num);
			fpath2.AddPoint(new Vector2(-0.144666f, -0.208327f) * num);
			fpath2.AddPoint(new Vector2(-0.156829f, -0.214933f) * num);
			fpath2.AddPoint(new Vector2(-0.170273f, -0.219114f) * num);
			fpath2.AddPoint(new Vector2(-0.184713f, -0.220564f) * num);
			fpath2.AddPoint(new Vector2(-0.199152f, -0.219114f) * num);
			fpath2.AddPoint(new Vector2(-0.212596f, -0.214933f) * num);
			fpath2.AddPoint(new Vector2(-0.22476f, -0.208327f) * num);
			fpath2.AddPoint(new Vector2(-0.235367f, -0.199583f) * num);
			fpath2.AddPoint(new Vector2(-0.244111f, -0.188986f) * num);
			fpath2.AddPoint(new Vector2(-0.250717f, -0.176812f) * num);
			fpath2.AddPoint(new Vector2(-0.255268f, -0.159578f) * num);
			fpath2.AddPoint(new Vector2(-0.280377f, -0.158757f) * num);
			fpath2.AddPoint(new Vector2(-0.291874f, -0.157075f) * num);
			fpath2.AddPoint(new Vector2(-0.302062f, -0.153922f) * num);
			fpath2.AddPoint(new Vector2(-0.310488f, -0.148832f) * num);
			fpath2.AddPoint(new Vector2(-0.316698f, -0.141338f) * num);
			fpath2.AddPoint(new Vector2(-0.320239f, -0.130973f) * num);
			fpath2.AddPoint(new Vector2(-0.320659f, -0.117271f) * num);
			fpath2.AddPoint(new Vector2(-0.317879f, -0.098605f) * num);
			fpath2.AddPoint(new Vector2(-0.312832f, -0.080173f) * num);
			fpath2.AddPoint(new Vector2(-0.30577f, -0.06205f) * num);
			fpath2.AddPoint(new Vector2(-0.296945f, -0.04431f) * num);
			fpath2.AddPoint(new Vector2(-0.275019f, -0.010274f) * num);
			fpath2.AddPoint(new Vector2(-0.249075f, 0.021343f) * num);
			fpath2.AddPoint(new Vector2(0.014905f, 0.021343f) * num);
			fpath2.AddPoint(new Vector2(0.022882f, 0.023066f) * num);
			fpath2.AddPoint(new Vector2(0.029825f, 0.027744f) * num);
			fpath2.AddPoint(new Vector2(0.034728f, 0.034642f) * num);
			fpath2.AddPoint(new Vector2(0.036585f, 0.043023f) * num);
			fpath2.AddPoint(new Vector2(0.036585f, 0.092188f) * num);
			fpath2.AddPoint(new Vector2(0.034674f, 0.099923f) * num);
			fpath2.AddPoint(new Vector2(0.029848f, 0.106848f) * num);
			fpath2.AddPoint(new Vector2(0.02297f, 0.111864f) * num);
			fpath2.AddPoint(new Vector2(0.014905f, 0.113868f) * num);
			fpath2.AddPoint(new Vector2(-0.140538f, 0.113868f) * num);
			fpath2.AddPoint(new Vector2(-0.099423f, 0.136139f) * num);
			fpath2.AddPoint(new Vector2(-0.05317f, 0.155415f) * num);
			fpath2.AddPoint(new Vector2(-0.005745f, 0.17031f) * num);
			fpath2.AddPoint(new Vector2(0.042309f, 0.18081f) * num);
			fpath2.AddPoint(new Vector2(0.092586f, 0.186347f) * num);
			fpath2.AddPoint(new Vector2(0.15303f, 0.18784f) * num);
			fpath2.AddPoint(new Vector2(0.278659f, 0.188089f) * num);
			FGeo fgeo2 = fpath2.Fill(FFillType.Concave, null, true);
			fgeo2.Build();
			return fgeo2;
		}
		case AssetType.Tram:
			return FGeo.FromStream(reader);
		case AssetType.Carriage:
			return FGeo.FromStream(reader);
		case AssetType.Crossing:
		{
			FPath fpath3 = new FPath(true);
			fpath3.AddPoint(new Vector2(-0.107147f, -0.184452f) * num);
			fpath3.AddPoint(new Vector2(-0.107145f, 0.023281f) * num);
			fpath3.AddPoint(new Vector2(-0.103335f, 0.045324f) * num);
			fpath3.AddPoint(new Vector2(-0.095714f, 0.064365f) * num);
			fpath3.AddPoint(new Vector2(-0.084832f, 0.080417f) * num);
			fpath3.AddPoint(new Vector2(-0.071235f, 0.093494f) * num);
			fpath3.AddPoint(new Vector2(-0.038096f, 0.110778f) * num);
			fpath3.AddPoint(new Vector2(-0.000683f, 0.116324f) * num);
			fpath3.AddPoint(new Vector2(0.036618f, 0.11024f) * num);
			fpath3.AddPoint(new Vector2(0.06942f, 0.092633f) * num);
			fpath3.AddPoint(new Vector2(0.082763f, 0.079542f) * num);
			fpath3.AddPoint(new Vector2(0.093336f, 0.06361f) * num);
			fpath3.AddPoint(new Vector2(0.100591f, 0.044853f) * num);
			fpath3.AddPoint(new Vector2(0.10398f, 0.023281f) * num);
			fpath3.AddPoint(new Vector2(0.10398f, -0.184452f) * num);
			fpath3.AddPoint(new Vector2(-0.107147f, -0.184452f) * num);
			FGeo fgeo3 = fpath3.Fill(FFillType.TriangleFanMidpoint, null, true);
			fpath3 = new FPath(true);
			fpath3.AddPoint(new Vector2(0.025573f, 0.319912f) * num);
			fpath3.AddPoint(new Vector2(0.025573f, 0.319912f) * num);
			fpath3.AddPoint(new Vector2(0.076185f, 0.312206f) * num);
			fpath3.AddPoint(new Vector2(0.124852f, 0.296979f) * num);
			fpath3.AddPoint(new Vector2(0.170319f, 0.274247f) * num);
			fpath3.AddPoint(new Vector2(0.21133f, 0.244023f) * num);
			fpath3.AddPoint(new Vector2(0.138771f, 0.171464f) * num);
			fpath3.AddPoint(new Vector2(0.113397f, 0.189133f) * num);
			fpath3.AddPoint(new Vector2(0.085668f, 0.202797f) * num);
			fpath3.AddPoint(new Vector2(0.056191f, 0.212423f) * num);
			fpath3.AddPoint(new Vector2(0.025573f, 0.217982f) * num);
			fpath3.AddPoint(new Vector2(0.025573f, 0.319912f) * num);
			fgeo3.AddGeo(fpath3.Fill(FFillType.TriangleFanMidpoint, null, true));
			fpath3 = new FPath(true);
			fpath3.AddPoint(new Vector2(-0.033493f, 0.319418f) * num);
			fpath3.AddPoint(new Vector2(-0.033493f, 0.319418f) * num);
			fpath3.AddPoint(new Vector2(-0.033493f, 0.217215f) * num);
			fpath3.AddPoint(new Vector2(-0.063088f, 0.211f) * num);
			fpath3.AddPoint(new Vector2(-0.091552f, 0.200803f) * num);
			fpath3.AddPoint(new Vector2(-0.118339f, 0.186595f) * num);
			fpath3.AddPoint(new Vector2(-0.142899f, 0.168345f) * num);
			fpath3.AddPoint(new Vector2(-0.216226f, 0.241671f) * num);
			fpath3.AddPoint(new Vector2(-0.175867f, 0.272173f) * num);
			fpath3.AddPoint(new Vector2(-0.131161f, 0.295294f) * num);
			fpath3.AddPoint(new Vector2(-0.083304f, 0.31104f) * num);
			fpath3.AddPoint(new Vector2(-0.033493f, 0.319418f) * num);
			fgeo3.AddGeo(fpath3.Fill(FFillType.TriangleFanMidpoint, null, true));
			fpath3 = new FPath(true);
			fpath3.AddPoint(new Vector2(0.251128f, 0.200278f) * num);
			fpath3.AddPoint(new Vector2(0.251128f, 0.200278f) * num);
			fpath3.AddPoint(new Vector2(0.273823f, 0.163357f) * num);
			fpath3.AddPoint(new Vector2(0.291148f, 0.121552f) * num);
			fpath3.AddPoint(new Vector2(0.302422f, 0.07486f) * num);
			fpath3.AddPoint(new Vector2(0.30696f, 0.023278f) * num);
			fpath3.AddPoint(new Vector2(0.30696f, 0.022606f) * num);
			fpath3.AddPoint(new Vector2(0.209209f, 0.022606f) * num);
			fpath3.AddPoint(new Vector2(0.209209f, 0.023278f) * num);
			fpath3.AddPoint(new Vector2(0.206269f, 0.052814f) * num);
			fpath3.AddPoint(new Vector2(0.199908f, 0.080001f) * num);
			fpath3.AddPoint(new Vector2(0.190426f, 0.10483f) * num);
			fpath3.AddPoint(new Vector2(0.178127f, 0.127287f) * num);
			fgeo3.AddGeo(fpath3.Fill(FFillType.TriangleFanMidpoint, null, true));
			fpath3 = new FPath(true);
			fpath3.AddPoint(new Vector2(-0.255635f, 0.197547f) * num);
			fpath3.AddPoint(new Vector2(-0.255635f, 0.197547f) * num);
			fpath3.AddPoint(new Vector2(-0.181069f, 0.122993f) * num);
			fpath3.AddPoint(new Vector2(-0.192486f, 0.101421f) * num);
			fpath3.AddPoint(new Vector2(-0.201657f, 0.077625f) * num);
			fpath3.AddPoint(new Vector2(-0.20836f, 0.051585f) * num);
			fpath3.AddPoint(new Vector2(-0.212372f, 0.023278f) * num);
			fpath3.AddPoint(new Vector2(-0.212372f, 0.022606f) * num);
			fpath3.AddPoint(new Vector2(-0.311488f, 0.022606f) * num);
			fpath3.AddPoint(new Vector2(-0.311488f, 0.023278f) * num);
			fpath3.AddPoint(new Vector2(-0.306307f, 0.073981f) * num);
			fpath3.AddPoint(new Vector2(-0.294857f, 0.119915f) * num);
			fpath3.AddPoint(new Vector2(-0.27776f, 0.161098f) * num);
			fgeo3.AddGeo(fpath3.Fill(FFillType.TriangleFanMidpoint, null, true));
			fpath3 = new FPath(true);
			fpath3.AddPoint(new Vector2(-0.311488f, -0.03646f) * num);
			fpath3.AddPoint(new Vector2(-0.311488f, -0.03646f) * num);
			fpath3.AddPoint(new Vector2(-0.212372f, -0.03646f) * num);
			fpath3.AddPoint(new Vector2(-0.212372f, -0.184457f) * num);
			fpath3.AddPoint(new Vector2(-0.311488f, -0.184457f) * num);
			fgeo3.AddGeo(fpath3.Fill(FFillType.TriangleFanMidpoint, null, true));
			fpath3 = new FPath(true);
			fpath3.AddPoint(new Vector2(0.209209f, -0.03646f) * num);
			fpath3.AddPoint(new Vector2(0.209209f, -0.03646f) * num);
			fpath3.AddPoint(new Vector2(0.30696f, -0.03646f) * num);
			fpath3.AddPoint(new Vector2(0.30696f, -0.185811f) * num);
			fpath3.AddPoint(new Vector2(0.209209f, -0.185811f) * num);
			fgeo3.AddGeo(fpath3.Fill(FFillType.TriangleFanMidpoint, null, true));
			fgeo3.Build();
			return fgeo3;
		}
		case AssetType.Interchange:
			return FGeo.FromStream(reader);
		case AssetType.Bridge:
			return FGeo.FromStream(reader);
		}
		return null;
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x000A480C File Offset: 0x000A2A0C
	private FGeo BuildPadlockGeo(bool locked, float size = 1f)
	{
		FGeo fgeo;
		if (locked)
		{
			FPath fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.315365f, 0.044722f) * size);
			fpath.AddPoint(new Vector2(0.315365f, -0.381646f) * size);
			fpath.AddPoint(new Vector2(-0.307661f, -0.381646f) * size);
			fpath.AddPoint(new Vector2(-0.307661f, 0.044722f) * size);
			fgeo = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
			fpath = new FPath(true);
			fpath.AddPoint(new Vector2(0.003904f, 0.398163f) * size);
			fpath.AddPoint(new Vector2(0.050133f, 0.394541f) * size);
			fpath.AddPoint(new Vector2(0.09528f, 0.383235f) * size);
			fpath.AddPoint(new Vector2(0.137964f, 0.363995f) * size);
			fpath.AddPoint(new Vector2(0.176804f, 0.33657f) * size);
			fpath.AddPoint(new Vector2(0.209948f, 0.300699f) * size);
			fpath.AddPoint(new Vector2(0.235457f, 0.256906f) * size);
			fpath.AddPoint(new Vector2(0.244879f, 0.232329f) * size);
			fpath.AddPoint(new Vector2(0.251828f, 0.206119f) * size);
			fpath.AddPoint(new Vector2(0.256116f, 0.178393f) * size);
			fpath.AddPoint(new Vector2(0.257554f, 0.149267f) * size);
			fpath.AddPoint(new Vector2(0.257554f, 0.00481f) * size);
			fpath.AddPoint(new Vector2(0.159535f, 0.00481f) * size);
			fpath.AddPoint(new Vector2(0.159535f, 0.149398f) * size);
			fpath.AddPoint(new Vector2(0.156198f, 0.186597f) * size);
			fpath.AddPoint(new Vector2(0.146658f, 0.217205f) * size);
			fpath.AddPoint(new Vector2(0.131826f, 0.24219f) * size);
			fpath.AddPoint(new Vector2(0.112609f, 0.262503f) * size);
			fpath.AddPoint(new Vector2(0.089487f, 0.278689f) * size);
			fpath.AddPoint(new Vector2(0.063019f, 0.290509f) * size);
			fpath.AddPoint(new Vector2(0.034242f, 0.297732f) * size);
			fpath.AddPoint(new Vector2(0.004192f, 0.300131f) * size);
			fpath.AddPoint(new Vector2(-0.025836f, 0.297552f) * size);
			fpath.AddPoint(new Vector2(-0.054546f, 0.290165f) * size);
			fpath.AddPoint(new Vector2(-0.080897f, 0.278222f) * size);
			fpath.AddPoint(new Vector2(-0.103851f, 0.261977f) * size);
			fpath.AddPoint(new Vector2(-0.122838f, 0.241708f) * size);
			fpath.AddPoint(new Vector2(-0.137387f, 0.216894f) * size);
			fpath.AddPoint(new Vector2(-0.146599f, 0.186598f) * size);
			fpath.AddPoint(new Vector2(-0.149575f, 0.149749f) * size);
			fpath.AddPoint(new Vector2(-0.149575f, 0.004811f) * size);
			fpath.AddPoint(new Vector2(-0.247607f, 0.004811f) * size);
			fpath.AddPoint(new Vector2(-0.2476f, 0.149074f) * size);
			fpath.AddPoint(new Vector2(-0.24642f, 0.177768f) * size);
			fpath.AddPoint(new Vector2(-0.242376f, 0.205372f) * size);
			fpath.AddPoint(new Vector2(-0.235651f, 0.231497f) * size);
			fpath.AddPoint(new Vector2(-0.226434f, 0.256023f) * size);
			fpath.AddPoint(new Vector2(-0.201282f, 0.299796f) * size);
			fpath.AddPoint(new Vector2(-0.168433f, 0.335733f) * size);
			fpath.AddPoint(new Vector2(-0.12983f, 0.363291f) * size);
			fpath.AddPoint(new Vector2(-0.087323f, 0.382728f) * size);
			fpath.AddPoint(new Vector2(-0.042287f, 0.394274f) * size);
			fgeo.AddGeo(fpath.Fill(FFillType.Concave, null, true));
			fgeo.Build();
		}
		else
		{
			FPath fpath2 = new FPath(true);
			fpath2.AddPoint(new Vector2(0.411021f, 0.46861f) * size);
			fpath2.AddPoint(new Vector2(0.457246f, 0.464931f) * size);
			fpath2.AddPoint(new Vector2(0.502383f, 0.453444f) * size);
			fpath2.AddPoint(new Vector2(0.545067f, 0.433885f) * size);
			fpath2.AddPoint(new Vector2(0.583896f, 0.406018f) * size);
			fpath2.AddPoint(new Vector2(0.617045f, 0.369578f) * size);
			fpath2.AddPoint(new Vector2(0.642547f, 0.325067f) * size);
			fpath2.AddPoint(new Vector2(0.65197f, 0.300102f) * size);
			fpath2.AddPoint(new Vector2(0.658915f, 0.273461f) * size);
			fpath2.AddPoint(new Vector2(0.663207f, 0.245293f) * size);
			fpath2.AddPoint(new Vector2(0.664646f, 0.215698f) * size);
			fpath2.AddPoint(new Vector2(0.664646f, 0.101625f) * size);
			fpath2.AddPoint(new Vector2(0.56664f, 0.101625f) * size);
			fpath2.AddPoint(new Vector2(0.56664f, 0.215824f) * size);
			fpath2.AddPoint(new Vector2(0.563299f, 0.253627f) * size);
			fpath2.AddPoint(new Vector2(0.553763f, 0.284736f) * size);
			fpath2.AddPoint(new Vector2(0.538922f, 0.310113f) * size);
			fpath2.AddPoint(new Vector2(0.519714f, 0.330761f) * size);
			fpath2.AddPoint(new Vector2(0.496589f, 0.347204f) * size);
			fpath2.AddPoint(new Vector2(0.470123f, 0.359217f) * size);
			fpath2.AddPoint(new Vector2(0.441354f, 0.366562f) * size);
			fpath2.AddPoint(new Vector2(0.411309f, 0.36899f) * size);
			fpath2.AddPoint(new Vector2(0.381276f, 0.366374f) * size);
			fpath2.AddPoint(new Vector2(0.35257f, 0.358866f) * size);
			fpath2.AddPoint(new Vector2(0.326229f, 0.346728f) * size);
			fpath2.AddPoint(new Vector2(0.303279f, 0.330223f) * size);
			fpath2.AddPoint(new Vector2(0.284283f, 0.309625f) * size);
			fpath2.AddPoint(new Vector2(0.269743f, 0.28441f) * size);
			fpath2.AddPoint(new Vector2(0.260533f, 0.253627f) * size);
			fpath2.AddPoint(new Vector2(0.257554f, 0.216186f) * size);
			fpath2.AddPoint(new Vector2(0.257554f, 0.044725f) * size);
			fpath2.AddPoint(new Vector2(0.315367f, 0.044725f) * size);
			fpath2.AddPoint(new Vector2(0.315367f, -0.38165f) * size);
			fpath2.AddPoint(new Vector2(-0.307659f, -0.38165f) * size);
			fpath2.AddPoint(new Vector2(-0.307659f, 0.044725f) * size);
			fpath2.AddPoint(new Vector2(0.159535f, 0.044725f) * size);
			fpath2.AddPoint(new Vector2(0.159535f, 0.215498f) * size);
			fpath2.AddPoint(new Vector2(0.160724f, 0.244655f) * size);
			fpath2.AddPoint(new Vector2(0.164766f, 0.27271f) * size);
			fpath2.AddPoint(new Vector2(0.171486f, 0.299252f) * size);
			fpath2.AddPoint(new Vector2(0.180708f, 0.324179f) * size);
			fpath2.AddPoint(new Vector2(0.205848f, 0.368652f) * size);
			fpath2.AddPoint(new Vector2(0.238696f, 0.405167f) * size);
			fpath2.AddPoint(new Vector2(0.277301f, 0.433172f) * size);
			fpath2.AddPoint(new Vector2(0.319797f, 0.452931f) * size);
			fpath2.AddPoint(new Vector2(0.364833f, 0.464656f) * size);
			fgeo = fpath2.Fill(FFillType.Concave, null, true);
			fgeo.Build();
		}
		return fgeo;
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x000A5238 File Offset: 0x000A3438
	private FGeo BuildShoutGeo(int frame)
	{
		float num;
		float num2;
		switch (frame)
		{
		case 0:
			num = 0.1f;
			num2 = 0.5f;
			goto IL_0096;
		case 1:
			num = 0.5f;
			num2 = 0.7f;
			goto IL_0096;
		case 2:
			num = 0.7f;
			num2 = 1f;
			goto IL_0096;
		case 3:
			num = 0.7f;
			num2 = 1f;
			goto IL_0096;
		case 4:
			num = 0.7f;
			num2 = 1f;
			goto IL_0096;
		case 5:
			num = 0.85f;
			num2 = 1.05f;
			goto IL_0096;
		case 6:
			num = 1f;
			num2 = 1.1f;
			goto IL_0096;
		}
		num = 1.09f;
		num2 = 1.1f;
		IL_0096:
		FGeo fgeo = null;
		FPath fpath = new FPath(2, false);
		for (int i = 0; i < 6; i++)
		{
			Vector2 rotatedVector = new Vector2(0f, 1f).GetRotatedVector(60f * (float)i);
			fpath.SetPoint(0, rotatedVector * num);
			fpath.SetPoint(1, rotatedVector * num2);
			FGeo fgeo2 = fpath.Stroke(new FSolidBrush(0.05f, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
			if (fgeo == null)
			{
				fgeo = fgeo2;
			}
			else
			{
				fgeo.AddGeo(fgeo2);
			}
		}
		fgeo.Build();
		return fgeo;
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x000A5380 File Offset: 0x000A3580
	private FGeo BuildRailcarGeo(AssetType railcarType, float width, float length, bool isDirectional = false)
	{
		FGeo fgeo = new FGeo(FFacetType.Triangle, true, FVertexType.POSITION | FVertexType.NORMAL | FVertexType.ALPHA);
		if (isDirectional || railcarType == AssetType.Locomotive || railcarType == AssetType.Tram || railcarType == AssetType.Carriage)
		{
			fgeo.AddVertex(new Vector2(width * -0.5f, length * -0.5f), true);
			fgeo.AddVertex(new Vector2(width * -0.5f, length * 0.5f), true);
			fgeo.AddVertex(new Vector2(width * 0.5f, length * 0.5f), true);
			fgeo.AddVertex(new Vector2(width * -0.5f, length * -0.5f), true);
			fgeo.AddVertex(new Vector2(width * 0.5f, length * 0.5f), true);
			fgeo.AddVertex(new Vector2(width * 0.5f, length * -0.5f), true);
			if (!isDirectional)
			{
				FPath fpath = new FPath(4, true);
				fpath.SetPoint(0, new Vector2(width * -0.5f, length * -0.5f));
				fpath.SetPoint(1, new Vector2(width * -0.5f, length * 0.5f));
				fpath.SetPoint(2, new Vector2(width * 0.5f, length * 0.5f));
				fpath.SetPoint(3, new Vector2(width * 0.5f, length * -0.5f));
				fgeo.AddAlphaFringe(fpath, false);
			}
			else
			{
				Vector2 vector = new Vector2(0f, length * 0.5f + width * 0.4f);
				fgeo.AddVertex(new Vector2(width * -0.5f, length * 0.5f), true);
				fgeo.AddVertex(vector, true);
				fgeo.AddVertex(new Vector2(width * 0.5f, length * 0.5f), true);
				FPath fpath2 = new FPath(5, true);
				fpath2.SetPoint(0, new Vector2(width * -0.5f, length * -0.5f));
				fpath2.SetPoint(1, new Vector2(width * -0.5f, length * 0.5f));
				fpath2.SetPoint(2, vector);
				fpath2.SetPoint(3, new Vector2(width * 0.5f, length * 0.5f));
				fpath2.SetPoint(4, new Vector2(width * 0.5f, length * -0.5f));
				fgeo.AddAlphaFringe(fpath2, false);
			}
		}
		else if (railcarType == AssetType.Shinkansen)
		{
			fgeo.AddVertex(new Vector2(width * 0.5f, length * -0.5f), true);
			fgeo.AddVertex(new Vector2(width * -0.5f, length * -0.5f), true);
			fgeo.AddVertex(new Vector2(0f, 0f), true);
			fgeo.AddVertex(new Vector2(0f, 0f), true);
			fgeo.AddVertex(new Vector2(width * 0.5f, 0f), true);
			fgeo.AddVertex(new Vector2(width * 0.5f, length * -0.5f), true);
			fgeo.AddVertex(new Vector2(0f, 0f), true);
			fgeo.AddVertex(new Vector2(width * -0.5f, length * -0.5f), true);
			fgeo.AddVertex(new Vector2(width * -0.5f, 0f), true);
			Spline spline = new Spline(Spline.Type.Casteljau, false);
			spline.AddControlPoint(new Vector2(width * -0.5f, 0f));
			spline.AddControlPoint(new Vector2(width * -0.5f, length * 0.8f));
			spline.AddControlPoint(new Vector2(width * -0.4f, length));
			spline.AddControlPoint(new Vector2(0f, length * 1.1f));
			spline.AddControlPoint(new Vector2(width * 0.4f, length));
			spline.AddControlPoint(new Vector2(width * 0.5f, length * 0.8f));
			spline.AddControlPoint(new Vector2(width * 0.5f, 0f));
			List<Vector2> points = spline.GetPoints(20);
			for (int i = 0; i < points.Count - 1; i++)
			{
				fgeo.AddVertex(new Vector2(0f, 0f), true);
				fgeo.AddVertex(points[i], true);
				fgeo.AddVertex(points[i + 1], true);
			}
			FPath fpath3 = new FPath(true);
			fpath3.AddPoint(new Vector2(width * 0.5f, length * -0.5f));
			fpath3.AddPoint(new Vector2(width * -0.5f, length * -0.5f));
			for (int j = 0; j < points.Count; j++)
			{
				fpath3.AddPoint(points[j]);
			}
			fgeo.AddAlphaFringe(fpath3, false);
		}
		fgeo.Build();
		return fgeo;
	}

	// Token: 0x06001846 RID: 6214 RVA: 0x000A580C File Offset: 0x000A3A0C
	private FGeo BuildVCRIcon(VCRButtonType type)
	{
		FGeo fgeo = null;
		float num = 1f;
		if (type == VCRButtonType.SKIP_PREVIOUS || type == VCRButtonType.SKIP_NEXT)
		{
			num = 0.95f;
		}
		switch (type)
		{
		case VCRButtonType.PAUSE:
		{
			float num2 = 0.63f * num;
			float num3 = 0.14f * num;
			FPath fpath = new FPath(4, true);
			fpath.SetPoint(0, new Vector2(num3 * -0.5f, num * -0.5f));
			fpath.SetPoint(1, new Vector2((num2 + num3) * -0.5f, num * -0.5f));
			fpath.SetPoint(2, new Vector2((num2 + num3) * -0.5f, num * 0.5f));
			fpath.SetPoint(3, new Vector2(num3 * -0.5f, num * 0.5f));
			fgeo = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
			fpath.SetPoint(0, new Vector2((num2 + num3) * 0.5f, num * -0.5f));
			fpath.SetPoint(1, new Vector2(num3 * 0.5f, num * -0.5f));
			fpath.SetPoint(2, new Vector2(num3 * 0.5f, num * 0.5f));
			fpath.SetPoint(3, new Vector2((num2 + num3) * 0.5f, num * 0.5f));
			fgeo.AddGeo(fpath.Fill(FFillType.TriangleFanMidpoint, null, true));
			break;
		}
		case VCRButtonType.PLAY:
		{
			float num4 = -0.39f * num;
			float num5 = 0.61f * num;
			FPath fpath2 = new FPath(3, true);
			fpath2.SetPoint(0, new Vector2(num4, num * 0.5f));
			fpath2.SetPoint(1, new Vector2(num5, 0f));
			fpath2.SetPoint(2, new Vector2(num4, num * -0.5f));
			fgeo = fpath2.Fill(FFillType.TriangleFanMidpoint, null, true);
			break;
		}
		case VCRButtonType.FAST_FORWARD:
		{
			float num6 = -0.65f * num;
			float num7 = 0.16f * num;
			FPath fpath3 = new FPath(3, true);
			fpath3.SetPoint(0, new Vector2(num6, num * 0.5f));
			fpath3.SetPoint(1, new Vector2(num7, 0f));
			fpath3.SetPoint(2, new Vector2(num6, num * -0.5f));
			fgeo = fpath3.Fill(FFillType.TriangleFanMidpoint, null, true);
			float num8 = num7 - num6 + 0.05f * num;
			fpath3.SetPoint(0, new Vector2(num6 + num8, num * 0.5f));
			fpath3.SetPoint(1, new Vector2(num7 + num8, 0f));
			fpath3.SetPoint(2, new Vector2(num6 + num8, num * -0.5f));
			fgeo.AddGeo(fpath3.Fill(FFillType.TriangleFanMidpoint, null, true));
			break;
		}
		case VCRButtonType.SKIP_NEXT:
		{
			float num9 = -0.86f * num;
			float num10 = -0.05f * num;
			FPath fpath4 = new FPath(3, true);
			fpath4.SetPoint(0, new Vector2(num9, num * 0.5f));
			fpath4.SetPoint(1, new Vector2(num10, 0f));
			fpath4.SetPoint(2, new Vector2(num9, num * -0.5f));
			fgeo = fpath4.Fill(FFillType.TriangleFanMidpoint, null, true);
			float num11 = num10 - num9 + 0.05f * num;
			fpath4.SetPoint(0, new Vector2(num9 + num11, num * 0.5f));
			fpath4.SetPoint(1, new Vector2(num10 + num11, 0f));
			fpath4.SetPoint(2, new Vector2(num9 + num11, num * -0.5f));
			fgeo.AddGeo(fpath4.Fill(FFillType.TriangleFanMidpoint, null, true));
			break;
		}
		case VCRButtonType.SKIP_PREVIOUS:
		{
			float num12 = -0.86f * num;
			float num13 = -0.05f * num;
			float num14 = 0.05f * num;
			FPath fpath5 = new FPath(3, true);
			fpath5.SetPoint(0, new Vector2(num13 + num14, num * -0.5f));
			fpath5.SetPoint(1, new Vector2(num12 + num14, 0f));
			fpath5.SetPoint(2, new Vector2(num13 + num14, num * 0.5f));
			fgeo = fpath5.Fill(FFillType.TriangleFanMidpoint, null, true);
			num14 += num13 - num12 + 0.05f * num;
			fpath5.SetPoint(0, new Vector2(num13 + num14, num * -0.5f));
			fpath5.SetPoint(1, new Vector2(num12 + num14, 0f));
			fpath5.SetPoint(2, new Vector2(num13 + num14, num * 0.5f));
			fgeo.AddGeo(fpath5.Fill(FFillType.TriangleFanMidpoint, null, true));
			break;
		}
		}
		if (fgeo == null)
		{
			return null;
		}
		fgeo.Build();
		return fgeo;
	}

	// Token: 0x06001847 RID: 6215 RVA: 0x000A5CBA File Offset: 0x000A3EBA
	private static FFillType GetFillTypeForStationType(StationType type)
	{
		if ((type & (StationType.CROSS | StationType.STAR)) != StationType.NONE)
		{
			return FFillType.TriangleFanMidpoint;
		}
		return FFillType.TriangleFan;
	}

	// Token: 0x04000E49 RID: 3657
	private const float SHORT_MARK_LENGTH = 0.2083f;

	// Token: 0x04000E4A RID: 3658
	private const float LONG_MARK_LENGTH = 0.26f;

	// Token: 0x04000E4B RID: 3659
	private const float HOUR_HAND_LENGTH = 0.573f;

	// Token: 0x04000E4C RID: 3660
	private const float HOUR_HAND_WIDTH = 0.104f;

	// Token: 0x04000E4D RID: 3661
	private List<GeoFactory.StationGeo> stationGeos = new List<GeoFactory.StationGeo>();

	// Token: 0x04000E4E RID: 3662
	private FGeo[] assetIconGeos = new FGeo[10];

	// Token: 0x04000E4F RID: 3663
	private FGeo[] errorGeo = new FGeo[2];

	// Token: 0x04000E50 RID: 3664
	private List<GeoFactory.RailcarGeo> railcarGeos = new List<GeoFactory.RailcarGeo>();

	// Token: 0x04000E51 RID: 3665
	private FGeo unitCircle;

	// Token: 0x04000E52 RID: 3666
	private FGeo unitCircleLarge;

	// Token: 0x04000E53 RID: 3667
	private FGeo unitCircleSmall;

	// Token: 0x04000E54 RID: 3668
	private FGeo unitCircleTiny;

	// Token: 0x04000E55 RID: 3669
	private FGeo unitRing;

	// Token: 0x04000E56 RID: 3670
	private FGeo unitSquare;

	// Token: 0x04000E57 RID: 3671
	private FPath unitCirclePath;

	// Token: 0x04000E58 RID: 3672
	private FGeo unitArrow;

	// Token: 0x04000E59 RID: 3673
	private FGeo crossGeo;

	// Token: 0x04000E5A RID: 3674
	private FGeo plusGeo;

	// Token: 0x04000E5B RID: 3675
	private FGeo podiumGeo;

	// Token: 0x04000E5C RID: 3676
	private FGeo deleteGeo;

	// Token: 0x04000E5D RID: 3677
	private FGeo editGeo;

	// Token: 0x04000E5E RID: 3678
	private FGeo downloadGifGeo;

	// Token: 0x04000E5F RID: 3679
	private FGeo uploadGeo;

	// Token: 0x04000E60 RID: 3680
	private FGeo downloadGeo;

	// Token: 0x04000E61 RID: 3681
	private FGeo folderGeo;

	// Token: 0x04000E62 RID: 3682
	private FGeo friendsGeo;

	// Token: 0x04000E63 RID: 3683
	private FGeo histogramGeo;

	// Token: 0x04000E64 RID: 3684
	private FGeo surroundingGeo;

	// Token: 0x04000E65 RID: 3685
	private FGeo movieGeo;

	// Token: 0x04000E66 RID: 3686
	private FGeo achievementGeo;

	// Token: 0x04000E67 RID: 3687
	private FGeo statisticsGeo;

	// Token: 0x04000E68 RID: 3688
	private FGeo shareGeo;

	// Token: 0x04000E69 RID: 3689
	private FGeo audioOnGeo;

	// Token: 0x04000E6A RID: 3690
	private FGeo audioOffGeo;

	// Token: 0x04000E6B RID: 3691
	private FGeo dayModeGeo;

	// Token: 0x04000E6C RID: 3692
	private FGeo nightModeGeo;

	// Token: 0x04000E6D RID: 3693
	private FGeo passengerGeo;

	// Token: 0x04000E6E RID: 3694
	private FGeo[] padlockGeo = new FGeo[2];

	// Token: 0x04000E6F RID: 3695
	private FGeo[] arrowheadGeo = new FGeo[2];

	// Token: 0x04000E70 RID: 3696
	private FGeo cameraGeo;

	// Token: 0x04000E71 RID: 3697
	private FGeo bookmarkGeo;

	// Token: 0x04000E72 RID: 3698
	private FGeo globeGeo;

	// Token: 0x04000E73 RID: 3699
	private FGeo[] vcrIconGeo = new FGeo[5];

	// Token: 0x04000E74 RID: 3700
	private FGeo emailGeo;

	// Token: 0x04000E75 RID: 3701
	private FGeo facebookGeo;

	// Token: 0x04000E76 RID: 3702
	private FGeo twitterGeo;

	// Token: 0x04000E77 RID: 3703
	private FGeo dpcGeo;

	// Token: 0x04000E78 RID: 3704
	private FGeo forumGeo;

	// Token: 0x04000E79 RID: 3705
	private FGeo stationChangeGeo;

	// Token: 0x04000E7A RID: 3706
	private FGeo[] passengerLevelGeo = new FGeo[3];

	// Token: 0x04000E7B RID: 3707
	private FGeo faqGeo;

	// Token: 0x04000E7C RID: 3708
	private FGeo[] toggleOffGeo = new FGeo[2];

	// Token: 0x04000E7D RID: 3709
	private FGeo[] toggleOnGeo = new FGeo[2];

	// Token: 0x04000E7E RID: 3710
	private FGeo teaGeo;

	// Token: 0x04000E7F RID: 3711
	private FGeo baguetteGeo;

	// Token: 0x04000E80 RID: 3712
	private FGeo hotDogGeo;

	// Token: 0x04000E81 RID: 3713
	private FGeo clockOutlineGeo;

	// Token: 0x04000E82 RID: 3714
	private FGeo clockFaceGeo;

	// Token: 0x04000E83 RID: 3715
	private FGeo clockHourHandGeo;

	// Token: 0x04000E84 RID: 3716
	private FGeo controllerGeo;

	// Token: 0x04000E85 RID: 3717
	private FGeo clockShortGeo;

	// Token: 0x04000E86 RID: 3718
	private FGeo clockLongGeo;

	// Token: 0x04000E87 RID: 3719
	private FGeo personHeadGeo;

	// Token: 0x04000E88 RID: 3720
	private FGeo textGeo;

	// Token: 0x04000E89 RID: 3721
	private FGeo photoFrameGeo;

	// Token: 0x04000E8A RID: 3722
	private FGeo motorwaysPinGeo;

	// Token: 0x04000E8B RID: 3723
	private FGeo gifGeo;

	// Token: 0x04000E8C RID: 3724
	private FGeo steamGeo;

	// Token: 0x04000E8D RID: 3725
	private FGeo mouseSprite;

	// Token: 0x04000E8E RID: 3726
	private static GeoFactory instance;

	// Token: 0x02000224 RID: 548
	public class StationThemeGeo
	{
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001848 RID: 6216 RVA: 0x000A5CC8 File Offset: 0x000A3EC8
		// (set) Token: 0x06001849 RID: 6217 RVA: 0x000A5CD0 File Offset: 0x000A3ED0
		public Theme Theme { get; private set; }

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x0600184A RID: 6218 RVA: 0x000A5CD9 File Offset: 0x000A3ED9
		// (set) Token: 0x0600184B RID: 6219 RVA: 0x000A5CE1 File Offset: 0x000A3EE1
		public FGeo StationGeo { get; set; }

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x000A5CEA File Offset: 0x000A3EEA
		// (set) Token: 0x0600184D RID: 6221 RVA: 0x000A5CF2 File Offset: 0x000A3EF2
		public FGeo InternalGeo { get; set; }

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x000A5CFB File Offset: 0x000A3EFB
		// (set) Token: 0x0600184F RID: 6223 RVA: 0x000A5D03 File Offset: 0x000A3F03
		public FGeo OutlineGeo { get; set; }

		// Token: 0x06001850 RID: 6224 RVA: 0x000A5D0C File Offset: 0x000A3F0C
		public StationThemeGeo(Theme theme)
		{
			this.Theme = theme;
		}
	}

	// Token: 0x02000225 RID: 549
	public class StationGeo
	{
		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x000A5D1B File Offset: 0x000A3F1B
		// (set) Token: 0x06001852 RID: 6226 RVA: 0x000A5D23 File Offset: 0x000A3F23
		public StationType Type { get; private set; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x000A5D2C File Offset: 0x000A3F2C
		// (set) Token: 0x06001854 RID: 6228 RVA: 0x000A5D34 File Offset: 0x000A3F34
		public FGeo PeepGeo { get; set; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001855 RID: 6229 RVA: 0x000A5D3D File Offset: 0x000A3F3D
		// (set) Token: 0x06001856 RID: 6230 RVA: 0x000A5D45 File Offset: 0x000A3F45
		public FGeo HighlightGeo { get; set; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001857 RID: 6231 RVA: 0x000A5D4E File Offset: 0x000A3F4E
		// (set) Token: 0x06001858 RID: 6232 RVA: 0x000A5D56 File Offset: 0x000A3F56
		public FGeo PreviewGeo { get; set; }

		// Token: 0x06001859 RID: 6233 RVA: 0x000A5D5F File Offset: 0x000A3F5F
		public StationGeo(StationType type)
		{
			this.Type = type;
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x000A5D7C File Offset: 0x000A3F7C
		public GeoFactory.StationThemeGeo GetThemeGeo(Theme theme)
		{
			for (int i = 0; i < this.themes.Count; i++)
			{
				if (this.themes[i].Theme == theme)
				{
					return this.themes[i];
				}
			}
			return null;
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x000A5DC1 File Offset: 0x000A3FC1
		public void AddThemeGeo(GeoFactory.StationThemeGeo geo)
		{
			this.themes.Add(geo);
		}

		// Token: 0x04000E97 RID: 3735
		private List<GeoFactory.StationThemeGeo> themes = new List<GeoFactory.StationThemeGeo>();
	}

	// Token: 0x02000226 RID: 550
	private class RailcarGeo
	{
		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x000A5DCF File Offset: 0x000A3FCF
		// (set) Token: 0x0600185D RID: 6237 RVA: 0x000A5DD7 File Offset: 0x000A3FD7
		public AssetType Type { get; private set; }

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x000A5DE0 File Offset: 0x000A3FE0
		// (set) Token: 0x0600185F RID: 6239 RVA: 0x000A5DE8 File Offset: 0x000A3FE8
		public int Capacity { get; private set; }

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x000A5DF1 File Offset: 0x000A3FF1
		// (set) Token: 0x06001861 RID: 6241 RVA: 0x000A5DF9 File Offset: 0x000A3FF9
		public bool IsDirectional { get; private set; }

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x000A5E02 File Offset: 0x000A4002
		// (set) Token: 0x06001863 RID: 6243 RVA: 0x000A5E0A File Offset: 0x000A400A
		public FGeo Geo { get; private set; }

		// Token: 0x06001864 RID: 6244 RVA: 0x000A5E13 File Offset: 0x000A4013
		public RailcarGeo(AssetType type, int capacity, bool isDirectional, FGeo geo)
		{
			this.Type = type;
			this.Capacity = capacity;
			this.IsDirectional = isDirectional;
			this.Geo = geo;
		}
	}
}
