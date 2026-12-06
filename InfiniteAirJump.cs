using Modding;

namespace HollowKnightInfiniteAirJump
{
    public sealed class InfiniteAirJump : Mod, ITogglableMod
    {
        public InfiniteAirJump() : base("Infinite Air Jump") { }

        public override string GetVersion() => "1.0.0";

        public override void Initialize()
        {
            ModHooks.GetPlayerBoolHook += EnableAirJump;
        }

        public void Unload()
        {
            ModHooks.GetPlayerBoolHook -= EnableAirJump;
        }

        private static bool EnableAirJump(string name, bool currentValue)
        {
            return name == "infiniteAirJump" || currentValue;
        }
    }
}
