using System;
using System.Collections.Generic;
using System.Linq;
using FrooxEngine;
using Elements.Core;
using Elements.Assets;
using System.Reflection;
using System.Threading.Tasks;

namespace MaterialPropertyBlockAdditions;

// this is mainly copied from Project Obsidian (allows for toggling the enabled of the types)

[SettingCategory("MaterialPropertyBlockAdditions")]
[AutoRegisterSetting]
public class PluginSettings : SettingComponent<PluginSettings>
{
	public override bool UserspaceOnly => true;

	[DefaultValue(true)]
	[SettingIndicatorProperty(null, null, null, null, false, 0L)]
	public readonly Sync<bool> PluginLoaded;

	private static AssemblyTypeRegistry dmcRegistry;

	private static List<AssemblyTypeRegistry> coreAssemblies;

	protected override void OnStart()
	{
		var dmcRegistry = GetDMCRegistry();
		if (PluginLoaded.Value == false && dmcRegistry != null && coreAssemblies.Contains(dmcRegistry))
		{
			TogglePluginLoaded();
		}
		else if (PluginLoaded.Value == true && dmcRegistry != null && !coreAssemblies.Contains(dmcRegistry))
		{
			TogglePluginLoaded();
		}
	}

	private AssemblyTypeRegistry GetDMCRegistry()
	{
		if (coreAssemblies == null)
		{
			coreAssemblies = (List<AssemblyTypeRegistry>)typeof(GlobalTypeRegistry).GetField("_coreAssemblies", BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);
			if (coreAssemblies == null)
			{
				UniLog.Error("Core assemblies list is null!");
				return null;
			}
		}
		if (dmcRegistry == null)
		{
			dmcRegistry = coreAssemblies.FirstOrDefault(assembly => assembly.Assembly == Assembly.GetExecutingAssembly());
			if (dmcRegistry == null)
			{
				UniLog.Error("DataModelChanges registry is null!");
			}
		}
		return dmcRegistry;
	}

	[SettingProperty(null, null, null, false, 0L, null, null)]
	[SyncMethod(typeof(Action), new string[] { })]
	public void TogglePluginLoaded()
	{
		UniLog.Log("Toggling plugin loaded");

		if (GetDMCRegistry() is AssemblyTypeRegistry dmcRegistry)
		{
			if (coreAssemblies.Contains(dmcRegistry))
			{
				UniLog.Log("Removing DataModelChanges registry");
				coreAssemblies.Remove(dmcRegistry);
				PluginLoaded.Value = false;
			}
			else if (!coreAssemblies.Contains(dmcRegistry))
			{
				UniLog.Log("Adding DataModelChanges registry");
				coreAssemblies.Add(dmcRegistry);
				PluginLoaded.Value = true;
			}
			try
			{
				var localSettings = Userspace.UserspaceWorld.GetGloballyRegisteredComponent<SettingManagersManager>().LocalSettings.Target;
				var localPluginSettings = localSettings.GetSetting<PluginSettings>();
				localPluginSettings.PluginLoaded.Value = PluginLoaded.Value;
			}
			catch (Exception ex)
			{
				UniLog.Error($"Could not update local plugin settings! {ex}");
			}
		}
	}
}