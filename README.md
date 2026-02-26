# Proyecto de Pruebas Automatizadas - Evaluación de Crédito

Este proyecto contiene las pruebas automatizadas para el sistema de Evaluación de Crédito, implementado utilizando **.NET 8**, **Reqnroll** (el sucesor de SpecFlow) y **xUnit**.

## Estructura del Proyecto

El proyecto sigue una arquitectura limpia separando las responsabilidades:

*   **`Features/`**: Contiene los archivos `.feature` escritos en Gherkin que describen el comportamiento esperado del sistema.
*   **`StepDefinitions/`**: Contiene las clases en C# que mapean los pasos de Gherkin a código ejecutable.
*   **`Models/`**: Contiene las clases de datos (POCOs) utilizadas para transportar información entre los pasos y la lógica de negocio.
*   **`Services/`**: Contiene el SUT (System Under Test), en este caso `CreditEvaluator.cs`, que simula la lógica de negocio para que las pruebas puedan ejecutarse.

## Requisitos Previos

*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.
*   Visual Studio Code.
*   Extensión de VS Code: **.NET Core Test Explorer** (ID: `formulahendry.dotnet-test-explorer`).

## Cómo ejecutar el proyecto en VS Code

### 1. Restaurar dependencias y compilar

Abre una terminal en VS Code (`Ctrl + \``) en la raíz del proyecto y ejecuta:

```bash
dotnet restore
dotnet build
```

### 2. Ejecutar las pruebas desde la terminal

Para correr todos los escenarios de Reqnroll, ejecuta el siguiente comando:

```bash
dotnet test
```

### 3. Ejecutar las pruebas desde la interfaz gráfica (Test Explorer)

1.  Asegúrate de tener instalada la extensión **.NET Core Test Explorer**.
2.  En la barra lateral izquierda de VS Code, haz clic en el ícono del matraz (flask) llamado "Testing".
3.  Verás un árbol con todas las pruebas descubiertas en el proyecto.
4.  Puedes hacer clic en el botón de "Play" (Run Tests) en la parte superior del panel para ejecutar todas las pruebas, o ejecutar pruebas individuales haciendo clic en el botón de "Play" junto a cada escenario.

## Notas sobre la implementación

*   Se han implementado validaciones estrictas para inyección SQL y reglas de negocio complejas (DTI, Score, Garantías PyME).
*   Los escenarios de infraestructura (timeouts, errores 500, JWT, etc.) están implementados como "Mock Steps" en `EvaluacionCreditoStepDefinitions.cs` para demostrar la estructura, ya que en un entorno real requerirían integración con APIs o bases de datos reales.