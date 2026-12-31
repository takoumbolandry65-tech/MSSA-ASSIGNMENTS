using System;
using System.Collections.Generic;
using System.Text;

namespace ArmsRoomManager.Models
{
    public class TrainingEquipment : Equipment
    {
        public TrainingEquipment(string assetId, string name)
           
    : base(assetId, name, "Training")
        {
        }
        public override string GetDetails()
        {
            return $"Training Equipment: {base.GetDetails()}";
        }
    }
}
