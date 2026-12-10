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

	private static AssemblyTypeRegistry mpbaRegistry;

	private static List<AssemblyTypeRegistry> coreAssemblies;

	protected override void OnStart()
	{
		var mpbaRegistry = GetMPBARegistry();
		if (PluginLoaded.Value == false && mpbaRegistry != null && coreAssemblies.Contains(mpbaRegistry))
		{
			TogglePluginLoaded();
		}
		else if (PluginLoaded.Value == true && mpbaRegistry != null && !coreAssemblies.Contains(mpbaRegistry))
		{
			TogglePluginLoaded();
		}
	}

	private AssemblyTypeRegistry GetMPBARegistry()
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
		if (mpbaRegistry == null)
		{
			mpbaRegistry = coreAssemblies.FirstOrDefault(assembly => assembly.Assembly == Assembly.GetExecutingAssembly());
			if (mpbaRegistry == null)
			{
				UniLog.Error("MaterialPropertyBlockAdditions registry is null!");
			}
		}
		return mpbaRegistry;
	}

	[SettingProperty(null, null, null, false, 0L, null, null)]
	[SyncMethod(typeof(Action), new string[] { })]
	public void TogglePluginLoaded()
	{
		UniLog.Log("Toggling plugin loaded");

		if (GetMPBARegistry() is AssemblyTypeRegistry mpbaRegistry)
		{
			if (coreAssemblies.Contains(mpbaRegistry))
			{
				UniLog.Log("Removing MaterialPropertyBlockAdditions registry");
				coreAssemblies.Remove(mpbaRegistry);
				PluginLoaded.Value = false;
			}
			else if (!coreAssemblies.Contains(mpbaRegistry))
			{
				UniLog.Log("Adding MaterialPropertyBlockAdditions registry");
				coreAssemblies.Add(mpbaRegistry);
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