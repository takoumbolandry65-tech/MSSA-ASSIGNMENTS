using System;
using System.Collections.Generic;
using System.Text;
using ArmsRoomManager.Enums;

namespace ArmsRoomManager.Models
{
    public abstract class Equipment
    {
        public string AssetId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public EquipmentStatus Status { get; set; }


    public Equipment(string assetId, string name, string category)
        {
            AssetId = assetId;
            Name = name;
            Category = category;
            Status = EquipmentStatus.Available;
        }
    public virtual string GetDetails()
        {
            return $"Asset ID: {AssetId}, Name: {Name}, Category: {Category}, Status: {Status}";
        }
    }
}
