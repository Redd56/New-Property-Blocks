using FrooxEngine;
using FrooxEngine.UIX;

namespace MaterialPropertyBlockAdditions.Components;

// doesnt work, quite sad
// should have worked though

[Category(["Assets/Material Property Blocks/Broken"])]
public class StencilPropertyBlock : MaterialPropertyBlockProvider
{
	public readonly Sync<byte> StencilID = new();
	public readonly Sync<byte> StencilWriteMask = new();
	public readonly Sync<byte> StencilReadMask = new();

	private static bool _propertyInitializationState;

	private static MaterialProperty _Stencil = new MaterialProperty("_Stencil");
	private static MaterialProperty _StencilWriteMask = new MaterialProperty("_StencilWriteMask");
	private static MaterialProperty _StencilReadMask = new MaterialProperty("_StencilReadMask");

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
		writer.UpdateByte(_Stencil, StencilID);
		writer.UpdateByte(_StencilWriteMask, StencilWriteMask);
		writer.UpdateByte(_StencilReadMask, StencilReadMask);
	}

	public override void BuildInspectorUI(UIBuilder ui)
	{
		ui.Text("<color=hero.red>Doesnt Work?\nDoes nothing for some reason</color>");
		base.BuildInspectorUI(ui);
	}
}