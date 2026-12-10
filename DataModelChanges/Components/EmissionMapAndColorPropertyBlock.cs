using Elements.Core;
using FrooxEngine;

namespace DataModelChanges.Components;

[Category(["Assets/Material Property Blocks"])]
public class EmissionMapAndColorPropertyBlock : MaterialPropertyBlockProvider
{
    public readonly AssetRef<ITexture2D> EmissionMap = new();
    public readonly Sync<colorX> EmissionColor = new();

    private static bool _propertyInitializationState;
    
    private static MaterialProperty _EmissionMap = new MaterialProperty("_EmissionMap");
    private static MaterialProperty _EmissionColor = new MaterialProperty("_EmissionColor");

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
        writer.UpdateTexture(_EmissionMap, EmissionMap);
        writer.UpdateColor(_EmissionColor, EmissionColor);
    }
}