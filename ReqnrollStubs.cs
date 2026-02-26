using Reqnroll;

namespace CreditEvaluation.Tests.StepDefinitions;

[Binding]
public class ReqnrollStubs
{
    // --- Mock Steps para los demás escenarios de infraestructura/arquitectura ---
    // Nota: En un entorno real, estos interactuarían con APIs, colas (RabbitMQ/Kafka) o BD.
    [Given(@"el Buró de Crédito responde con timeout")]
    [Given(@"el Buró de Crédito devuelve error 500")]
    [Given(@"el Motor de Scoring está no disponible")]
    [Given(@"el Core falla al crear la línea")]
    [Given(@"la UI requiere un token CSRF válido")]
    [Given(@"un JWT expirado y revocado")]
    public void GivenMockInfrastructureStepsNoParams() { /* Setup Mock */ }

    [Given(@"la evaluación da como resultado ""(.*)""")]
    [Given(@"una solicitud enviada con Idempotency-Key ""(.*)""")]
    [Given(@"un aprobador realiza la decisión ""(.*)""")]
    [Given(@"la solicitud ""(.*)"" fue aprobada")]
    [Given(@"el usuario no tiene el rol requerido ""(.*)""")]
    [Given(@"el usuario tiene permiso sobre el cliente ""(.*)""")]
    [Given(@"un cliente envía (\d+) solicitudes por minuto")]
    public void GivenMockInfrastructureStepsOneParam(string p0) { /* Setup Mock */ }

    [Given(@"la solicitud ""(.*)"" tiene versión ""(.*)""")]
    [Given(@"el cliente ""(.*)"" tiene una línea activa de ""(.*)""")]
    [Given(@"un archivo ""(.*)"" con MIME ""(.*)""")]
    public void GivenMockInfrastructureStepsTwoParams(string p0, string p1) { /* Setup Mock */ }

    [When(@"se procesa la evaluación")]
    [When(@"se procesa la solicitud")]
    [When(@"se completa la operación")]
    [When(@"la misma solicitud se envía nuevamente")]
    [When(@"confirma la decisión")]
    [When(@"se intenta adjuntar")]
    [When(@"se envía la notificación")]
    [When(@"intenta aprobar una solicitud")]
    [When(@"se envía un POST sin token")]
    [When(@"se alcanza el límite")]
    [When(@"se intenta crear una solicitud")]
    public void WhenMockInfrastructureStepsNoParams() { /* Execute Mock */ }

    [When(@"Analista A guarda con If-Match ""(.*)""")]
    [When(@"Analista B guarda con If-Match ""(.*)""")]
    [When(@"se ingresan ""(.*)"" solicitudes en paralelo")]
    [When(@"intenta acceder al cliente ""(.*)""")]
    public void WhenMockInfrastructureStepsOneParam(string p0) { /* Execute Mock */ }

    [Then(@"el sistema aplica reintentos y política degradada")]
    [Then(@"registra auditoría del evento")]
    [Then(@"el sistema aplica reintentos sin duplicar evaluaciones")]
    [Then(@"la solicitud se agrega a la cola para procesamiento diferido")]
    [Then(@"se notifica al analista")]
    [Then(@"el sistema realiza rollback")]
    [Then(@"no debe quedar una línea huérfana")]
    [Then(@"solo debe procesarse una vez")]
    [Then(@"la segunda respuesta devuelve el mismo identificador de operación")]
    [Then(@"se guarda quién, cuándo, motivo y evidencia")]
    [Then(@"la plantilla no debe exponer información sensible")]
    [Then(@"la API responde con 403 Forbidden")]
    [Then(@"debe recibir 403 ó 404 y registrarse el intento")]
    [Then(@"la UI responde 403")]
    [Then(@"la API responde 429 y el sistema se mantiene estable")]
    [Then(@"la API responde 401 Unauthorized")]
    public void ThenMockInfrastructureStepsNoParams() { /* Assert Mock */ }

    [Then(@"uno debe guardar y el otro recibir ""(.*)""")]
    [Then(@"el sistema aplica la política ""(.*)""")]
    [Then(@"el resultado debe ser ""(.*)""")]
    [Then(@"el sistema responde ""(.*)""")]
    [Then(@"se muestra ""(.*)""")]
    [Then(@"muestra el mensaje ""(.*)""")]
    public void ThenMockInfrastructureStepsOneParam(string p0) { /* Assert Mock */ }
}