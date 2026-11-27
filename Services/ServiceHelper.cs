namespace EpiApp.Services
{
    /// <summary>Acesso aos serviços registrados no MauiProgram para páginas criadas com "new"</summary>
    public static class ServiceHelper
    {
        public static T Get<T>() where T : notnull =>
            IPlatformApplication.Current!.Services.GetRequiredService<T>();
    }
}
