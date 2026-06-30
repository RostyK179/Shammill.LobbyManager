using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Shammill.LobbyManager.Services;
using Shammill.LobbyManager.Services.Interfaces;
using Shammill.LobbyManager.Hubs;
using Shammill.LobbyManager.Hubs.Notifiers;

namespace Shammill.LobbyManager
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc();
            services.AddScoped<ILobbyService, LobbyService>();
            services.AddScoped<IPlayerService, PlayerService>();
            
            services.AddSwaggerGen(
                options => options.SwaggerDoc("game_api", new OpenApiInfo { Title = "GameMicroservice", Version = "v1" })
            );

            services.AddScoped<IClientNotifier, ClientNotifier>();
            services.AddSignalR();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseExceptionHandler("/Error");
            }

            app.UseRouting();
            
            
            app.UseEndpoints(endpoints =>
                endpoints.MapHub<SignalRHub>("/signalr")
            );
            
            
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Durak v1"));
        }
    }
}
