using Elements.Core;
using FrooxEngine;

namespace MaterialPropertyBlockAdditions.Components;

[Category(["Assets/Material Property Blocks"])]
public class ColorPropertyBlock : MaterialPropertyBlockProvider
{
	public readonly Sync<colorX> Color = new();

	private static bool _propertyInitializationState;

	private static MaterialProperty _Color = new MaterialProperty("_Color");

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
		Color.Value = colorX.White;
	}

	protected override void UpdateMaterialBlock(ref MaterialUpdateWriter writer)
	{
		writer.UpdateColor(_Color, Color);
	}
}