namespace MENU_CLASE_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string opcion = "";
            while(opcion != "0")
            {
                MostrarMenu();
                opcion = PedirTexto("Ingrese una opcion >");
                switch (opcion) {
                    case "1":
                        Console.WriteLine("Ingrese numero para la suma");
            }

        }
        /*MENU
         * 1 SUMA
         * 2 RESTA
         * 3 MULTI
         * 0 SALIR
         * INGRESE UNA OPCION*/
        static void MostrarMenu() {
            Console.WriteLine("Menu");
            Console.WriteLine("1-Suma");
            Console.WriteLine("2-Resta");
            Console.WriteLine("3-Multi");
            Console.WriteLine("0-Sair");
        }
        static string PedirTexto(string mensaje) {
            mensaje = Console.ReadLine();
            return mensaje;
        }
    }

}
