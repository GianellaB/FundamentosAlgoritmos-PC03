# PC 03 - Fundamentos de Algoritmos

## EJERCICIO 1: VALIDADOR DE COMPROBANTE ELECTRÓNICO

### 1. Análisis del problema

**Descripción:**
Crear una función que valide el formato de un comprobante electrónico.

**Formato requerido:**
- Debe empezar con la letra B (Boleta) o F (Factura)
- Luego 3 dígitos
- Un guión (-)
- Finalmente 8 dígitos
- Ejemplo válido: `B123-00032123`

**Entrada:**
- Un string (cadena de texto) con el número de comprobante

**Salida:**
- `true` si el formato es válido
- `false` si el formato es inválido

**Validaciones necesarias:**
1. El valor no puede ser nulo o vacío
2. Debe tener exactamente el formato: letra + 3 dígitos + guión + 8 dígitos
3. La letra solo puede ser B o F
4. La serie (antes del guión) debe tener 4 caracteres
5. El correlativo (después del guión) debe tener 8 dígitos

---

### 3. Pseudocódigo
INICIO
// Declarar función ValidarComprobanteElectronico que recibe un string llamado numero
// Retorna un booleano (true/false)

SI numero ES nulo O numero ES vacío ENTONCES
RETORNAR false
FIN SI

// Quitar espacios en blanco
numero = numero.Trim()

// Definir el patrón de formato: letra (B/F) + 3 dígitos + guión + 8 dígitos
patron = "^[BF]\d{3}-\d{8}$"

SI numero NO coincide con el patron ENTONCES
RETORNAR false
FIN SI

// Separar la serie y el correlativo usando el guión
partes = numero.Split("-")
serie = partes[0]
correlativo = partes[1]

// Validar que la serie tenga 4 caracteres
SI serie.Length != 4 ENTONCES
RETORNAR false
FIN SI

// Validar que el correlativo tenga 8 caracteres
SI correlativo.Length != 8 ENTONCES
RETORNAR false
FIN SI

// Obtener la primera letra de la serie
letra = serie[0]

// Validar que la letra sea B o F
SI letra != "B" Y letra != "F" ENTONCES
RETORNAR false
FIN SI

// Si todas las validaciones son correctas
RETORNAR true

FIN


---

## EJERCICIO 2: CALCULADORA DE SLA

### 1. Análisis del problema

**Descripción:**
Calcular las horas laborales entre dos fechas para determinar si un ticket de soporte cumple con el Acuerdo de Nivel de Servicio (SLA).

**Entrada:**
- Fecha de creación del ticket
- Fecha de resolución del ticket

**Salida:**
- Mensaje mostrando las fechas
- Total de horas laborales transcurridas
- Estado del SLA: "Cumplido" o "Incumplido"

**Reglas del SLA:**
- Jornada laboral: de 9:00 AM a 5:00 PM (8 horas diarias)
- Se excluyen los fines de semana (sábado y domingo)
- El SLA se cumple si las horas laborales son **menos de 8 horas**
- Si son 8 horas o más, se considera incumplido

**Consideraciones especiales:**
- Si la resolución es antes de la creación → 0 horas
- Si la creación es fuera del horario laboral → se ajusta al siguiente inicio de jornada
- Si cae en fin de semana → se salta al siguiente día laboral

---

### 3. Pseudocódigo
INICIO

// Función principal CalcularSLA que recibe fechaCreacion y fechaResolucion

// Mostrar las fechas
Mostrar "Creación: " + fechaCreacion + " (" + nombreDia + ")"
Mostrar "Resolución: " + fechaResolucion + " (" + nombreDia + ")"

// Calcular horas laborales
horas = CalcularHorasLaborales(fechaCreacion, fechaResolucion)

// Determinar estado del SLA
SI horas < 8 ENTONCES
estado = "Cumplido"
SINO
estado = "Incumplido"
FIN SI

// Mostrar resultado
Mostrar "Salida: " + estado + " (Horas laborales: " + detalle + " = " + horas + "h)"

FIN

// Función auxiliar para calcular horas laborales
FUNCION CalcularHorasLaborales(inicio, fin)

SI inicio >= fin ENTONCES
RETORNAR 0
FIN SI

horasTotales = 0
fechaActual = inicio

// Ajustar fecha de inicio al horario laboral
SI fechaActual ES fin de semana ENTONCES
fechaActual = SiguienteDiaLaboral(fechaActual)
fechaActual = AjustarA9AM(fechaActual)
SINO
SI fechaActual.Hora < 9 ENTONCES
fechaActual = AjustarA9AM(fechaActual)
SINO SI fechaActual.Hora >= 17 ENTONCES
fechaActual = SiguienteDiaLaboral(fechaActual)
fechaActual = AjustarA9AM(fechaActual)
FIN SI
FIN SI

// Calcular horas día por día
MIENTRAS fechaActual < fin HACER

SI fechaActual ES fin de semana ENTONCES
fechaActual = SiguienteDiaLaboral(fechaActual)
fechaActual = AjustarA9AM(fechaActual)
CONTINUAR
FIN SI

// Definir fin del día laboral (5 PM)
finDia = fechaActual con hora 17:00
finActual = EL MENOR ENTRE fin Y finDia

// Sumar horas del día
horasTotales = horasTotales + (finActual - fechaActual).TotalHours

SI finActual == fin ENTONCES
SALIR DEL BUCLE
FIN SI

// Pasar al siguiente día laboral
fechaActual = SiguienteDiaLaboral(fechaActual)
fechaActual = AjustarA9AM(fechaActual)

FIN MIENTRAS

RETORNAR Math.Round(horasTotales, 2)

FIN FUNCION


## CÓDIGO EN C#

El código completo se encuentra en los siguientes archivos:
- `Program.cs`
- `Ejercicios/ValidadorComprobante.cs`
- `Ejercicios/CalculadoraSLA.cs`