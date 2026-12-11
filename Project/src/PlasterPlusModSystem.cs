using Vintagestory.API.Common;

namespace PlasterPlus;

public class PlasterPlusModSystem : ModSystem
{
    ICoreAPI api;

    public override void Start(ICoreAPI api)
    {
        base.Start(api);
        this.api = api;
        this.api.RegisterBlockClass("LathBlock", typeof(LathBlock));
    }
}