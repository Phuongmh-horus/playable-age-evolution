using System;
using System.Reflection;

class Program
{
    static void Main()
    {
        try {
            var assembly = Assembly.LoadFrom("e:\GitProjects\playable-mob-era\Library\ScriptAssemblies\Assembly-CSharp.dll");
            var type = assembly.GetType("GamePlay.Items.NoProjectileFireZone");
            if (type != null) {
                Console.WriteLine("FOUND: " + type.FullName);
                foreach (var method in type.GetMethods()) {
                    Console.WriteLine("Method: " + method.Name);
                }
            } else {
                Console.WriteLine("NOT FOUND");
            }
        } catch (Exception e) {
            Console.WriteLine("Error: " + e.Message);
        }
    }
}
