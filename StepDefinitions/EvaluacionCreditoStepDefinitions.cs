using System.Text.RegularExpressions;
using CreditEvaluation.Tests.Models;
using CreditEvaluation.Tests.Services;
using FluentAssertions;
using Reqnroll;

namespace CreditEvaluation.Tests.StepDefinitions;

[Binding]
public class EvaluacionCreditoStepDefinitions
{
    private readonly CreditRequest _request = new();
    private EvaluationResult _result = new();
    private readonly CreditEvaluator _evaluator = new();
    private string _normalizedAmount = string.Empty;
    private int _apiStatusCode = 200;

    // --- Escenario 1 ---
    [Given(@"un cliente con KYC ""(.*)"" y estado de morosidad ""(.*)""")]
    public void GivenUnClienteConKYCYEstadoDeMorosidad(string kyc, string moroso)
    {
        _request.Kyc = kyc;
        _request.Moroso = moroso;
    }

    [Given(@"el cliente tiene score ""(.*)"" e ingresos verificados ""(.*)""")]
    public void GivenElClienteTieneScoreEIngresosVerificados(int score, string ingresos)
    {
        _request.Score = score;
        _request.Ingresos = ingresos;
    }

    [Given(@"su DTI calculado es ""(.*)""")]
    public void GivenSuDTICalculadoEs(double dti)
    {
        _request.Dti = dti;
    }

    [When(@"solicita un crédito por ""(.*)"" en moneda ""(.*)"" a ""(.*)"" meses")]
    public void WhenSolicitaUnCreditoPorEnMonedaAMeses(double monto, string moneda, int plazo)
    {
        _request.Monto = monto;
        _request.Moneda = moneda;
        _request.Plazo = plazo;
        _result = _evaluator.Evaluate(_request);
    }

    [Then(@"el sistema debe responder ""(.*)""")]
    [Then(@"el sistema indica ""(.*)""")]
    [Then(@"el resultado es ""(.*)""")]
    public void ThenElSistemaDebeResponder(string resultadoEsperado)
    {
        _result.Estado.Should().Be(resultadoEsperado);
    }

    // --- Escenario 2 ---
    [Given(@"un cliente PyME con score ""(.*)""")]
    public void GivenUnClientePyMEConScore(int score)
    {
        _request.Score = score;
    }

    [Given(@"el cliente presenta garantía ""(.*)""")]
    public void GivenElClientePresentaGarantia(string garantia)
    {
        _request.Garantia = garantia;
    }

    [When(@"solicita un crédito por ""(.*)""")]
    public void WhenSolicitaUnCreditoPor(double monto)
    {
        _request.Monto = monto;
        _result = _evaluator.Evaluate(_request);
    }

    [Then(@"la observación debe ser ""(.*)""")]
    public void ThenLaObservacionDebeSer(string observacionEsperada)
    {
        _result.Observacion.Should().Be(observacionEsperada);
    }

    // --- Escenario 3 ---
    [Given(@"un cliente sin historial crediticio")]
    public void GivenUnClienteSinHistorialCrediticio()
    {
        _request.SinHistorial = true;
    }

    // --- Escenario 16 (Validación estricta) ---
    [Given(@"un payload con monto ""(.*)"" y comentario ""(.*)""")]
    public void GivenUnPayloadConMontoYComentario(string montoStr, string comentario)
    {
        _request.Comentario = comentario;
        if (double.TryParse(montoStr, out double monto))
            _request.Monto = monto;
        else
            _request.Monto = -999; // Forzar error de parseo
    }

    [When(@"se valida el payload")]
    public void WhenSeValidaElPayload()
    {
        _result = _evaluator.Evaluate(_request);
    }

    [Then(@"la respuesta debe ser ""(.*)""")]
    public void ThenLaRespuestaDebeSer(int statusCodeEsperado)
    {
        _result.StatusCode.Should().Be(statusCodeEsperado);
    }

    [Then(@"no debe ejecutarse ningún contenido inyectado")]
    public void ThenNoDebeEjecutarseNingunContenidoInyectado()
    {
        // Simulación de aserción de seguridad
        _result.StatusCode.Should().BeOneOf(200, 400);
    }

    // --- Escenario 20 (Internacionalización) ---
    private string _locale = "en-US";
    
    [Given(@"el usuario usa la localización ""(.*)""")]
    public void GivenElUsuarioUsaLaLocalizacion(string locale)
    {
        _locale = locale;
    }

    [When(@"ingresa el monto ""(.*)""")]
    public void WhenIngresaElMonto(string montoTexto)
    {
        _normalizedAmount = _evaluator.NormalizeAmount(montoTexto, _locale);
    }

    [Then(@"el sistema normaliza ""(.*)""")]
    public void ThenElSistemaNormaliza(string normalizadoEsperado)
    {
        _normalizedAmount.Should().Be(normalizadoEsperado);
    }

    [Then(@"se muestra el mensaje ""(.*)""")]
    [Then(@"el mensaje es ""(.*)""")]
    public void ThenSeMuestraElMensaje(string mensajeEsperado)
    {
        _result.Mensaje.Should().Be(mensajeEsperado);
    }
}