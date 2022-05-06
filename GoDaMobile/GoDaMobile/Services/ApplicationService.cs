using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace GoDaMobile.Services
{
    public class ApplicationService : IApplicationService
    {
        public event EventHandler<EventArgs> IdleTimeout;

        private readonly IApplicationService service;


        public ApplicationService()
        {
            service = DependencyService.Get<IApplicationService>();
            service.IdleTimeout += OnIdleTimeout;
        }

        public string ShortcutKey
        {
            get => service.ShortcutKey;
        }

        private void OnIdleTimeout(object sender, EventArgs e)
        {
            IdleTimeout.Invoke(sender, e);
        }

        public void Exit()
        {
            service.Exit();
        }
    }
}
