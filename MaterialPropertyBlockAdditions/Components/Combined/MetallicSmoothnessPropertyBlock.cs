using FrooxEngine;
using Renderite.Shared;

namespace MaterialPropertyBlockAdditions.Components;

[Category(["Assets/Material Property Blocks"])]
public class MetallicSmoothnessPropertyBlock : MaterialPropertyBlockProvider
{
	public readonly Sync<float> Metallic = new();
	public readonly Sync<float> Smoothness = new();
	public readonly AssetRef<ITexture2D> MetallicMap = new();

	private static bool _propertyInitializationState;

	private static MaterialProperty _Metallic = new MaterialProperty("_Metallic");
	private static MaterialProperty _Glossiness = new MaterialProperty("_Glossiness");
	private static MaterialProperty _MetallicGlossMap = new MaterialProperty("_MetallicGlossMap");

	public override bool PropertiesInitialized
	{
		get
		{
			return _propertyInitializationState;
		}
		protected set
		{
			_propertyInitializationState = value;
		}
	}

	protected override void OnAwake()
	{
		base.OnAwake();
		Metallic.Value = 0f;
		Smoothness.Value = 0.25f;
	}

	protected override void UpdateMaterialBlock(ref MaterialUpdateWriter writer)
	{
		writer.UpdateFloat(_Metallic, Metallic);
		writer.UpdateFloat(_Glossiness, Smoothness);
		writer.UpdateTexture(_MetallicGlossMap, MetallicMap, ColorProfile.sRGB, ColorProfileRequirement.Default);
	}
}