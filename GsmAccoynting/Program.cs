using GsmAccoynting.Infrastructure;
using GsmAccoynting.Repositories.Interfaces;
using GsmAccoynting.Forms;
using GsmAccoynting.Infrastructure;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Windows.Forms;
using Unity;

namespace GsmAccoynting
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var container = ContainerFactory.Build();

            var mainForm = new MainForm(
                container.Resolve<IVehicleRepository>(),
                container.Resolve<IDriverRepository>(),
                container.Resolve<IRouteRepository>(),
                container.Resolve<ITripRepository>(),
                container.Resolve<ITripCrewRepository>());

            Application.Run(mainForm);
        }
    }
}