using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Web;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

Microsoft.AspNetCore.Builder.WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); // Necessary for actually starting to route some API endpoints

builder.Configuration.Sources.Clear();
builder.Configuration
    .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true); // DEBUG SYNTAX ONLY

builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration);

// Action<OpenIdConnectOptions> getOidcOptions = options =>
// {
//     // Credit:  https://github.com/blackadi/dotnet_redirectURL
//     var redirectToIdpHandler = options.Events.OnRedirectToIdentityProvider;
//     Func<Microsoft.AspNetCore.Authentication.OpenIdConnect.RedirectContext, System.Threading.Tasks.Task> setOnRedirect = async context =>
//     {
//         // Call what Microsoft.Identity.Web is doing
//         await redirectToIdpHandler(context);

//         // Override the redirect URI to be what you want https://localhost:PORTNUMBER/signin-oidc
//         if (builder.Configuration["AzureAd:WebAppURI"] != null)
//         {
//             context.ProtocolMessage.RedirectUri = builder.Configuration["AzureAd:WebAppURI"] + builder.Configuration["AzureAd:CallbackPath"];
//             System.Console.WriteLine("RedirectURL: " + builder.Configuration["AzureAd:WebAppURI"] + builder.Configuration["AzureAd:CallbackPath"]);
//         }
//     };
//     options.Events.OnRedirectToIdentityProvider = setOnRedirect;
// };

// builder.Services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, getOidcOptions);

var app = builder.Build();

app.MapControllers(); // Necessary for actually starting to route some API endpoints

app.Run();
