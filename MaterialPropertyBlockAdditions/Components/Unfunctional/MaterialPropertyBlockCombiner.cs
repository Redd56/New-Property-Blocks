using System.Reflection;
using System.Runtime.InteropServices;
using FrooxEngine;
using FrooxEngine.UIX;

namespace MaterialPropertyBlockAdditions.Components;

// this doesnt actually function but at least it doesnt crash the world ?

[Category(["Assets/Material Property Blocks/Broken"])]
public class MaterialPropertyBlockCombiner : MaterialPropertyBlockProvider
{
	public readonly SyncRefList<MaterialPropertyBlockProvider> PropertyBlocks = new();

	private static bool _propertyInitializationState;

	// todo: properly initialize all the materialblocks rather than doing whatever the fuck this is
	public override bool PropertiesInitialized
	{
		get
		{
			return PropertyBlocks.All(p => p == null || (p == this && _propertyInitializationState) || p.PropertiesInitialized);
		}
		protected set
		{
			// ???
			foreach (var propBlock in PropertyBlocks)
			{
				if (propBlock == null || propBlock == this) continue;
				typeof(MaterialPropertyBlockProvider).GetProperty("PropertiesInitialized", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).SetValue(propBlock, value);
			}
			//_propertyInitializationState = value;
		}
	}


	// i dont know.
	delegate void TestDelegate(ref MaterialUpdateWriter arg);

	protected override void UpdateMaterialBlock(ref MaterialUpdateWriter writer)
	{
		var updateBlockMethod = typeof(MaterialPropertyBlockProvider).GetMethod("UpdateMaterialBlock", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
		if (updateBlockMethod == null) return;
		foreach (var propBlock in PropertyBlocks)
		{
			if (propBlock == null) continue;
			if (propBlock == this) continue;
			var del = updateBlockMethod.CreateDelegate<TestDelegate>(propBlock);
			del(ref writer);
		}
	}

	public override void BuildInspectorUI(UIBuilder ui)
	{
		ui.Text("<color=hero.red>Doesnt function yet.\n(probably did something wrong)</color>");
		base.BuildInspectorUI(ui);
	}
}