using GTANetworkAPI;

namespace NeptuneEvo.Wipers
{
    public class WipersSystem : Script
    {
        [ServerEvent(Event.ResourceStart)]
        public void OnResourceStart()
        {
            NAPI.Util.ConsoleOutput("[Wipers] Реалистичные дворники загружены.");
        }

        [RemoteEvent("server:wipers:toggle")]
        public void OnWipersToggle(Player player, int vehRemoteId, bool state)
        {
            if (player.Vehicle == null) return;

            NAPI.ClientEvent.TriggerClientEventInRange(player.Vehicle.Position, 100f, "client:wipers:setState", vehRemoteId, state);
        }
    }
}
//     if (wiperBones[vehicle.remoteId]) {  