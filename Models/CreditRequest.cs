namespace CreditEvaluation.Tests.Models;

public class CreditRequest
{
    public string Kyc { get; set; } = "Completo";
    public string Moroso { get; set; } = "No";
    public int Score { get; set; } = 800;
    public string Ingresos { get; set; } = "Sí";
    public double Dti { get; set; } = 0;
    public double Monto { get; set; }
    public string Moneda { get; set; } = "USD";
    public int Plazo { get; set; }
    public string Garantia { get; set; } = "ninguna";
    public bool SinHistorial { get; set; }
    public string Comentario { get; set; } = string.Empty;
}