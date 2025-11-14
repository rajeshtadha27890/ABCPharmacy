using ABCPharmacy.Models;

namespace ABCPharmacy.Services
{
    public interface IMedicineService
    {
        Task<List<MedinceDto>> GetMedicinesAsync(string name = "");
        Task<(bool, string)> AddMedicineAsync(Medicine medicine);
    }
}
