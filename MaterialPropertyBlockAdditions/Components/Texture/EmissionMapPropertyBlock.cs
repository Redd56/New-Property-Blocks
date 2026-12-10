using Elements.Core;
using FrooxEngine;
using Renderite.Shared;

namespace MaterialPropertyBlockAdditions.Components;

[Category(["Assets/Material Property Blocks"])]
public class EmissionMapPropertyBlock : MaterialPropertyBlockProvider
{
    public readonly AssetRef<ITexture2D> EmissionMap = new();
    public readonly Sync<colorX> EmissionColor = new();

    private static bool _propertyInitializationState;
    
    private static MaterialProperty _EmissionMap = new MaterialProperty("_EmissionMap");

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

    protected override void UpdateMaterialBlock(ref MaterialUpdateWriter writer)
    {
        writer.UpdateTexture(_EmissionMap, EmissionMap, ColorProfile.sRGB, ColorProfileRequirement.Default);
    }
}