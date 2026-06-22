using CvAnalyzer.Api.Data;
using CvAnalyzer.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UglyToad.PdfPig;

namespace CvAnalyzer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CvController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CvController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/cv/upload
        [HttpPost("upload")]
        public async Task<IActionResult> UploadCv([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Invalid file. Please upload a valid CV.");

            string extractedText = "";

            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    memoryStream.Position = 0;

                    var parsingOptions = new ParsingOptions { SkipMissingFonts = true };
                    using (var pdf = PdfDocument.Open(memoryStream, parsingOptions))
                    {
                        foreach (var page in pdf.GetPages())
                        {
                            var words = page.GetWords();
                            if (words != null)
                            {
                                extractedText += string.Join(" ", words.Select(w => w.Text)) + " ";
                            }
                        }
                    }
                }
                extractedText = extractedText.Trim();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = $"Erreur lors de la lecture du PDF : {ex.Message}" });
            }

            // --- INTERACTION AVEC L'IA (OLLAMA) ---
            try
            {
                // On prépare le prompt pour forcer Llama 3 à extraire uniquement du JSON propre
                var prompt = $"Tu es un expert en Recrutement et Data Science. Analyse le texte brut du CV suivant et extrais les informations sous forme d'un objet JSON strict en FRANCAIS avec les clés exactes suivantes : " +
                             $"'CandidateName' (String), 'Email' (String), 'Education' (String), 'Experiences' (String), 'Skills' (String), 'Languages' (String), 'AiSummary' (Résumé de 3 lignes max)." +
                             $"Ne renvoie AUCUN texte d'introduction ni de conclusion, donne UNIQUEMENT le JSON.\n\nTexte du CV :\n{extractedText}";

                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromMinutes(3); // On laisse le temps à l'IA de réfléchir

                    // Payload pour l'API locale d'Ollama
                    var payload = new
                    {
                        model = "llama3",
                        prompt = prompt,
                        stream = false,
                        format = "json" // On force Ollama à structurer sa réponse en JSON
                    };

                    var jsonPayload = JsonSerializer.Serialize(payload);
                    var content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");

                    // Appel de l'API locale d'Ollama (port par défaut : 11434)
                    var response = await httpClient.PostAsync("http://localhost:11434/api/generate", content);

                    if (!response.IsSuccessStatusCode)
                        return StatusCode(500, new { error = "Ollama a rencontré une erreur lors de l'analyse." });

                    var responseString = await response.Content.ReadAsStringAsync();
                    var ollamaResult = JsonSerializer.Deserialize<OllamaResponse>(responseString);

                    // On désérialise le JSON généré par l'IA pour l'injecter dans notre modèle Cv
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var iaCv = JsonSerializer.Deserialize<Cv>(ollamaResult.response, options);

                    // Ajout de la date de téléversement
                    iaCv.UploadedAt = DateTime.UtcNow;

                    // Sauvegarde dans PostgreSQL !
                    _context.Cvs.Add(iaCv);
                    await _context.SaveChangesAsync();

                    // Renvoi du vrai résultat extrait par l'IA au frontend Vue 3
                    return Ok(iaCv);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERREUR IA] : {ex.ToString()}");
                return StatusCode(500, new { error = $"Erreur lors de l'analyse par l'IA : {ex.Message}" });
            }
        }
    }
    public class OllamaResponse
    {
        public string response { get; set; }
    }
}