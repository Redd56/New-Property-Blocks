using Elements.Core;
using FrooxEngine;

namespace MaterialPropertyBlockAdditions.Components;

[Category(["Assets/Material Property Blocks"])]
public class SlicerPropertyBlock : MaterialPropertyBlockProvider
{
	public readonly Sync<bool> HideSlicers = new();
	public readonly SyncList<PBS_Slice.Slicer> Slicers = new();

	public readonly Sync<float> EdgeTransitionStart = new();
	public readonly Sync<float> EdgeTransitionEnd = new();

	public readonly Sync<colorX> EdgeColor = new();
	public readonly Sync<colorX> EdgeEmissiveColor = new();

	private static bool _propertyInitializationState;

	private static MaterialProperty _Slicers = new MaterialProperty("_Slicers");

	private static MaterialProperty _EdgeTransitionStart = new MaterialProperty("_EdgeTransitionStart");
	private static MaterialProperty _EdgeTransitionEnd = new MaterialProperty("_EdgeTransitionEnd");

	private static MaterialProperty _EdgeColor = new MaterialProperty("_EdgeColor");
	private static MaterialProperty _EdgeEmissionColor = new MaterialProperty("_EdgeEmissionColor");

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
		EdgeColor.Value = colorX.White;
		EdgeEmissiveColor.Value = colorX.Black;
	}

	protected override void UpdateMaterialBlock(ref MaterialUpdateWriter writer)
	{
		Span<float4> _slicers = writer.AllocateFloat4Array(_Slicers, 8);
		int count = (!HideSlicers.Value) ? MathX.Min(Slicers.Count, 8) : 0;
		for (int i = 0; i < count; i++)
		{
			var slicer = Slicers[i];
			_slicers[i] = new float4(slicer.Normal.Value, 0f - MathX.Dot(slicer.Normal.Value, (float3)slicer.Position));
		}
		for (int j = count; j < 8; j++)
		{
			_slicers[j] = float4.Zero;
		}

		writer.UpdateFloat(_EdgeTransitionStart, EdgeTransitionStart);
		writer.UpdateFloat(_EdgeTransitionEnd, EdgeTransitionEnd);

		writer.UpdateColor(_EdgeColor, EdgeColor);
		writer.UpdateColor(_EdgeEmissionColor, EdgeEmissiveColor);
	}
}