using System;
using System.Collections.Generic;
using System.Text;
using ArmsRoomManager.Enums;

namespace ArmsRoomManager.Models
{
    public class InventoryData
    {
        public List<EquipmentRecord> Equipment { get; set; }
            = new List<EquipmentRecord>();

        public List<Transaction> Transactions { get; set; }
            = new List<Transaction>();
    }

    public class EquipmentRecord
    {
        public string AssetId { get; set; } = "";
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public EquipmentStatus Status { get; set; }
    }
}

