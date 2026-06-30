using Volo.Abp.Settings;

namespace nApps.Futs.Settings;

public class FutsSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(FutsSettings.MySetting1));
    }
}
