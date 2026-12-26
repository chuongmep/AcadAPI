using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;

[assembly: CommandClass(typeof(Sample.HelloCommand))]

namespace Sample
{
    /// <summary>
    /// Build the project, load Sample.dll in AutoCAD with NETLOAD, then run HELLOACAD.
    /// </summary>
    public class HelloCommand
    {
        [CommandMethod("HELLOACAD")]
        public void Run()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            document?.Editor.WriteMessage($"\nHello from {document.Name}");
        }
    }
}
