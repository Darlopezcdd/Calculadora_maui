# Calculadora_maui

Aplicación móvil y de escritorio multiplataforma de **Calculadora Básica** desarrollada en **.NET MAUI** para la materia de **Aplicaciones Móviles** (Universidad Técnica del Norte — Carrera de Software).

## Funcionalidades

- Ingreso de dos operandos numéricos (`Número 1` y `Número 2`) con soporte para coma (`,`) y punto (`.`) decimal.
- Operaciones aritméticas básicas:
  - Suma (`+`)
  - Resta (`-`)
  - Multiplicación (`×`)
  - División (`÷`)
- Validación de entradas vacías o no numéricas.
- Validación de división para cero.

## Estructura principal

- `MauiApp1/MainPage.xaml`: Interfaz gráfica de la calculadora (`Entry`, `Grid`, `Button`, `Label`).
- `MauiApp1/MainPage.xaml.cs`: Lógica de cálculo, normalización de números y validaciones.

## Ejecución

Abrir `MauiApp1.slnx` en Visual Studio o ejecutar desde CLI:

```bash
dotnet build MauiApp1/MauiApp1.csproj -f net11.0-windows10.0.19041.0
```
