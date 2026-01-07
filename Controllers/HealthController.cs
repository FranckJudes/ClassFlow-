using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClassFlow.Data;

namespace ClassFlow.Controllers
{
    /// <summary>
    /// Contrôleur pour les health checks
    /// Utilisé par UptimeRobot pour maintenir l'application active sur Render (free tier)
    /// </summary>
    [ApiController]
    [AllowAnonymous] // Accessible sans authentification pour UptimeRobot
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HealthController> _logger;

        public HealthController(ApplicationDbContext context, ILogger<HealthController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Endpoint de health check simple pour maintenir l'application éveillée
        /// À configurer dans UptimeRobot avec une vérification toutes les 5 minutes
        /// </summary>
        [HttpGet("healthz")]
        [HttpGet("ping")]
        public async Task<IActionResult> HealthCheck()
        {
            try
            {
                // Vérifier que la base de données est accessible
                var canConnect = await _context.Database.CanConnectAsync();
                
                if (canConnect)
                {
                    _logger.LogInformation("Health check successful at {Time}", DateTime.UtcNow);
                    return Ok(new
                    {
                        status = "healthy",
                        timestamp = DateTime.UtcNow,
                        database = "connected"
                    });
                }
                else
                {
                    _logger.LogWarning("Health check failed: database not connected");
                    return StatusCode(503, new
                    {
                        status = "unhealthy",
                        timestamp = DateTime.UtcNow,
                        database = "disconnected"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check error");
                return StatusCode(503, new
                {
                    status = "error",
                    timestamp = DateTime.UtcNow,
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Endpoint simple de ping sans vérification de base de données
        /// Plus rapide, pour les services de monitoring externes
        /// </summary>
        [HttpGet]
        public IActionResult Ping()
        {
            return Ok(new
            {
                status = "ok",
                timestamp = DateTime.UtcNow
            });
        }
    }
}

