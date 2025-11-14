using ABCPharmacy.Models;
using ABCPharmacy.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MedicineController : ControllerBase
    {
        private readonly ILogger<MedicineController> _logger;
        private readonly IMedicineService _medicineService;

        public MedicineController(ILogger<MedicineController> logger, IMedicineService medicineService)
        {
            _logger = logger;
            _medicineService = medicineService;
        }

        [HttpGet(Name = "GetMedicines")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Medicine>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetMedicines(string? name)
        {
            var meds = await _medicineService.GetMedicinesAsync(name);

            if(meds != null && meds.Any())
            {
                return Ok(meds);
            }
            else
            {
                return NotFound(new List<Medicine>());
            }
        }

        [HttpPost]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Medicine>))]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AddMedicine([FromBody] Medicine medicine)
        {
            _logger.LogInformation("Added new medicine: {MedicineName}", medicine.Name);
            var addMedRes = await _medicineService.AddMedicineAsync(medicine);
            return addMedRes.Item1 ? Ok(medicine) : BadRequest(addMedRes.Item2);
        }
    }
}
