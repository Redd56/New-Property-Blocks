using Elements.Core;
using FrooxEngine;

namespace MaterialPropertyBlockAdditions.Components;

[Category(["Assets/Material Property Blocks"])]
public class EmissionColorPropertyBlock : MaterialPropertyBlockProvider
{
    public readonly Sync<colorX> EmissionColor = new();

    private static bool _propertyInitializationState;
    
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

	protected override void OnAwake()
	{
		base.OnAwake();
		EmissionColor.Value = colorX.Black;
	}

    protected override void UpdateMaterialBlock(ref MaterialUpdateWriter writer)
    {
        writer.UpdateColor(_EmissionColor, EmissionColor);
    }
}