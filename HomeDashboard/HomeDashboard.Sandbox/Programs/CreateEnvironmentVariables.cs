using HomeDashboard.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeDashboard.Sandbox.Programs
{
    public static class CreateEnvironmentVariables
    {
        public static void Run()
        {
            string outputFile = "environment.json";
            EnvironmentVariables env = new EnvironmentVariables(null);
            env.Save(outputFile);
        }
    }
}
