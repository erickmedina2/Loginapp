class login
{
    public static void Main(string[] args)
    {
        while (true)
        {
            string pass = "";
            double nota = 0;
            Console.WriteLine("1.Ingresar como Docente");
            Console.WriteLine("2.Ingresar como Alumno");
            Console.WriteLine("3.salir");
            

            string opcion= Console.ReadLine();

            switch (opcion) {

                case "1":
                    Console.Clear();
                    Console.WriteLine("Ingrese su usuario");
                    string usaurio= Console.ReadLine();
                    Console.WriteLine("Ingrese contraseña");
                    pass=Console.ReadLine();
                    
                    Console.Clear();

                    Console.WriteLine("Ingrese la nota del alumno");
                    nota= double.Parse(Console.ReadLine());

                    


                    break;

            
            
            
            
            
            }


        }

    }
}



























