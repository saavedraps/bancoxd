using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banco
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion, saldo = 500, deuda = 0, credito = 2000;
            do
            {
                Console.Write("[1]Depósito [2]Retiro [3]Préstamo [4]Pagos [5]Saldos [6]Salir ---> "); opcion = int.Parse(Console.ReadLine());
                Menu(opcion, ref saldo, ref deuda, ref credito);
            } while (opcion !=6);
        }
        static void Menu(int opcion, ref int saldo, ref int deuda, ref int credito)
        {   switch (opcion)
            {
                case 1:saldo = Deposito(saldo); break;
                case 2:saldo = Retiro(saldo); break;
                case 3:Prestamo(ref saldo, ref deuda, ref credito); break;
                case 4:Pago(ref saldo,ref deuda,ref credito); break;
                case 5:saldo--; Console.WriteLine("Saldo="+saldo+" Deuda="+deuda+" Crédito="+credito); break;
                case 6: Console.WriteLine("Saliendo...."); break;
                default: Console.WriteLine("Opción no válida"); break;
            }

        }
        static int Deposito(int saldo)
        {
            Console.Write("Monto a depositar: "); int monto = int.Parse(Console.ReadLine());
            if (monto > 0) { saldo = monto; Console.WriteLine("Deposito correcto"); }
            else Console.WriteLine("Monto incorrecto");
            return saldo;
        }
        static int Retiro(int saldo)
        {
            Console.Write("Monto a retirar: "); int monto=int.Parse(Console.ReadLine());
            if (monto > 0 && monto <= saldo) { saldo -= monto; Console.WriteLine("Retiro correcto"); }
            else Console.WriteLine("Monto incorrecto");
            return saldo;
        }
        static void Prestamo (ref int saldo, ref int deuda, ref int credito)
        {
            Console.Write("Monto a prestar: "); int monto = int.Parse (Console.ReadLine());
            if (monto > 0 && monto <= credito) { saldo += monto; deuda += monto; credito -= monto; Console.WriteLine("Préstamo correcto"); }
            else Console.WriteLine("Monto incorrecto");
        }
        static void Pago(ref int saldo, ref int deuda,ref int credito)
        {
            Console.Write("Monto a pagar: "); int monto=int.Parse(Console.ReadLine());
            if (monto > 0 && monto <= deuda && monto <= saldo) { saldo -= monto; deuda -= monto; credito += monto; Console.WriteLine("Pago correcto"); }
            else Console.WriteLine("Monto incorrecto");
        }
    }
}
