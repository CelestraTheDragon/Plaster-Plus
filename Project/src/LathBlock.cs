using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace PlasterPlus
{
    class LathBlock : Block
    {
        private int plasterUpgradeAmount;
        private WorldInteraction[] interactions;
        string plasterBlockType;

        public override void OnLoaded(ICoreAPI api)
        {
            base.OnLoaded(api);

            plasterUpgradeAmount = ReturnPlaterAmount(this.Code.FirstCodePart());

            var assetLocation = new AssetLocation("plasterplus:wetplaster");
            var collectible = api.World.GetItem(assetLocation);
            plasterBlockType = ReturnBlockType();

            if (api.Side == EnumAppSide.Client)
            {
                interactions = new WorldInteraction[]
                {
                    new()
                    {
                        ActionLangCode = "plasterplus:blockhelp-plasterform-addwetplaster",
                        Itemstacks = new ItemStack[]{new (collectible, plasterUpgradeAmount) },
                        MouseButton = EnumMouseButton.Right
                    }
                };
            }
        }

        public override void OnBlockPlaced(IWorldAccessor world, BlockPos blockPos, ItemStack byItemStack = null)
        {
            base.OnBlockPlaced(world, blockPos, byItemStack);

            plasterBlockType = ReturnBlockType();
        }

        public override bool OnBlockInteractStart(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel)
        {
            if (base.OnBlockInteractStart(world, byPlayer, blockSel))
            {
                return true;
            }

            var activeHotbarSlot = byPlayer.InventoryManager.ActiveHotbarSlot;
            if (!activeHotbarSlot.Empty && activeHotbarSlot.Itemstack?.Item?.Code == "plasterplus:wetplaster")
            {
                if (activeHotbarSlot.StackSize >= plasterUpgradeAmount &&
                    world.Claims.TryAccess(byPlayer, blockSel.Position, EnumBlockAccessFlags.BuildOrBreak))
                {
                    if (plasterBlockType != null)
                    {
                        var block = world.GetBlock(new AssetLocation(plasterBlockType));
                        world.BlockAccessor.SetBlock(block.Id, blockSel.Position);
                    }

                    if (byPlayer.WorldData.CurrentGameMode != EnumGameMode.Creative)
                    {
                        activeHotbarSlot.TakeOut(plasterUpgradeAmount);
                    }
                    return true;
                }
            }

            return false;
        }

        public override WorldInteraction[] GetPlacedBlockInteractionHelp(IWorldAccessor world, BlockSelection selection, IPlayer forPlayer)
        {
            return interactions;
        }

        private int ReturnPlaterAmount(string lathBlock)
        {
            if (lathBlock == "lath")
            {
                return 2;
            }
            else
            {
                return 1;
            }
        }

        private string ReturnBlockType()
        {
            string[] cardinalDir = { "north", "south", "east", "west" };
            string codeType = this.Code.FirstCodePart();
            string dir = "";

            if (codeType == "lath")
            {
                return "plaster-plain";
            }
            else if (codeType == "lathslab")
            {
                return "plasterplus:plasterslab-down-free";
            }
            else
            {
                for (int i = 0; i < 4; i++)
                {
                    if (this.Code.EndVariant() == cardinalDir[i])
                    {
                        dir = cardinalDir[i];
                    }
                }

                return "plasterplus:plasterstairs-up-" + dir + "-free";
            }
        }

    }
}

