using Elements.Core;
using FrooxEngine;

namespace MaterialPropertyBlockAdditions.Components;

[Category(["Assets/Material Property Blocks"])]
public class TintPropertyBlock : MaterialPropertyBlockProvider
{
	public readonly Sync<colorX> Tint = new();

	private static bool _propertyInitializationState;

	private static MaterialProperty _Tint = new MaterialProperty("_Tint");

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
		Tint.Value = colorX.White;
	}

	protected override void UpdateMaterialBlock(ref MaterialUpdateWriter writer)
	{
		writer.UpdateColor(_Tint, Tint);
	}
}