namespace CostY.MainService.API.Extensions
{
    public static class EnvironmentExtensions
    {
        public static bool IsDocker(this IWebHostEnvironment env)
        {
            return env.EnvironmentName == "Docker";
        }
    }
}
