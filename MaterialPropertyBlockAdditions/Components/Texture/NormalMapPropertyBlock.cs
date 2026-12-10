using FrooxEngine;

namespace MaterialPropertyBlockAdditions.Components;

//Due to the fact that both _BumpMap and _NormalMap both exist for the normal map of materials we write both 
// The only 3 materials that use _BumpMap are PBSMetalic, PBSSpecular and XiexeToon. idk why they use it

[Category(["Assets/Material Property Blocks"])]
public class NormalMapPropertyBlock : MaterialPropertyBlockProvider
{
    [NormalMap]
    public readonly AssetRef<ITexture2D> NormalMap = new();

    private static bool _propertyInitializationState;
    
    private static MaterialProperty _NormalMap = new MaterialProperty("_NormalMap");
    public static MaterialProperty _BumpMap = new MaterialProperty("_BumpMap");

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
        writer.UpdateTexture(_NormalMap, NormalMap);
        writer.UpdateTexture(_BumpMap, NormalMap);
    }
}