using ABCPharmacy.DataAccess;
using ABCPharmacy.Models;

namespace ABCPharmacy.Services
{
    public class MedicineService: IMedicineService
    {
        private readonly MedicineStore _medStore;
        public MedicineService(MedicineStore medStore)
        {
            _medStore = medStore;
        }

        public async Task<(bool, string)> AddMedicineAsync(Medicine medicine)
        {
            var meds = await GetMedicinesAsync();
            if (meds != null && meds.Count > 0 && meds.FirstOrDefault(x => x.Name == medicine.Name) != null)
                return (false, $"{medicine.Name} already added in store. Please add differnt medicine.");

            this._medStore.Medicines.Add(medicine);
            return (true, "");
        }

        public async Task<List<MedinceDto>> GetMedicinesAsync(string name = "")
        {
            IEnumerable<Medicine> meds = new List<Medicine>();
            if(string.IsNullOrWhiteSpace(name))
                meds = _medStore.Medicines;
            else
                meds = _medStore.Medicines.Where(x => x.Name == name);

            return meds.Select(x => new MedinceDto
            {
                Name = x.Name,
                Brand = x.Brand,
                ExpiryDate = x.ExpiryDate,
                Notes = x.Notes,
                Price = x.Price,
                Quantity = x.Quantity
            }).ToList();
        }
    }
}
