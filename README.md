# Cuerpo Hot - Formulario de Inscripción Mensual

* **Estudiante:** Kelvin Isaac Adames Mota
* **Matrícula:** 2026-0029
* **Materia:** Programación Básica

## Descripción del programa
Aplicación de escritorio desarrollada en C# con Windows Forms que automatiza el registro y cálculo de pagos mensuales de los clientes del gimnasio FitZona. Permite seleccionar un plan de membresía, añadir servicios adicionales y aplicar descuentos o recargos según el método de pago elegido.

## Funcionamiento (Entrada, Proceso y Salida)

### Datos de entrada
* **Datos del cliente:** Nombre completo (`txtNombre`), teléfono (`txtTelefono`) y edad entre 14 y 80 años (`nudEdad`).
* **Plan (obligatorio, elegir uno):**
  * Básico: RD$ 1,200.00
  * Estándar: RD$ 1,800.00
  * Premium: RD$ 2,500.00
* **Servicios adicionales (opcionales, se habilitan al elegir un plan):**
  * Entrenador personal: RD$ 1,000.00
  * Casillero: RD$ 300.00
  * Clases de spinning: RD$ 500.00
* **Forma de pago (obligatorio, elegir una):**
  * Efectivo: 5% de descuento
  * Tarjeta: 3% de recargo
  * Transferencia: Sin cambio (0%)

### Proceso
1. Valida que el nombre, teléfono, plan y forma de pago no estén vacíos.
2. Calcula el subtotal sumando el valor del plan más los servicios adicionales marcados (`subtotal = plan + servicios`).
3. Calcula el descuento (5% si es efectivo) o el recargo (3% si es tarjeta) sobre el subtotal.
4. Obtiene el total final (`total = subtotal - descuento + recargo`).

### Salida
Muestra el panel de resumen (`pnlResumen`) con los montos formateados a dos decimales:
* Subtotal (`lblSubtotal`)
* Descuento (`lblDescuento`)
* Recargo (`lblRecargo`)
* Total a pagar (`lblTotal`)

## Capturas de pantalla

### 1. Estado inicial del formulario
*(Agrega aquí tu captura con los campos vacíos, servicios deshabilitados y el resumen oculto)*
[Estado inicial]
<img width="452" height="373" alt="image" src="https://github.com/user-attachments/assets/9e3f887d-fc6e-4c7b-a741-8576e2e2c786" />


### 2. Cálculo realizado
*(Agrega aquí tu captura con los datos llenos, opciones seleccionadas y el panel de resumen visible)*
[Cálculo realizado]
<img width="904" height="742" alt="Captura de pantalla 2026-12-03 190803" src="https://github.com/user-attachments/assets/ebfaae85-47fb-441c-b6c2-57b3384a0768" />
<img width="904" height="744" alt="Captura de pantalla 2026-12-03 190841" src="https://github.com/user-attachments/assets/cb7e03ec-f049-4a02-9da1-802403102e0f" />


### 3. Mensaje de validación
*(Agrega aquí tu captura mostrando la alerta al intentar calcular sin completar un campo obligatorio)*
[Mensaje de validación]
<img width="903" height="741" alt="Captura de pantalla 2026-12-03 191155" src="https://github.com/user-attachments/assets/4c0bacf6-3ca0-4081-bfde-d722abc93b0e" />
<img width="907" height="739" alt="Captura de pantalla 2026-12-03 191222" src="https://github.com/user-attachments/assets/415308a3-ef70-4655-ae09-1701f9a6130b" />
<img width="903" height="744" alt="Captura de pantalla 2026-12-03 191312" src="https://github.com/user-attachments/assets/f1b00684-3c24-4159-9cc2-49289d1d16f9" />
