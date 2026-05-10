using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(SkillForge.Startup))]
namespace SkillForge
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
