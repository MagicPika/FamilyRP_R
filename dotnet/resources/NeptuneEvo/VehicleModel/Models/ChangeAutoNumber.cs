using GTANetworkAPI;

using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.Handles;
using Newtonsoft.Json;
using Redage.SDK;
using System;
using System.Collections.Generic;
using Repository = NeptuneEvo.Chars.Repository;
using NeptuneEvo.Character;
using NeptuneEvo.Functions;

namespace NeptuneEvo.VehicleModel.Models
{
    class VehChangeNumber : Script
    {
        private static nLog Log = new nLog("ChangeNumber Plate");

        public static Vector3 PositionChangeNumber = new Vector3(-759.11163, -1317.4202, 3.8803802);
        private static Vector3 PositionNPC = new Vector3(441.54263, -987.05426, 29.489315);

        public static int Price = 300000;

        [ServerEvent(Event.ResourceStart)]
        public static void OnResourceStart()
        {
            try
            {
                NAPI.Marker.CreateMarker(1, PositionChangeNumber, new Vector3(), new Vector3(), 0.5f, new Color(217, 207, 255), false, 0);
                NAPI.Marker.CreateMarker(1, PositionNPC, new Vector3(), new Vector3(), 0.5f, new Color(217, 207, 255), false, 0);
                NAPI.Blip.CreateBlip(793, PositionChangeNumber, 0.8f, 4, "Смена номеров для ТС", shortRange: true, dimension: 0);

                var shapeChangeNum = CustomColShape.CreateCylinderColShape(PositionChangeNumber, 4, 4, 0, ColShapeEnums.PositionChangeNumber);
                shapeChangeNum.OnEntityEnterColShape += (s, ent) =>
                {
                    if (ent is ExtPlayer player)
                    {
                        player.SetData("INTERACTIONCHECK", 901);
                        Trigger.ClientEvent(player, "client::showhintHUD", true, "Установка номера на ТС");
                    }
                };
                shapeChangeNum.OnEntityExitColShape += (s, ent) =>
                {
                    if (ent is ExtPlayer player)
                    {
                        player.SetData("INTERACTIONCHECK", 0);
                        Trigger.ClientEvent(player, "client::showhintHUD", false, "");
                    }
                };

                var shapeNPC = CustomColShape.CreateCylinderColShape(PositionNPC, 2, 2, 0, ColShapeEnums.PositionNPC);
                shapeNPC.OnEntityEnterColShape += (s, ent) =>
                {
                    if (ent is ExtPlayer player)
                    {
                        player.SetData("INTERACTIONCHECK", 902);
                        Trigger.ClientEvent(player, "client::showhintHUD", true, "Покупка номера");
                    }
                };
                shapeNPC.OnEntityExitColShape += (s, ent) =>
                {
                    if (ent is ExtPlayer player)
                    {
                        player.SetData("INTERACTIONCHECK", 0);
                        Trigger.ClientEvent(player, "client::showhintHUD", false, "");
                    }
                };

                Log.Write("Loaded", nLog.Type.Info);
            }
            catch (Exception e) { Log.Write(e.ToString(), nLog.Type.Error); }
        }

        public static void OpenMenuChangeNumber(ExtPlayer player)
        {
            try
            {
                if (player == null || !player.IsCharacterData()) return;

                if (!player.IsInVehicle)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не в машине",3000);
                    return;
                }
                if (player.VehicleSeat != 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы должны быть на водительском месте", 3000);
                    return;
                }

                var veh = player.Vehicle;
                if (veh == null) return;

                if (!VehicleManager.canAccessByNumber(player, veh.NumberPlate))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Это не ваш автомобиль", 3000);
                    return;
                }

                string locationName = Repository.GetLocationName(player, "inventory");
                List<string> plates = new List<string>();

                if (Repository.ItemsData.ContainsKey(locationName))
                {
                    foreach (var loc in Repository.ItemsData[locationName].Keys)
                    {
                        foreach (var kv in Repository.ItemsData[locationName][loc])
                        {
                            var item = kv.Value;
                            if (item.ItemId == ItemId.VehicleNumber)
                                plates.Add(item.Data);
                        }
                    }
                }

                string json = JsonConvert.SerializeObject(plates);
                if (!veh.NumberPlate.Contains("TRANSIT"))
                    Trigger.ClientEvent(player, "client::openvehmenuchangenum", veh.NumberPlate, json);
                else
                    Trigger.ClientEvent(player, "client::openvehmenuchangenum", null, json);
            }
            catch (Exception e)
            {
                Log.Write("OpenMenuChangeNumber: " + e.Message, nLog.Type.Error);
            }
        }

        public static void OPENMENU_NPCBUYNUMBER(ExtPlayer player)
        {
            if (player == null || !player.IsCharacterData()) return;
            if (player.IsInVehicle) return;

            Trigger.ClientEvent(player, "client::openmenunpcnumber", Price);
            Trigger.ClientEvent(player, "NPC.cameraOn", "ChangeNumNPC", 500);
        }

        [RemoteEvent("server::randomvehnum")]
        public static void EVENT_RANDOMNUMBER(ExtPlayer player, int a)
        {
            if (player == null || !player.IsCharacterData()) return;
            var characterData = player.GetCharacterData();
            if (characterData == null) return;

            bool card = Convert.ToBoolean(a);

            if (card)
            {
                if (!NeptuneEvo.MoneySystem.Bank.Change(characterData.Bank, -Price))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У Вас недостаточно средств", 3000);
                    return;
                }
            }
            else
            {
                if (characterData.Money < Price)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Недостаточно средств", 3000);
                    return;
                }
                NeptuneEvo.MoneySystem.Wallet.Change(player, -Price);
            }

            var vehnum = NeptuneEvo.Core.VehicleManager.GenerateNumber();
            Trigger.ClientEvent(player, "client::setvehnum", vehnum);
        }

        [RemoteEvent("server::buynumbers")]
        public static void EVENT_BUYNUMBERS(ExtPlayer player, string number)
        {
            try
            {
                if (player == null || !player.IsCharacterData()) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (NeptuneEvo.Chars.Repository.isFreeSlots(player, ItemId.VehicleNumber, 1) == -1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Недостаточно места в инвентаре", 3000);
                    return;
                }

                string locationName = Repository.GetLocationName(player, "inventory");
                Repository.AddNewItem(player, locationName, "inventory", ItemId.VehicleNumber, 1, number);

                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы купили номера {number}", 3000);
            }
            catch (Exception e) { Log.Write("EVENT_BUYNUMBERS: " + e.Message, nLog.Type.Error); }
        }

        [RemoteEvent("server::setnumberveh")]
        public static void EVENT_SETNUMVEH(ExtPlayer player, string number)
        {
            try
            {
                if (player == null || !player.IsCharacterData()) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                // ищем конкретный номер в инвентаре
                var itemNum = Repository.isItem(player, "inventory", ItemId.VehicleNumber, number);
                if (itemNum == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет этого номера", 3000);
                    return;
                }

                if (!player.IsInVehicle)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не в машине", 3000);
                    return;
                }

                var veh = player.Vehicle;
                if (!VehicleManager.canAccessByNumber(player, veh.NumberPlate))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы можете установить номера только на личное авто", 3000);
                    return;
                }

                if (VehicleManager.Vehicles.ContainsKey(number) || number.Contains("TRANSIT"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Такой номер уже стоит на авто", 3000);
                    return;
                }

                string oldNum = veh.NumberPlate;
                var oldVData = VehicleManager.Vehicles[oldNum];

                VehicleManager.UpdateVehicleNumber(oldNum, number);

                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы установили номера {number}",3000);
                MySQL.Query($"UPDATE vehicles SET number='{number}' WHERE number='{oldNum}'");
                VehicleManager.SaveNumber(number);


                // удаляем использованный номер
                string locationName = Repository.GetLocationName(player, "inventory");
                Repository.RemoveFix(player, locationName, new List<ItemStruct> { itemNum });

                // возвращаем старый номер, если он не "TRANSIT"
                if (!oldNum.Contains("TRANSIT"))
                {
                    Repository.AddNewItem(player, locationName, "inventory", ItemId.VehicleNumber, 1, oldNum);
                    GameLog.Items($"Numberplate ({oldNum} to {number})", $"player({characterData.UUID})", Convert.ToInt32(ItemId.VehicleNumber), 1, $"{oldNum}");
                }

                player.Vehicle.NumberPlate = number;
            }
            catch (Exception e) { Log.Write("EVENT_SETNUMVEH: " + e.Message, nLog.Type.Error); }
        }
    }
}
