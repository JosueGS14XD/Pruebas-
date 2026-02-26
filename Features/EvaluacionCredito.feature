Feature: Evaluación de Crédito
  El sistema debe evaluar solicitudes de crédito considerando reglas de negocio,
  políticas de riesgo, validaciones de seguridad, integraciones y consistencia operativa.

  ###########################################################################
  # 1. Validación de monto, score y DTI con mensajes adecuados
  ###########################################################################
  Scenario Outline: Validación de monto, score y DTI con mensajes adecuados
    Given un cliente con KYC "<kyc>" y estado de morosidad "<moroso>"
    And el cliente tiene score "<score>" e ingresos verificados "<ingresos>"
    And su DTI calculado es "<dti>"
    When solicita un crédito por "<monto>" en moneda "<moneda>" a "<plazo>" meses
    Then el sistema debe responder "<resultado>"
    And se muestra el mensaje "<mensaje>"

    Examples:
      | kyc       | moroso | score | ingresos | dti   | monto    | moneda | plazo | resultado | mensaje                                  |
      | Completo  | No     | 650   | Sí       | 40    | 1500     | USD    | 12    | Aprobado  | Aprobación realizada                      |
      | Completo  | No     | 649   | Sí       | 35    | 1500     | USD    | 12    | Rechazado | Score por debajo del umbral               |
      | Completo  | Sí     | 720   | Sí       | 20    | 5000     | USD    | 12    | Rechazado | Cliente en lista de morosidad             |
      | Incompleto| No     | 700   | No       | 25    | 3000     | USD    | 12    | Rechazado | Documentación de ingresos requerida       |
      | Completo  | No     | 710   | Sí       | 40.1  | 3000     | USD    | 12    | Rechazado | DTI excede el máximo permitido            |

  ###########################################################################
  # 2. Requerimiento de garantías para PyME
  ###########################################################################
  Scenario Outline: Requerimiento de garantías para PyME
    Given un cliente PyME con score "<score>"
    And el cliente presenta garantía "<garantia>"
    When solicita un crédito por "<monto>"
    Then el sistema indica "<resultado>"
    And la observación debe ser "<observacion>"

    Examples:
      | score | garantia | monto | resultado | observacion                    |
      | 700   | hipoteca | 80000 | Aprobado  | Garantía registrada            |
      | 700   | ninguna  | 80000 | Rechazado | Falta garantía requerida       |
      | 720   | prenda   | 40000 | Aprobado  | No requiere garantía por monto |

  ###########################################################################
  # 3. Política alternativa para cliente sin historial
  ###########################################################################
  Scenario Outline: Política alternativa para cliente sin historial (thin file)
    Given un cliente sin historial crediticio
    When solicita un crédito por "<monto>"
    Then el resultado es "<resultado>"
    And el mensaje es "<mensaje>"

    Examples:
      | monto | resultado | mensaje                                         |
      | 300   | Aprobado  | Política alternativa aplicada                    |
      | 800   | Rechazado | Monto excede el límite para clientes sin historial |

  ###########################################################################
  # 4. Timeout del Buró con política degradada
  ###########################################################################
  Scenario: Timeout del Buró con política degradada
    Given el Buró de Crédito responde con timeout
    When se procesa la evaluación
    Then el sistema aplica reintentos y política degradada
    And registra auditoría del evento

  ###########################################################################
  # 5. Error 5xx del Buró
  ###########################################################################
  Scenario: Error 5xx del Buró
    Given el Buró de Crédito devuelve error 500
    When se procesa la evaluación
    Then el sistema aplica reintentos sin duplicar evaluaciones
    And muestra el mensaje "Servicio temporalmente no disponible"

  ###########################################################################
  # 6. Motor de scoring caído
  ###########################################################################
  Scenario: Motor de scoring caído (procesamiento diferido)
    Given el Motor de Scoring está no disponible
    When se procesa la solicitud
    Then la solicitud se agrega a la cola para procesamiento diferido
    And se notifica al analista

  ###########################################################################
  # 7. Aprobación exitosa pero falla creación en Core
  ###########################################################################
  Scenario: Aprobación exitosa pero falla la creación en Core (rollback)
    Given la evaluación da como resultado "Aprobado"
    And el Core falla al crear la línea
    When se completa la operación
    Then el sistema realiza rollback
    And no debe quedar una línea huérfana

  ###########################################################################
  # 8. Idempotencia en creación de línea
  ###########################################################################
  Scenario: Idempotencia en creación de línea
    Given una solicitud enviada con Idempotency-Key "ABC-123"
    When la misma solicitud se envía nuevamente
    Then solo debe procesarse una vez
    And la segunda respuesta devuelve el mismo identificador de operación

  ###########################################################################
  # 9. Edición simultánea con ETag
  ###########################################################################
  Scenario: Dos analistas editan la misma solicitud (control de versiones/ETag)
    Given la solicitud "SOL-001" tiene versión "v5"
    When Analista A guarda con If-Match "v5"
    And Analista B guarda con If-Match "v5"
    Then uno debe guardar y el otro recibir "412 Precondition Failed"

  ###########################################################################
  # 10. Varias asignaciones simultáneas para el mismo cliente
  ###########################################################################
  Scenario Outline: Varias asignaciones simultáneas a un mismo cliente
    Given el cliente "<clienteId>" tiene una línea activa de "<montoActivo>"
    When se ingresan "<solicitudes>" solicitudes en paralelo
    Then el sistema aplica la política "<politica>"
    And el resultado debe ser "<resultado>"

    Examples:
      | clienteId | montoActivo | solicitudes | politica            | resultado                  |
      | C-100     | 3000        | 3           | única línea         | Solo una solicitud aprobada |
      | C-200     | 0           | 2           | acumulación controlada | Tope de exposición ok     |

  ###########################################################################
  # 11. Auditoría de decisiones
  ###########################################################################
  Scenario: Registro de auditoría tras aprobación y rechazo
    Given un aprobador realiza la decisión "Aprobado"
    When confirma la decisión
    Then se guarda quién, cuándo, motivo y evidencia

  ###########################################################################
  # 12. Validación de archivos adjuntos
  ###########################################################################
  Scenario Outline: Validación de archivos adjuntos
    Given un archivo "<archivo>" con MIME "<mime>"
    When se intenta adjuntar
    Then el sistema responde "<resultado>"
    And se muestra "<mensaje>"

    Examples:
      | archivo            | mime                        | resultado | mensaje                          |
      | dni_cliente.pdf    | application/pdf             | Aceptado  | Archivo adjuntado correctamente  |
      | ingreso.jpeg       | image/jpeg                  | Aceptado  | Archivo adjuntado correctamente  |
      | script.js          | application/javascript      | Rechazado | Tipo de archivo no permitido     |
      | sueldo.exe         | application/x-msdos-program | Rechazado | Tipo de archivo no permitido     |

  ###########################################################################
  # 13. Notificación sin exponer PII
  ###########################################################################
  Scenario: Notificación al cliente sin exponer PII
    Given la solicitud "SOL-002" fue aprobada
    When se envía la notificación
    Then la plantilla no debe exponer información sensible

  ###########################################################################
  # 14. Acceso sin rol apropiado
  ###########################################################################
  Scenario: Acceso sin rol apropiado (403 Forbidden)
    Given el usuario no tiene el rol requerido "Aprobador"
    When intenta aprobar una solicitud
    Then la API responde con 403 Forbidden

  ###########################################################################
  # 15. Acceso a recursos de otro cliente (BOLA)
  ###########################################################################
  Scenario: Acceso a recursos de otro cliente (BOLA)
    Given el usuario tiene permiso sobre el cliente "C-100"
    When intenta acceder al cliente "C-999"
    Then debe recibir 403 ó 404 y registrarse el intento

  ###########################################################################
  # 16. Validación estricta e inyección
  ###########################################################################
  Scenario Outline: Validación estricta de campos numéricos y escape de entradas
    Given un payload con monto "<monto>" y comentario "<coment>"
    When se valida el payload
    Then la respuesta debe ser "<estatus>"
    And no debe ejecutarse ningún contenido inyectado

    Examples:
      | monto    | coment        | estatus |
      | -1       | ok            | 400     |
      | 1e20     | ok            | 400     |
      | abc      | ok            | 400     |
      | 1000     | ' OR 1=1 --   | 200     |
      | 1000.999 | prueba redondeo | 200   |

  ###########################################################################
  # 17. Protección CSRF
  ###########################################################################
  Scenario: Protección CSRF en UI
    Given la UI requiere un token CSRF válido
    When se envía un POST sin token
    Then la UI responde 403

  ###########################################################################
  # 18. Rate Limit
  ###########################################################################
  Scenario: Límite de tasa en la API (429 Too Many Requests)
    Given un cliente envía 200 solicitudes por minuto
    When se alcanza el límite
    Then la API responde 429 y el sistema se mantiene estable

  ###########################################################################
  # 19. JWT expirado y revocación
  ###########################################################################
  Scenario: JWT expirado y revocado (401 Unauthorized)
    Given un JWT expirado y revocado
    When se intenta crear una solicitud
    Then la API responde 401 Unauthorized

  ###########################################################################
  # 20. Internacionalización en montos
  ###########################################################################
  Scenario Outline: Separadores decimales y de miles
    Given el usuario usa la localización "<locale>"
    When ingresa el monto "<montoTexto>"
    Then el sistema normaliza "<normalizado>"

    Examples:
      | locale | montoTexto | normalizado |
      | es-EC  | 1.234,50   | 1234.50     |
      | en-US  | 1,234.50   | 1234.50     |