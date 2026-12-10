# frmPrestamos - Biblioteca

**Nombre:** Rotciv Ozuna

**Matricula:** 2025-2501

**Fecha:** 10/12/2026

---

Aplicación de Windows Forms (C#) que registra el préstamo de un libro y cobra mora si se entrega tarde.

## Reglas
- Fecha límite = fecha del préstamo + días.
- Mora = RD$25 por cada día de retraso, sumada en un acumulador.

## Botones
- **Prestar:** valida los datos, muestra la fecha límite y bloquea los campos.
- **Devolver:** valida la fecha de devolución, pide confirmación, calcula retraso y mora, la acumula y desbloquea los campos.
- **Salir:** pide confirmación Sí/No y cierra.

## Validaciones (ErrorProvider)
- Estudiante: no vacío y solo letras.
- Código: exactamente 4 dígitos.
- Título: no vacío.
- Días: número entre 1 y 15.
- Devolución: no anterior a la fecha del préstamo.

## Mensajes (MessageBox)
- **Error:** hay campos inválidos.
- **Warning:** devolver sin préstamo registrado, o entrega con retraso.
- **Question:** confirmar devolución y salida.
- **Information:** días de retraso y mora a pagar.

## Ejemplo
Préstamo el 10/12 por 5 días, límite el 15/12. Devuelto el 18/12: 3 días de retraso, mora RD$75.00.

## Capturas

![Captura 1](Capturas/final1.png)

![Captura 2](Capturas/final2.png)

![Captura 3](Capturas/final3.png)

![Captura 4](Capturas/final4.png)

![Captura 5](Capturas/final5.png)
