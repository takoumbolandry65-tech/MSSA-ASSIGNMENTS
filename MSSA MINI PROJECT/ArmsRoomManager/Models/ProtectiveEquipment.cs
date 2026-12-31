using System;
using System.Collections.Generic;
using System.Text;

namespace ArmsRoomManager.Models
{
    internal class ProtectiveEquipment : Equipment
    {
        public ProtectiveEquipment(string assetId, string name)
            : base(assetId, name, "Protective")
        {
        }
        

        public override string GetDetails()
        {
            return $"Protective Equipment: {base.GetDetails()}";
        }
    }
}
