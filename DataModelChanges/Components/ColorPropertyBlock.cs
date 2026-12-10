using Elements.Core;
using FrooxEngine;

namespace DataModelChanges.Components;

[Category(["Assets/Material Property Blocks"])]
public class ColorPropertyBlock : MaterialPropertyBlockProvider
{
	public readonly Sync<colorX> Color = new();
	public readonly Sync<colorX> EmissionColor = new();

	private static bool _propertyInitializationState;

	private static MaterialProperty _Color = new MaterialProperty("_Color");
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
		writer.UpdateColor(_Color, Color);
		writer.UpdateColor(_EmissionColor, EmissionColor);
	}
}