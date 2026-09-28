using ConsoleApp;
using ConsoleApp.Classes;

AppInitializer instance = new(new ConsoleManager());
await instance.Initialize();