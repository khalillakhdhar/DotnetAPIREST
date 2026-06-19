using DotnetAPIREST.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAPIREST.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok("Liste de tous les patients");
        }
        [HttpGet("{id}")]
        //http:url/api/patient/id
        public IActionResult GetPatient(int id)
        {
            return Ok($"patient numéro {id}");
        }
        [HttpGet("/search")]
        public IActionResult Search(string? nom, int page = 1)
        {
            return Ok($"Recherche : {nom}, Page : {page}");
        }
        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            // Simuler un ID généré automatiquement
            patient.Id++;
            // 201 Created + URL de la nouvelle ressource
            return Created($"/api/patients/{patient.Id}", patient);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Patient patient)
        {
            if (id != patient.Id)
            {
                return BadRequest("ID introuvable");
            }
            return Ok(patient);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
                return NotFound("ID invalide");
            // Ici, vous supprimeriez de la base de données
            // 204 No Content : supprimé, rien à retourner
            return NoContent();
        }

    }
}
