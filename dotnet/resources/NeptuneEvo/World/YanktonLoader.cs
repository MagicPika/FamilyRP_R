using GTANetworkAPI;

public class YanktonLoader : Script
{
    public YanktonLoader()
    {
        // Подгружаем все IPL Yankton
        NAPI.World.RequestIpl("prologue01");
        NAPI.World.RequestIpl("prologue01c");
        NAPI.World.RequestIpl("prologue01d");
        NAPI.World.RequestIpl("prologue01e");
        NAPI.World.RequestIpl("prologue01f");
        NAPI.World.RequestIpl("prologue01g");
        NAPI.World.RequestIpl("prologue01h");
        NAPI.World.RequestIpl("prologue01i");
        NAPI.World.RequestIpl("prologue01j");
        NAPI.World.RequestIpl("prologue01k");
        NAPI.World.RequestIpl("prologue01z");

        NAPI.World.RequestIpl("prologue02");
        NAPI.World.RequestIpl("prologue03");
        NAPI.World.RequestIpl("prologue03b");
        NAPI.World.RequestIpl("prologue04");
        NAPI.World.RequestIpl("prologue04b");
        NAPI.World.RequestIpl("prologue05");
        NAPI.World.RequestIpl("prologue05b");
        NAPI.World.RequestIpl("prologue06");
        NAPI.World.RequestIpl("prologue06b");
        NAPI.World.RequestIpl("prologue06_int");
        NAPI.World.RequestIpl("prologuerd");
        NAPI.World.RequestIpl("prologuerdb");
        NAPI.World.RequestIpl("prologue_DistantLights");
        NAPI.World.RequestIpl("prologue_LODLights");

        // Атмосфера
        NAPI.World.SetWeather(Weather.XMAS);
    }
}
