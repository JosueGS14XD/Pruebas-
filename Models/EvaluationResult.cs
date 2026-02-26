namespace CreditEvaluation.Tests.Models;

public class EvaluationResult
{
    public string Estado { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public string Observacion { get; set; } = string.Empty;
    public int StatusCode { get; set; } = 200;
    public bool RequiereRollback { get; set; }
    public bool AuditoriaRegistrada { get; set; }
}