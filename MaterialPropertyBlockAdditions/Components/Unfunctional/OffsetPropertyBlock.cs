using FrooxEngine;
using FrooxEngine.UIX;

namespace MaterialPropertyBlockAdditions.Components;

// this doesnt seem to work, not sure why though

[Category(["Assets/Material Property Blocks/Broken"])]
public class OffsetPropertyBlock : MaterialPropertyBlockProvider
{
	public readonly Sync<float> OffsetFactor = new();
	public readonly Sync<float> OffsetUnits = new();

	private static bool _propertyInitializationState;

	private static MaterialProperty _OffsetFactor = new MaterialProperty("_OffsetFactor");
	private static MaterialProperty _OffsetUnits = new MaterialProperty("_OffsetUnits");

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
		writer.UpdateFloat(_OffsetFactor, OffsetFactor);
		writer.UpdateFloat(_OffsetUnits, OffsetUnits);
	}

	public override void BuildInspectorUI(UIBuilder ui)
	{
		ui.Text("<color=hero.red>Doesnt Work?\nseems like it should, but still doesnt.</color>");
		base.BuildInspectorUI(ui);
	}
}