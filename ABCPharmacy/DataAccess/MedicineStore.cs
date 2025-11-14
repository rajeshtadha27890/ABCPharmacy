using ABCPharmacy.Models;

namespace ABCPharmacy.DataAccess
{
    public class MedicineStore
    {
        public List<Medicine> Medicines = new List<Medicine>
        {             
            new Medicine
            {
                 Name = "TestMed1",
                 Brand = "Brand1",
                 ExpiryDate = DateOnly.FromDateTime(DateTime.Now.AddMonths(12)),
                 Notes = "Pain reliever and fever",
                 Price = 4.99m,
                 Quantity = 100
             },
             new Medicine
             {
                 Name = "TestMed2",
                 Brand = "Brand2",
                 ExpiryDate = DateOnly.FromDateTime(DateTime.Now.AddMonths(18)),
                 Notes = "Cough and Cold",
                 Price = 6.49m,
                 Quantity = 150
             },
             new Medicine
             {
                 Name = "TestMed3",
                 Brand = "Brand3",
                 ExpiryDate = DateOnly.FromDateTime(DateTime.Now.AddMonths(24)),
                 Notes = "Antibiotic",
                 Price = 12.99m,
                 Quantity = 80
             }
         };
    }
}
