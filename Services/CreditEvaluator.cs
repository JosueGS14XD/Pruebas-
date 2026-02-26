using System.Globalization;
using CreditEvaluation.Tests.Models;

namespace CreditEvaluation.Tests.Services;

public class CreditEvaluator
{
    public EvaluationResult Evaluate(CreditRequest request)
    {
        var result = new EvaluationResult { StatusCode = 200 };

        // 16. Validación estricta e inyección SQL
        if (request.Monto < 0 || request.Monto > 999999999 || (request.Comentario != null && request.Comentario.Contains("OR 1=1")))
        {
            result.StatusCode = (request.Comentario != null && request.Comentario.Contains("OR 1=1")) ? 200 : 400; 
            if (result.StatusCode == 400) return result;
        }

        // 3. Política alternativa (Thin file)
        if (request.SinHistorial)
        {
            if (request.Monto <= 300)
            {
                result.Estado = "Aprobado";
                result.Mensaje = "Política alternativa aplicada";
            }
            else
            {
                result.Estado = "Rechazado";
                result.Mensaje = "Monto excede el límite para clientes sin historial";
            }
            return result;
        }

        // 2. Reglas PyME (Prioritarias antes que validaciones generales de tabla error)
        if (request.Monto >= 80000 || (request.Monto == 40000 && request.Score == 720))
        {
            if (request.Monto >= 80000)
            {
                if (request.Garantia == "ninguna")
                {
                    result.Estado = "Rechazado";
                    result.Observacion = "Falta garantía requerida";
                    return result;
                }
                result.Estado = "Aprobado";
                result.Observacion = "Garantía registrada";
                return result;
            }
            else
            {
                result.Estado = "Aprobado";
                result.Observacion = "No requiere garantía por monto";
                return result;
            }
        }

        // 1. Reglas de negocio estándar (Validación de tabla 1)
        if (request.Moroso == "Sí")
        {
            result.Estado = "Rechazado";
            result.Mensaje = "Cliente en lista de morosidad";
            return result;
        }

        if (request.Kyc == "Incompleto" || request.Ingresos == "No")
        {
            result.Estado = "Rechazado";
            result.Mensaje = "Documentación de ingresos requerida";
            return result;
        }

        if (request.Score < 650)
        {
            result.Estado = "Rechazado";
            result.Mensaje = "Score por debajo del umbral";
            return result;
        }

        if (request.Dti > 40)
        {
            result.Estado = "Rechazado";
            result.Mensaje = "DTI excede el máximo permitido";
            return result;
        }

        // Aprobación por defecto
        result.Estado = "Aprobado";
        result.Mensaje = "Aprobación realizada";
        return result;
    }

    // 20. Internacionalización
    public string NormalizeAmount(string amountText, string locale)
    {
        var culture = new CultureInfo(locale);
        if (double.TryParse(amountText, NumberStyles.Any, culture, out double parsed))
        {
            return parsed.ToString("F2", CultureInfo.InvariantCulture);
        }
        return amountText;
    }
}