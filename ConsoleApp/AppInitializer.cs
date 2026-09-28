using ConsoleApp.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp
{
    public class AppInitializer(ConsoleManager consoleManager)
    {
        private readonly ConsoleManager _consoleManager = consoleManager;
        public async Task Initialize()
        {
            await _consoleManager.CallMenu();
        }
    }
}
