using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace run_api_scripts
{
    public class MethodNameReflection
    {
        public void Run()
        {
            string functionName = "MyFunction";

            // Get the MethodInfo of the function using reflection
            MethodInfo methodInfo = typeof(MethodNameReflection).GetMethod(functionName);

            if (methodInfo != null)
            {
                // Get the parameters of the function
                ParameterInfo[] parameters = methodInfo.GetParameters();

                // Print parameter information
                Console.WriteLine($"Parameters of {functionName}:");
                foreach (ParameterInfo parameter in parameters)
                {
                    Console.WriteLine($"Name: {parameter.Name}, Type: {parameter.ParameterType}");

                    // Check if the parameter has a default value
                    if (parameter.HasDefaultValue)
                    {
                        Console.WriteLine($"Default Value: {parameter.DefaultValue}");
                    }
                }
            }
            else
            {
                Console.WriteLine($"Function '{functionName}' not found.");
            }
        }
        public static void MyFunction(int abra, string babra, bool cabra = false)
        {
            // Function implementation
        }
    }
}
