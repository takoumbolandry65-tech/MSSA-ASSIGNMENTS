using System;

namespace ArmsRoomManager.Models
{
    public class Transaction
    {
        public string AssetId { get; set; }
        public string EquipmentName { get; set; }
        public string Action { get; set; }
        public DateTime Date { get; set; }

        public Transaction(string assetId,
                           string equipmentName,
                           string action)
        {
            AssetId = assetId;
            EquipmentName = equipmentName;
            Action = action;
            Date = DateTime.Now;
        }
    }
}