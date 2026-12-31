using ArmsRoomManager.Models;
using ArmsRoomManager.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;

namespace ArmsRoomManager.Services
{
    public class InventoryManager
    {
        private List<Equipment> equipmentList = new List<Equipment>();
        private List<Transaction> transactionList = new List<Transaction>();

       
    private readonly string filePath = Path.Combine(
        Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),
       "ArmsRoomManagerDemo",
        "inventory.json");


        // Add equipment
        public bool AddEquipment(Equipment equipment)
        {
            if (SearchEquipment(equipment.AssetId) != null)
            {
                return false;
            }

            equipmentList.Add(equipment);
            RecordTransaction(equipment, "Added");
            return true;
        }

        // Retrieve all equipment
        public List<Equipment> GetAllEquipment()
        {
            return equipmentList.ToList();
        }

        // Search equipment
        public Equipment? SearchEquipment(string assetId)
        {
            return equipmentList.FirstOrDefault(e =>
                e.AssetId.Equals(assetId,
                StringComparison.OrdinalIgnoreCase));
        }

        // Update equipment
        public bool UpdateEquipment(string assetId,
                                    string name,
                                    EquipmentStatus status)
        {
            Equipment? equipment = SearchEquipment(assetId);

            if (equipment == null)
            {
                return false;
            }

            equipment.Name = name;
            equipment.Status = status;
            RecordTransaction(equipment, "Updated");
            return true;
        }

        // Delete equipment
        public bool DeleteEquipment(string assetId)
        {
            Equipment? equipment = SearchEquipment(assetId);

            if (equipment == null)
            {
                return false;
            }

            equipmentList.Remove(equipment);
            RecordTransaction(equipment, "Deleted");
            return true;
        }

        // Count all equipment
        public int GetTotalEquipment()
        {
            return equipmentList.Count;
        }

        // Count equipment by status
        public int CountByStatus(EquipmentStatus status)
        {
            return equipmentList.Count(e => e.Status == status);
        }
        private void RecordTransaction(Equipment equipment, string action)
        {
            transactionList.Add(new Transaction(
                equipment.AssetId,
                equipment.Name,
                action));
        }

        public List<Transaction> GetTransactions()
        {
            return transactionList.ToList();
        }
        public void SaveData()
        {
            InventoryData data = new InventoryData
            {
                Equipment = equipmentList.Select(eq =>
                    new EquipmentRecord
                    {
                        AssetId = eq.AssetId,
                        Name = eq.Name,
                        Category = eq.Category,
                        Status = eq.Status
                    }).ToList(),

                Transactions = transactionList.ToList()
            };

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(data, options);

            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            File.WriteAllText(filePath, json);
        }
        public bool LoadData()
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            string json = File.ReadAllText(filePath);

            InventoryData? data =
                JsonSerializer.Deserialize<InventoryData>(json);

            if (data == null)
            {
                throw new InvalidDataException("Invalid inventory data.");
            }

            List<Equipment> loadedEquipment = new List<Equipment>();

            foreach (EquipmentRecord record in data.Equipment)
            {
                Equipment equipment;

                if (record.Category == "Training")
                {
                    equipment = new TrainingEquipment(
                        record.AssetId, record.Name);
                }
                else if (record.Category == "Protective")
                {
                    equipment = new ProtectiveEquipment(
                        record.AssetId, record.Name);
                }
                else
                {
                    throw new InvalidDataException("Invalid category.");
                }

                equipment.Status = record.Status;

                loadedEquipment.Add(equipment);
            }

            equipmentList = loadedEquipment;
            transactionList = data.Transactions;

            return true;
        }
    }
}