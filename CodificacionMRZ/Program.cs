using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodificacionMRZ
{
    internal class Program
    {
        static string numeroDNI, apellidosDNI, nombreDNI, fechaNacimiento, fechaCaducidad, numeroSoporte;
        static string nacionalidad = "ESP";
        static char sexo;
        static void Main(string[] args)
        {
            if(args.Length > 0)
            {
                string opcion = args[0];
                switch(opcion)
                {
                    case "1":
                        PedirDatosDNI();
                        string[] DatosMRZ = GenerarMRZ();

                        for(int i = 0; i < DatosMRZ.Length; i++)
                        {
                            Console.WriteLine(DatosMRZ[i]);
                        }
                        Console.ReadKey();

                        break;

                    case "2":
                        ExtraeDatos();
                        break;
                }

            }

            else
            {
                StringBuilder ayuda = new StringBuilder();
                ayuda.AppendLine("Parametros incorrectos");
                ayuda.AppendLine("Las opciones son:");
                ayuda.AppendLine("1 - Genera las lineas del MRZ a partir de los datos introducidos");
                ayuda.AppendLine("2 - Obtiene los datos del DNI a partir de las lineas del MRZ");
                Console.WriteLine(ayuda.ToString());
                Console.ReadKey();
            }
        }

        private static void ExtraeDatos()
        {
            Console.WriteLine("Obtencion de datos de un DNI español a partir del MRZ");

            for(int i = 1; i <= 3; i++)
            {
                while(true)
                {
                    // Pedir linea
                    Console.Write($"Introduce la linea {i} (30 caracteres): ");
                    string linea = Console.ReadLine().ToUpper();
                    if(!ValidaLinea(linea, i))
                    {
                        Console.WriteLine("Longitud de linea o datos incorrectos. Revise la longitud o datos introducidos");
                    }
                    break;
                }
            }

            string fechaNacimientoFormateada = Utilidades.FormateoFechaValido(fechaNacimiento);
            string fechaCaducidadFormateada = Utilidades.FormateoFechaValido(fechaCaducidad);

            StringBuilder datosDNI = new StringBuilder();
            datosDNI.AppendLine("\nDatos del DNI introducido");
            datosDNI.AppendLine($"Numero DNI: {numeroDNI}");
            datosDNI.AppendLine($"Apellidos: {apellidosDNI}");
            datosDNI.AppendLine($"Nombre: {nombreDNI}");
            datosDNI.AppendLine($"Sexo: {sexo}");
            datosDNI.AppendLine($"Nacionalidad: {nacionalidad}");
            datosDNI.AppendLine($"Fecha nacimiento: {fechaNacimientoFormateada}");
            datosDNI.AppendLine($"Numero soporte: {numeroSoporte}");
            datosDNI.AppendLine($"Fecha caducidad: {fechaCaducidadFormateada}");

            Console.WriteLine(datosDNI.ToString());
            Console.ReadLine();
            File.WriteAllText("Salida.txt", datosDNI.ToString());

        }

        private static bool ValidaLinea(string contenido, int linea)
        {
            bool resultado = false;

            if(contenido.Length == 30)
            {
                switch(linea)
                {
                    case 1:
                        numeroSoporte = contenido.Substring(5, 9);
                        char dcSoporte = contenido[14];
                        if(Utilidades.ValidaDC(numeroSoporte, dcSoporte))
                        {
                            resultado = true;
                        }

                        numeroDNI = contenido.Substring(15, 9);
                        break;

                    case 2:
                        fechaNacimiento = contenido.Substring(0, 6);
                        char dcFechaNacimiento = contenido[6];
                        if(Utilidades.ValidaDC(fechaNacimiento, dcFechaNacimiento))
                        {
                            fechaCaducidad = contenido.Substring(8, 6);
                            char dcFechaCaducidad = contenido[14];
                            if(Utilidades.ValidaDC(fechaCaducidad, dcFechaCaducidad))
                            {
                                resultado = true;
                            }
                        }
                        sexo = contenido[7];
                        nacionalidad = contenido.Substring(15, 3);
                        break;

                    case 3:
                        string[] nombreCompleto = contenido
                            .Split(new string[] { "<<" }, StringSplitOptions.None)
                            .Select(p => p.Replace('<', ' '))
                            .ToArray();
                        apellidosDNI = nombreCompleto[0];
                        nombreDNI = nombreCompleto[1];
                        resultado = true;
                        break;
                }
            }

            return resultado;
        }

        private static string[] GenerarMRZ()
        {
            string[] lineas = new string[3];

            // Línea 1: ID + país + número de soporte + dígito + número de documento + relleno
            string dcSoporte = Utilidades.CalculoDC(numeroSoporte).ToString();
            string linea1 = $"IDESP{numeroSoporte}{dcSoporte}{numeroDNI}";
            linea1 = linea1.PadRight(30, '<');
            lineas[0] = linea1;

            // Línea 2: fecha nacimiento + DC + sexo + fecha caducidad + DC + nacionalidad + relleno + DC global

            // Calculo digito control global (soporte + DC + numero DNI + fecha nacimiento + DC + fecha caducidad + DC)
            string fechaNacimientoFormateada = Utilidades.FormateoFecha(fechaNacimiento);
            string dcNacimiento = Utilidades.CalculoDC(fechaNacimientoFormateada).ToString();
            string fechaCaducidadFormateada = Utilidades.FormateoFecha(fechaCaducidad);
            string dcCaducidad = Utilidades.CalculoDC(fechaCaducidadFormateada).ToString();
            string globalInput = $"{numeroSoporte}{dcSoporte}{numeroDNI}{fechaNacimientoFormateada}{dcNacimiento}{fechaCaducidadFormateada}{dcCaducidad}";
            string dcGlobal = Utilidades.CalculoDC(globalInput).ToString();

            // Composicion de la linea 2 ajustando a 30 caracteres y rellenando los espacios con '<'
            lineas[1] = (fechaNacimientoFormateada + dcNacimiento + sexo + fechaCaducidadFormateada + dcCaducidad + nacionalidad).PadRight(29, '<') + dcGlobal;

            // Línea 3: apellidos << nombre, relleno y ajustando a 30 caracteres
            lineas[2] = $"{Utilidades.QuitarEspacios(apellidosDNI)}<<{Utilidades.QuitarEspacios(nombreDNI)}".PadRight(30, '<').Substring(0, 30);
            return lineas;

        }

        static void PedirDatosDNI()
        {
            while(true)
            {
                Console.WriteLine("Generador de MRZ para DNI español");

                // Pedir número de documento
                Console.Write("Introduce el número de documento (DNI con letra): ");
                numeroDNI = Console.ReadLine().ToUpper();

                // Apellidos
                Console.Write("Introduce apellidos (Primer Apellido Segundo Apellido): ");
                apellidosDNI = Console.ReadLine().ToUpper().Trim();

                // Nombre
                Console.Write("Introduce nombre: ");
                nombreDNI = Console.ReadLine().ToUpper().Trim();

                // Pedir fecha de nacimiento
                while(true)
                {
                    DateTime fechaSalida = DateTime.MinValue;
                    Console.Write("Introduce fecha de nacimiento (DD/MM/AAAA o DDMMAAAA): ");
                    string fechaEntrada = Console.ReadLine();

                    //Control de formato de fecha correcto
                    string[] formatos = { "dd/MM/yyyy", "ddMMyyyy" };
                    if(DateTime.TryParseExact(fechaEntrada, formatos, null, System.Globalization.DateTimeStyles.None, out fechaSalida))
                    {
                        fechaNacimiento = fechaSalida.ToString("dd/MM/yyyy");
                        break;
                    }
                    Console.WriteLine("Formato de fecha incorrecto. Introduzca una fecha valida");
                }

                // Pedir fecha de caducidad
                while(true)
                {
                    DateTime fechaSalida; ;
                    Console.Write("Introduce fecha de caducidad (DD/MM/AAAA o DDMMAAAA): ");
                    string fechaEntrada = Console.ReadLine();

                    //Control de formato de fecha correcto
                    string[] formatos = { "dd/MM/yyyy", "ddMMyyyy" };
                    if(DateTime.TryParseExact(fechaEntrada, formatos, null, System.Globalization.DateTimeStyles.None, out fechaSalida))
                    {
                        fechaCaducidad = fechaSalida.ToString("dd/MM/yyyy");
                        break;
                    }
                    Console.WriteLine("Formato de fecha incorrecto. Introduzca una fecha valida");
                }

                // Sexo con control
                while(true)
                {
                    Console.Write("Introduce sexo ('M'asculino / 'F'emenino): ");
                    string input = Console.ReadLine().ToUpper();
                    if(!string.IsNullOrEmpty(input) && (input[0] == 'M' || input[0] == 'F'))
                    {
                        sexo = input[0];
                        break;
                    }
                    Console.WriteLine("Valor inválido. Debes introducir 'M' o 'F'.");
                }

                // Nacionalidad (por defecto ESP)
                nacionalidad = "ESP";

                // Pedir número de soporte
                Console.Write("Introduce el número de soporte (9 caracteres): ");
                numeroSoporte = Console.ReadLine().ToUpper();

                // Mostrar resumen de los datos capturados
                StringBuilder resumen = new StringBuilder();

                resumen.AppendLine("\nDatos capturados:");
                resumen.AppendLine($"Número DNI: {numeroDNI}");
                resumen.AppendLine($"Apellidos: {apellidosDNI}");
                resumen.AppendLine($"Nombre: {nombreDNI}");
                resumen.AppendLine($"Fecha nacimiento: {fechaNacimiento}");
                resumen.AppendLine($"Fecha caducidad: {fechaCaducidad}");
                resumen.AppendLine($"Sexo: {sexo}");
                resumen.AppendLine($"Nacionalidad: {nacionalidad}");
                resumen.AppendLine($"Número de soporte: {numeroSoporte}");

                Console.WriteLine(resumen.ToString());

                // Preguntar si los datos son correctos
                Console.Write("\n¿Son correctos los datos? (S/N): ");
                string confirmacion = Console.ReadLine().ToUpper();
                if(!string.IsNullOrEmpty(confirmacion) && confirmacion[0] == 'S')
                {
                    break;
                }
                Console.WriteLine("\nVamos a introducir los datos nuevamente.\n");
            }
        }


    }
}
