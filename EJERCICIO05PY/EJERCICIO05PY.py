def ejer1():


# Solicitar el precio del producto
precio = float(input("Ingresa el precio del producto: "))

# Solicitar el código de descuento
print("Código de descuento:")
print("1 - Estudiante (10%)")
print("2 - Empleado (15%)")
print("3 - Cliente frecuente (20%)")
codigo = int(input("Ingresa el código de descuento (1, 2, 3): "))

# Asignar descuento base según el código
if codigo == 1:
    descuento = 0.10
elif codigo == 2:
    descuento = 0.15
elif codigo == 3:
    descuento = 0.20
else:
    descuento = 0
    print("Código no válido. No se aplicará descuento base.")

# Aplicar el descuento base
precio_con_descuento = precio * (1 - descuento)

# Aplicar descuento adicional si el precio original es mayor a 500
if precio > 500:
    precio_con_descuento *= 0.95  # 5% adicional

# Mostrar el precio final con 2 decimales
print(f"El precio final con descuento es: ${precio_con_descuento:.2f}")

def ejer2():

# Solicitar al usuario ingresar una nota
try:
    nota = int(input("Ingrese una nota entre 0 y 20: "))
    
    # Validar que la nota esté en el rango permitido
    if nota < 0 or nota > 20:
        print("Error: La nota debe estar entre 0 y 20.")
    else:
        # Clasificación con switch (usamos match-case en Python 3.10+)
        match nota:
            case _ if 0 <= nota <= 10:
                print("Desaprobado")
            case _ if 11 <= nota <= 13:
                print("Regular")
            case _ if 14 <= nota <= 17:
                print("Bueno")
            case _ if 18 <= nota <= 20:
                print("Excelente")

        # Evaluaciones adicionales
        if nota >= 14 and nota % 2 == 0:
            print("Buen desempeño con nota par")
        
        if nota % 2 != 0 or nota < 11:
            print("Necesita reforzar")
        
        # Calcular y mostrar raíz cuadrada (1 decimal) y potencia al cubo
        raiz = round(nota ** 0.5, 1)
        cubo = nota ** 3
        print(f"Raíz cuadrada: {raiz}")
        print(f"Potencia al cubo: {cubo}")

except ValueError:
    print("Error: Ingrese un número entero válido.")


ejer1()

