//Clase que contiene el registro de lotes de productos (antes era el case 1)
static class RegistroProductos
{
    public static void RegistrarLote(List<Producto> productos)
    {
        //Mostrar encabezado para el ingreso de lote masivos de productos
        Console.Clear();
        Console.WriteLine("==========================================");
        Console.WriteLine("     INGRESO DE LOTE DE PRODUCTOS");
        Console.WriteLine("==========================================");

        //Validación del encargado del lote
        string encargadoLote = Producto.ValidarEncargado("Seleccione el encargado del lote:");
        int cantidadProductos = 0;
        while (true)
        {
            Console.Write("¿Cuántos productos deseas registrar en este lote?: ");
            if (int.TryParse(Console.ReadLine(), out cantidadProductos) && cantidadProductos > 0)
            {
                break;
            }
            Console.WriteLine("Error: Debe ingresar un número entero mayor que cero. Intente de nuevo.\n");
        }

        //Bucle para registrar cada producto en el lote
        for (int i = 0; i < cantidadProductos; i++)
        {
            Console.WriteLine($"\n--- Registro del producto {i + 1} de {cantidadProductos} ---");

            string codigoProducto = "";
            bool codigoValido = false;

            //Evitar que se repita el código del producto en el inventario
            while (!codigoValido)
            {
                codigoProducto = Producto.ValidarCodigo("Ingrese el código del producto: ");

                if (codigoProducto.Equals("SALIR", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (productos.Exists(p => p.Codigo.Equals(codigoProducto, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Error: El código del producto ya existe en el inventario. Intente con otro.");
                }
                else
                {
                    codigoValido = true;
                }
            }

            if (codigoProducto.Equals("SALIR", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            //Validación de otros campos del producto
            string nombreProducto = Producto.ValidarProducto("Ingrese el nombre del producto: ");
            string colorProducto = Producto.ValidarColor("Ingrese el color del producto: ");
            string tallaProducto = Producto.ValidarTalla("Ingrese la talla del producto: ");

            //Inserta el producto en la lista de productos
            productos.Add(new Producto
            {
                Codigo = codigoProducto,
                Nombre = nombreProducto,
                Color = colorProducto,
                Talla = tallaProducto,
                Encargado = encargadoLote,
                FechaRegistro = DateTime.Now,
                CantidadPedido = "",
                CantidadProducida = "",
                CantidadDefectuosa = ""
            });

            Console.WriteLine("¡Producto registrado correctamente en este lote!");
        }

        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}