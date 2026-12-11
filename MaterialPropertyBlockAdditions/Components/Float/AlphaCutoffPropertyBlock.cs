using FrooxEngine;

namespace MaterialPropertyBlockAdditions.Components;

[Category(["Assets/Material Property Blocks"])]
public class AlphaCutoffPropertyBlock : MaterialPropertyBlockProvider
{
	public readonly Sync<float> Cutoff = new();

	private static bool _propertyInitializationState;

	private static MaterialProperty _Cutoff = new MaterialProperty("_Cutoff");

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
		Cutoff.Value = 0.5f;
	}

	protected override void UpdateMaterialBlock(ref MaterialUpdateWriter writer)
	{
		writer.UpdateFloat(_Cutoff, Cutoff);
	}
}